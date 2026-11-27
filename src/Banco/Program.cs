using System.Text;
using Banco.Consola;
using Banco.Servicios;

Console.OutputEncoding = Encoding.UTF8;

// Los datos de trabajo se guardan en el directorio actual (o en la ruta indicada como argumento).
// La primera vez se parte de los datos de demostración incluidos con el programa.
var rutaDatos = args.Length > 0 ? args[0] : "banco_datos.json";
var rutaInicial = File.Exists(rutaDatos)
    ? rutaDatos
    : Path.Combine(AppContext.BaseDirectory, "datos_demo.json");

try
{
    var sucursal = AlmacenJson.Cargar(rutaInicial);
    new MenuPrincipal(sucursal, rutaDatos).Ejecutar();
}
catch (Exception ex) when (ex is IOException or InvalidDataException or System.Text.Json.JsonException)
{
    Console.Error.WriteLine($"No se pudieron cargar los datos: {ex.Message}");
    return 1;
}

return 0;
