using Banco.Modelo;

namespace Banco.Servicios;

/// <summary>
/// PATRÓN FACTORY METHOD: centraliza la creación de productos. El resto del programa
/// pide un <see cref="TipoProducto"/> y recibe un <see cref="ProductoBancario"/>
/// sin conocer los constructores concretos.
/// </summary>
public static class FabricaProductos
{
    public static ProductoBancario Fabricar(TipoProducto tipo, string numero, Socio propietario, decimal cupo = 0m) =>
        tipo switch
        {
            TipoProducto.Nomina => new CuentaDeNomina(numero, propietario),
            TipoProducto.Meta => new CuentaMeta(numero, propietario),
            TipoProducto.Credito => new LineaDeCredito(numero, propietario, cupo),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de producto desconocido.")
        };

    public static string Prefijo(TipoProducto tipo) =>
        tipo switch
        {
            TipoProducto.Nomina => "NOM",
            TipoProducto.Meta => "MET",
            TipoProducto.Credito => "CRE",
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de producto desconocido.")
        };
}
