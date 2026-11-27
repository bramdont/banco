namespace Banco.Modelo;

/// <summary>
/// HERENCIA: cuenta de uso diario. No paga intereses y cobra una comisión
/// de mantenimiento al cierre de cada mes.
/// </summary>
public sealed class CuentaDeNomina : ProductoBancario
{
    public const decimal ComisionMensual = 2.50m;

    public CuentaDeNomina(string numero, Socio propietario) : base(numero, propietario) { }

    public override TipoProducto Categoria => TipoProducto.Nomina;
    public override string Nombre => "Cuenta de nómina";
    public override decimal FondosDisponibles => Saldo;

    public override void CerrarMes()
    {
        if (Saldo >= ComisionMensual)
            Aplicar(NaturezaApunte.Cargo, ComisionMensual, "Comisión de mantenimiento");
    }

    public override string Detallar() =>
        base.Detallar() + $" | Comisión mensual: {Formato.Moneda(ComisionMensual)}";
}
