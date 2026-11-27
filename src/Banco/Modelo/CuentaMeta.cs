namespace Banco.Modelo;

/// <summary>
/// HERENCIA + interfaz: cuenta pensada para ahorrar. Paga interés mensual
/// y limita el número de retiros por mes natural para incentivar el ahorro.
/// </summary>
public sealed class CuentaMeta : ProductoBancario, IRemunerable
{
    public const int ExtraccionesMaximasPorMes = 2;

    public CuentaMeta(string numero, Socio propietario) : base(numero, propietario) { }

    public override TipoProducto Categoria => TipoProducto.Meta;
    public override string Nombre => "Cuenta meta";
    public override decimal FondosDisponibles => Saldo;

    public decimal TasaMensual => 0.01m;

    public decimal CalcularInteres() =>
        Saldo > 0 ? decimal.Round(Saldo * TasaMensual, 2, MidpointRounding.AwayFromZero) : 0m;

    /// <summary>POLIMORFISMO: añade una regla propia al paso común de validación.</summary>
    protected override void ValidarExtraccion(decimal monto)
    {
        base.ValidarExtraccion(monto);

        if (ExtraccionesDelMes() >= ExtraccionesMaximasPorMes)
            throw new OperacionRechazadaException(
                $"La cuenta meta {Numero} admite {ExtraccionesMaximasPorMes} retiros por mes.");
    }

    public int ExtraccionesDelMes()
    {
        var hoy = DateTime.Now;
        return Apuntes.Count(m => m.Tipo == NaturezaApunte.Egreso
                                      && m.Fecha.Year == hoy.Year
                                      && m.Fecha.Month == hoy.Month);
    }

    public override void CerrarMes()
    {
        var interes = CalcularInteres();
        if (interes > 0)
            Aplicar(NaturezaApunte.Rendimiento, interes, "Interés mensual");
    }

    public override string Detallar() =>
        base.Detallar() + $" | Interés: {TasaMensual:P1} mensual | Retiros del mes: {ExtraccionesDelMes()}/{ExtraccionesMaximasPorMes}";
}
