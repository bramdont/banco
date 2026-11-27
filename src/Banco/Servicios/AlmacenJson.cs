using System.Text.Json;
using System.Text.Json.Serialization;
using Banco.Modelo;

namespace Banco.Servicios;

/// <summary>
/// Guarda y recupera la sucursal en un archivo JSON. De cada producto solo se
/// persiste su historial: el saldo se recalcula al cargarlo.
/// </summary>
public static class AlmacenJson
{
    private static readonly JsonSerializerOptions Opciones = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    internal sealed record SocioArchivo(string Documento, string Nombre);

    internal sealed record ProductoArchivo(
        TipoProducto Tipo,
        string Numero,
        string DocumentoPropietario,
        decimal Cupo,
        List<Apunte>? Apuntes);

    internal sealed record ContenidoArchivo(List<SocioArchivo>? Socios, List<ProductoArchivo>? Productos);

    public static void Guardar(Sucursal sucursal, string ruta)
    {
        var contenido = new ContenidoArchivo(
            sucursal.Socios.Select(s => new SocioArchivo(s.Documento, s.Nombre)).ToList(),
            sucursal.Productos.Select(p => new ProductoArchivo(
                p.Categoria,
                p.Numero,
                p.Propietario.Documento,
                (p as LineaDeCredito)?.Cupo ?? 0m,
                p.Apuntes.ToList())).ToList());

        File.WriteAllText(ruta, JsonSerializer.Serialize(contenido, Opciones));
    }

    public static Sucursal Cargar(string ruta)
    {
        var contenido = JsonSerializer.Deserialize<ContenidoArchivo>(File.ReadAllText(ruta), Opciones)
            ?? throw new InvalidDataException($"El archivo {ruta} está vacío o no es válido.");

        var sucursal = new Sucursal();

        foreach (var s in contenido.Socios ?? new())
            sucursal.RegistrarSocio(s.Documento, s.Nombre);

        foreach (var p in contenido.Productos ?? new())
        {
            var propietario = sucursal.BuscarSocio(p.DocumentoPropietario)
                ?? throw new InvalidDataException($"El producto {p.Numero} referencia un socio inexistente.");

            var producto = FabricaProductos.Fabricar(p.Tipo, p.Numero, propietario, p.Cupo);
            producto.Restaurar(p.Apuntes ?? new());
            sucursal.Incorporar(producto);
        }

        return sucursal;
    }
}
