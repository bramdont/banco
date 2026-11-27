using Banco.Modelo;

namespace Banco.Servicios;

/// <summary>
/// Conjunto de socios y productos del banco. Coordina las operaciones que
/// involucran a más de un producto (transferencias, cierre de mes).
/// </summary>
public class Sucursal
{
    private readonly Dictionary<string, Socio> _socios = new();
    private readonly List<ProductoBancario> _productos = new();

    public IReadOnlyCollection<Socio> Socios => _socios.Values;
    public IReadOnlyList<ProductoBancario> Productos => _productos;

    public Socio RegistrarSocio(string documento, string nombre)
    {
        var socio = new Socio(documento, nombre);
        if (_socios.ContainsKey(socio.Documento))
            throw new OperacionRechazadaException($"Ya existe un socio con el documento {socio.Documento}.");

        _socios.Add(socio.Documento, socio);
        return socio;
    }

    public Socio? BuscarSocio(string documento) =>
        _socios.GetValueOrDefault((documento ?? string.Empty).Trim().ToUpperInvariant());

    public ProductoBancario? BuscarProducto(string numero) =>
        _productos.FirstOrDefault(p => p.Numero.Equals((numero ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));

    public IEnumerable<ProductoBancario> ProductosDe(Socio socio) =>
        _productos.Where(p => p.Propietario == socio);

    public ProductoBancario AbrirProducto(TipoProducto tipo, string documento, decimal cupo = 0m)
    {
        var propietario = BuscarSocio(documento)
            ?? throw new OperacionRechazadaException($"No existe un socio con el documento {documento}.");

        var producto = FabricaProductos.Fabricar(tipo, SiguienteNumero(tipo), propietario, cupo);
        _productos.Add(producto);
        return producto;
    }

    /// <summary>Incorpora un producto ya construido (se usa al cargar datos guardados).</summary>
    internal void Incorporar(ProductoBancario producto) => _productos.Add(producto);

    public void Transferir(string numeroOrigen, string numeroDestino, decimal monto)
    {
        var origen = BuscarProducto(numeroOrigen)
            ?? throw new OperacionRechazadaException($"No existe el producto de origen {numeroOrigen}.");
        var destino = BuscarProducto(numeroDestino)
            ?? throw new OperacionRechazadaException($"No existe el producto de destino {numeroDestino}.");

        if (origen == destino)
            throw new OperacionRechazadaException("El origen y el destino deben ser productos distintos.");

        // Si el retiro es rechazado se lanza la excepción y el destino no recibe nada.
        origen.Extraer(monto, $"Transferencia a {destino.Numero}");
        destino.Ingresar(monto, $"Transferencia de {origen.Numero}");
    }

    /// <summary>
    /// POLIMORFISMO: cada producto sabe qué hacer al cerrar el mes; aquí se recorre
    /// la colección sin distinguir tipos y se informa la variación de cada saldo.
    /// </summary>
    public IReadOnlyList<(ProductoBancario Producto, decimal Variacion)> CerrarMes()
    {
        var resultado = new List<(ProductoBancario, decimal)>();
        foreach (var producto in _productos)
        {
            var antes = producto.Saldo;
            producto.CerrarMes();
            resultado.Add((producto, producto.Saldo - antes));
        }
        return resultado;
    }

    public decimal TotalDepositado => _productos.Where(p => p.Saldo > 0).Sum(p => p.Saldo);

    public decimal TotalAdeudado => _productos.Where(p => p.Saldo < 0).Sum(p => -p.Saldo);

    public decimal InteresesProyectados =>
        _productos.OfType<IRemunerable>().Sum(r => r.CalcularInteres());

    private string SiguienteNumero(TipoProducto tipo)
    {
        var prefijo = FabricaProductos.Prefijo(tipo) + "-";
        var ultimo = _productos
            .Where(p => p.Numero.StartsWith(prefijo, StringComparison.Ordinal))
            .Select(p => int.TryParse(p.Numero[prefijo.Length..], out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"{prefijo}{ultimo + 1:D4}";
    }
}
