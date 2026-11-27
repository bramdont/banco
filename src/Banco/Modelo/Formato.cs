using System.Globalization;

namespace Banco.Modelo;

/// <summary>Utilidades de presentación compartidas por el modelo y la consola.</summary>
public static class Formato
{
    public static string Moneda(decimal monto) =>
        (monto < 0 ? "-$" : "$") + Math.Abs(monto).ToString("N2", CultureInfo.InvariantCulture);
}
