namespace Banco.Modelo;

/// <summary>
/// HERENCIA: producto que permite quedar en saldo negativo hasta un cupo aprobado.
/// El saldo negativo es la deuda y genera un cargo de interés al cierre del mes.
/// </summary>
public sealed class LineaDeCredito : ProductoBancario
{
    public const decimal TasaMensualSobreDeuda = 0.03m;

    public LineaDeCredito(string numero, Socio propietario, decimal cupo) : base(numero, propietario)
    {
        if (cupo <= 0)
            throw new ArgumentException("El cupo de la línea de crédito debe ser mayor que cero.");
        Cupo = cupo;
    }

    public decimal Cupo { get; }
    public decimal Deuda => Saldo < 0 ? -Saldo : 0m;

    public override TipoProducto Categoria => TipoProducto.Credito;
    public override string Nombre => "Línea de crédito";

    /// <summary>POLIMORFISMO: aquí lo disponible incluye el cupo aún sin usar.</summary>
    public override decimal FondosDisponibles => Saldo + Cupo;

    public override void CerrarMes()
    {
        if (Deuda <= 0) return;

        var cargo = decimal.Round(Deuda * TasaMensualSobreDeuda, 2, MidpointRounding.AwayFromZero);
        if (cargo > 0)
            Aplicar(NaturezaApunte.Cargo, cargo, "Interés sobre deuda");
    }

    public override string Detallar() =>
        base.Detallar() + $" | Cupo: {Formato.Moneda(Cupo)} | Deuda: {Formato.Moneda(Deuda)}";
}
