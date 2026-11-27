namespace Banco.Modelo;

public enum TipoProducto
{
    Nomina,
    Meta,
    Credito
}

/// <summary>
/// ABSTRACCIÓN: describe qué es y qué hace cualquier producto bancario sin decidir
/// los detalles; cada tipo concreto completa las partes abstractas.
/// ENCAPSULACIÓN: saldo y apuntes son privados; solo se alteran mediante
/// operaciones que validan las reglas.
/// </summary>
public abstract class ProductoBancario
{
    private readonly List<Apunte> _apuntes = new();
    private decimal _saldo;

    protected ProductoBancario(string numero, Socio propietario)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("El número de producto no puede estar vacío.");

        Numero = numero;
        Propietario = propietario ?? throw new ArgumentNullException(nameof(propietario));
    }

    public string Numero { get; }
    public Socio Propietario { get; }
    public decimal Saldo => _saldo;
    public IReadOnlyList<Apunte> Apuntes => _apuntes;

    // ---- Partes que cada producto concreto debe definir ----
    public abstract TipoProducto Categoria { get; }
    public abstract string Nombre { get; }
    public abstract decimal FondosDisponibles { get; }
    public abstract void CerrarMes();

    public void Ingresar(decimal monto, string concepto = "Depósito")
    {
        ExigirMontoValido(monto);
        Aplicar(NaturezaApunte.Ingreso, monto, concepto);
    }

    /// <summary>
    /// PATRÓN TEMPLATE METHOD: el orden de los pasos es fijo (validar monto, validar la
    /// regla propia del producto, aplicar el apunte). Las clases hijas solo
    /// personalizan el paso <see cref="ValidarExtraccion"/>.
    /// </summary>
    public void Extraer(decimal monto, string concepto = "Retiro")
    {
        ExigirMontoValido(monto);
        ValidarExtraccion(monto);
        Aplicar(NaturezaApunte.Egreso, monto, concepto);
    }

    /// <summary>Paso personalizable: por defecto solo se puede retirar lo disponible.</summary>
    protected virtual void ValidarExtraccion(decimal monto)
    {
        if (monto > FondosDisponibles)
            throw new OperacionRechazadaException(
                $"Fondos insuficientes en {Numero}: disponible {Formato.Moneda(FondosDisponibles)}.");
    }

    /// <summary>Registra un apunte y actualiza el saldo. Solo accesible desde la jerarquía.</summary>
    protected void Aplicar(NaturezaApunte tipo, decimal monto, string concepto)
    {
        var apunte = new Apunte(DateTime.Now, tipo, monto, concepto);
        _saldo += apunte.ConSigno;
        _apuntes.Add(apunte);
    }

    /// <summary>Reconstruye el estado a partir de un historial guardado.</summary>
    internal void Restaurar(IEnumerable<Apunte> historial)
    {
        _apuntes.Clear();
        _apuntes.AddRange(historial);
        _saldo = _apuntes.Sum(m => m.ConSigno);
    }

    /// <summary>POLIMORFISMO: las hijas amplían esta descripción con sus propios datos.</summary>
    public virtual string Detallar() =>
        $"{Numero} | {Nombre,-17} | {Propietario.Nombre,-18} | Saldo: {Formato.Moneda(Saldo)}";

    private static void ExigirMontoValido(decimal monto)
    {
        if (monto <= 0)
            throw new OperacionRechazadaException("El monto debe ser mayor que cero.");
        if (decimal.Round(monto, 2) != monto)
            throw new OperacionRechazadaException("El monto admite como máximo dos decimales.");
    }
}
