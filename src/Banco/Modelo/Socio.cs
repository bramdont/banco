namespace Banco.Modelo;

/// <summary>
/// Persona que figura como propietaria de uno o más productos.
/// ENCAPSULACIÓN: el nombre solo cambia a través de una propiedad que valida,
/// y el documento es inmutable una vez creado el socio.
/// </summary>
public class Socio
{
    private string _nombre = string.Empty;

    public Socio(string documento, string nombre)
    {
        if (string.IsNullOrWhiteSpace(documento) || documento.Trim().Length < 4)
            throw new ArgumentException("El documento debe tener al menos 4 caracteres.");

        Documento = documento.Trim().ToUpperInvariant();
        Nombre = nombre;
    }

    public string Documento { get; }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (value is null || value.Trim().Length == 0)
                throw new ArgumentException("El nombre del socio no puede estar vacío.");
            _nombre = value.Trim();
        }
    }

    public override string ToString() => $"{Nombre} ({Documento})";
}
