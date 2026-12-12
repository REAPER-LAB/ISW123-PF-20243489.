using System.Security.Cryptography;
using ISW123_PF_20243489.Modelos;

namespace ISW123_PF_20243489.Servicios;

public class ServicioAutenticacion
{
    private const int MaxIntentos = 3;
    private const int SegundosBloqueo = 30;

    private readonly IRepositorio _repo;

    public ServicioAutenticacion(IRepositorio repo) => _repo = repo;

    public Usuario Iniciar(string nombre, string clave)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrEmpty(clave))
            throw new CredencialesInvalidasException("Escriba usuario y contraseña.");

        nombre = nombre.Trim();
        var cred = _repo.ObtenerCredencial(nombre);

        if (cred?.BloqueadoHasta is DateTime hasta && hasta > DateTime.Now)
        {
            int segundos = (int)(hasta - DateTime.Now).TotalSeconds + 1;
            throw new CredencialesInvalidasException(
                $"Usuario bloqueado. Intente de nuevo en {segundos} segundos.");
        }

        if (cred is not null
            && CryptographicOperations.FixedTimeEquals(CalcularHash(clave, cred.Salt), cred.Hash))
        {
            _repo.LimpiarFallos(cred.Id);
            return new Usuario(nombre, Enum.Parse<RolUsuario>(cred.Rol), cred.Salt, cred.Hash);
        }

        if (cred is not null)
        {
            int fallos = cred.Fallos + 1;
            if (fallos >= MaxIntentos)
                _repo.RegistrarFallo(cred.Id, 0, DateTime.Now.AddSeconds(SegundosBloqueo));
            else
                _repo.RegistrarFallo(cred.Id, fallos, null);
        }

        throw new CredencialesInvalidasException("Usuario o contraseña incorrectos.");
    }

    private static byte[] CalcularHash(string clave, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(clave, salt, 100_000, HashAlgorithmName.SHA256, 32);
}