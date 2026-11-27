namespace Banco.Modelo;

/// <summary>
/// ABSTRACCIÓN: contrato de los productos que pagan intereses a favor del socio.
/// Quien lo use no necesita saber qué tipo de producto hay detrás.
/// </summary>
public interface IRemunerable
{
    decimal TasaMensual { get; }

    /// <summary>Interés que el producto generaría con su saldo actual.</summary>
    decimal CalcularInteres();
}
