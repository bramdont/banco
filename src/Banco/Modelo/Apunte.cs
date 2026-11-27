namespace Banco.Modelo;

public enum NaturezaApunte
{
    Ingreso,
    Egreso,
    Rendimiento,
    Cargo
}

/// <summary>Apunte inmutable en el historial de un producto.</summary>
public sealed record Apunte(DateTime Fecha, NaturezaApunte Tipo, decimal Monto, string Concepto)
{
    /// <summary>Efecto del apunte sobre el saldo: positivo si abona, negativo si descuenta.</summary>
    public decimal ConSigno => Tipo is NaturezaApunte.Ingreso or NaturezaApunte.Rendimiento ? Monto : -Monto;

    public string Detallar() =>
        $"{Fecha:yyyy-MM-dd HH:mm}  {Tipo,-11} {Formato.Moneda(ConSigno),14}  {Concepto}";
}
