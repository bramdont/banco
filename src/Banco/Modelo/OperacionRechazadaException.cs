namespace Banco.Modelo;

/// <summary>
/// Se lanza cuando una operación incumple una regla de negocio
/// (fondos insuficientes, monto inválido, límite alcanzado...).
/// </summary>
public class OperacionRechazadaException : Exception
{
    public OperacionRechazadaException(string mensaje) : base(mensaje) { }
}
