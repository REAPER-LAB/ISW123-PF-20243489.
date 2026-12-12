namespace ISW123_PF_20243489.Modelos;

public enum RolUsuario
{
    Administrador,
    Empleado
}

public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException(string mensaje) : base(mensaje) { }
}

public class Usuario
{
    public string NombreUsuario { get; }
    public RolUsuario Rol { get; }
    internal byte[] Salt { get; }
    internal byte[] Hash { get; }

    public Usuario(string nombreUsuario, RolUsuario rol, byte[] salt, byte[] hash)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("El nombre de usuario es obligatorio.");

        NombreUsuario = nombreUsuario.Trim();
        Rol = rol;
        Salt = salt;
        Hash = hash;
    }
}