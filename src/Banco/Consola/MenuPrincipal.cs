using System.Globalization;
using Banco.Modelo;
using Banco.Servicios;

namespace Banco.Consola;

/// <summary>Interfaz de consola: pide datos, delega en la sucursal y muestra resultados.</summary>
public sealed class MenuPrincipal
{
    private readonly Sucursal _sucursal;
    private readonly string _rutaDatos;

    public MenuPrincipal(Sucursal sucursal, string rutaDatos)
    {
        _sucursal = sucursal;
        _rutaDatos = rutaDatos;
    }

    public void Ejecutar()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("            BANCO");
        Console.WriteLine("==============================");

        try
        {
            while (true)
            {
                MostrarOpciones();
                var opcion = Preguntar("Opción: ");
                if (opcion == "0") break;

                try
                {
                    Despachar(opcion);
                }
                catch (Exception ex) when (ex is OperacionRechazadaException or ArgumentException)
                {
                    Console.WriteLine("  ✗ " + ex.Message);
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\n(Fin de la entrada)");
        }

        AlmacenJson.Guardar(_sucursal, _rutaDatos);
        Console.WriteLine($"Datos guardados en {_rutaDatos}. ¡Hasta pronto!");
    }

    private static void MostrarOpciones()
    {
        Console.WriteLine();
        Console.WriteLine(" 1) Ver socios            6) Extraer dinero");
        Console.WriteLine(" 2) Registrar socio       7) Transferir");
        Console.WriteLine(" 3) Ver productos         8) Ver apuntes");
        Console.WriteLine(" 4) Abrir producto        9) Resumen del banco");
        Console.WriteLine(" 5) Ingresar dinero       10) Cierre de mes");
        Console.WriteLine(" 0) Guardar y salir");
    }

    private void Despachar(string opcion)
    {
        switch (opcion)
        {
            case "1": VerSocios(); break;
            case "2": RegistrarSocio(); break;
            case "3": VerProductos(); break;
            case "4": AbrirProducto(); break;
            case "5": Ingresar(); break;
            case "6": Extraer(); break;
            case "7": Transferir(); break;
            case "8": VerMovimientos(); break;
            case "9": MostrarResumen(); break;
            case "10": CerrarMes(); break;
            default: Console.WriteLine("  ✗ Opción no reconocida."); break;
        }
    }

    // ---------- Acciones ----------

    private void VerSocios()
    {
        foreach (var socio in _sucursal.Socios)
            Console.WriteLine($"  {socio}  -  {_sucursal.ProductosDe(socio).Count()} producto(s)");
    }

    private void RegistrarSocio()
    {
        var documento = Preguntar("Documento: ");
        var nombre = Preguntar("Nombre completo: ");
        var socio = _sucursal.RegistrarSocio(documento, nombre);
        Console.WriteLine($"  ✓ Socio registrado: {socio}");
    }

    private void VerProductos()
    {
        // El menú trata a todos igual: cada producto se describe a su manera.
        foreach (var producto in _sucursal.Productos)
            Console.WriteLine($"  {producto.Detallar()}");
    }

    private void AbrirProducto()
    {
        var documento = Preguntar("Documento del socio: ");
        Console.WriteLine("  Tipos: 1) Cuenta de nómina  2) Cuenta meta  3) Línea de crédito");
        var tipo = Preguntar("Tipo: ") switch
        {
            "1" => TipoProducto.Nomina,
            "2" => TipoProducto.Meta,
            "3" => TipoProducto.Credito,
            _ => throw new OperacionRechazadaException("Tipo de producto no válido.")
        };

        var cupo = tipo == TipoProducto.Credito ? PedirMonto("Cupo aprobado: ", permitirCero: false) : 0m;
        var producto = _sucursal.AbrirProducto(tipo, documento, cupo);

        var inicial = PedirMonto("Depósito inicial (0 para omitir): ", permitirCero: true);
        if (inicial > 0) producto.Ingresar(inicial, "Depósito inicial");

        Console.WriteLine($"  ✓ Producto abierto: {producto.Detallar()}");
    }

    private void Ingresar()
    {
        var producto = PedirProducto("Producto destino: ");
        producto.Ingresar(PedirMonto("Monto a depositar: "));
        Console.WriteLine($"  ✓ Saldo de {producto.Numero}: {Formato.Moneda(producto.Saldo)}");
    }

    private void Extraer()
    {
        var producto = PedirProducto("Producto origen: ");
        producto.Extraer(PedirMonto("Monto a retirar: "));
        Console.WriteLine($"  ✓ Saldo de {producto.Numero}: {Formato.Moneda(producto.Saldo)}");
    }

    private void Transferir()
    {
        var origen = Preguntar("Producto origen: ");
        var destino = Preguntar("Producto destino: ");
        _sucursal.Transferir(origen, destino, PedirMonto("Monto a transferir: "));
        Console.WriteLine("  ✓ Transferencia realizada.");
    }

    private void VerMovimientos()
    {
        var producto = PedirProducto("Producto: ");
        Console.WriteLine($"  {producto.Detallar()}");
        if (producto.Apuntes.Count == 0)
            Console.WriteLine("  (sin apuntes)");
        foreach (var apunte in producto.Apuntes)
            Console.WriteLine($"    {apunte.Detallar()}");
    }

    private void MostrarResumen()
    {
        Console.WriteLine($"  Socios:               {_sucursal.Socios.Count}");
        Console.WriteLine($"  Productos:            {_sucursal.Productos.Count}");
        Console.WriteLine($"  Total depositado:     {Formato.Moneda(_sucursal.TotalDepositado)}");
        Console.WriteLine($"  Total adeudado:       {Formato.Moneda(_sucursal.TotalAdeudado)}");
        Console.WriteLine($"  Intereses próximos:   {Formato.Moneda(_sucursal.InteresesProyectados)}");
    }

    private void CerrarMes()
    {
        Console.WriteLine("  Cierre de mes:");
        foreach (var (producto, variacion) in _sucursal.CerrarMes())
        {
            var detalle = variacion == 0 ? "sin cambios" : Formato.Moneda(variacion);
            Console.WriteLine($"    {producto.Numero} ({producto.Nombre}): {detalle} -> saldo {Formato.Moneda(producto.Saldo)}");
        }
    }

    // ---------- Entrada de datos ----------

    private static string Preguntar(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private ProductoBancario PedirProducto(string mensaje)
    {
        var numero = Preguntar(mensaje);
        return _sucursal.BuscarProducto(numero)
            ?? throw new OperacionRechazadaException($"No existe el producto {numero}.");
    }

    private static decimal PedirMonto(string mensaje, bool permitirCero = false)
    {
        while (true)
        {
            var texto = Preguntar(mensaje);
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var monto)
                && (monto > 0 || (permitirCero && monto == 0)))
                return monto;

            Console.WriteLine("  ✗ Monto inválido. Escribe un número positivo con punto decimal (ej: 250.50).");
        }
    }
}
