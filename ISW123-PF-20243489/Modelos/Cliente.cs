namespace ISW123_PF_20243489.Modelos;

public class Cliente
{
    private string _nombre = "";
    private string _telefono = "";

    public string Nombre
    {
        get => _nombre;
        set => _nombre = !string.IsNullOrWhiteSpace(value) ? value.Trim()
            : throw new ArgumentException("El nombre es obligatorio.");
    }

    public string Telefono
    {
        get => _telefono;
        set => _telefono = !string.IsNullOrWhiteSpace(value) ? value.Trim()
            : throw new ArgumentException("El teléfono es obligatorio.");
    }

    public Cliente(string nombre, string telefono)
    {
        Nombre = nombre;
        Telefono = telefono;
    }

    public override string ToString() => Nombre;
}