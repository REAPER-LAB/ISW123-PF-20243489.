namespace ISW123_PF_20243489.Modelos;

// Filas "planas" tal como están en la base de datos.
public record PedidoGuardado(int Id, string Cliente, string Telefono, DateTime Entrega, EstadoPedido Estado);
public record LineaGuardada(int PedidoId, string CodigoServicio, int Cantidad);
public record CredencialGuardada(int Id, string Rol, byte[] Hash, byte[] Salt, int Fallos, DateTime? BloqueadoHasta);

// Contrato de acceso a datos: el negocio depende de esta interfaz, no de SQL Server.
public interface IRepositorio
{
    List<Servicio> ObtenerServicios();
    List<PedidoGuardado> ObtenerPedidos();
    List<LineaGuardada> ObtenerLineas();
    int CrearPedido(string nombre, string telefono, DateTime entrega);
    void AgregarLinea(int pedidoId, Servicio servicio, int cantidad);
    void CambiarEstado(int pedidoId, EstadoPedido estado);

    CredencialGuardada? ObtenerCredencial(string nombreUsuario);
    void RegistrarFallo(int usuarioId, int fallos, DateTime? bloqueadoHasta);
    void LimpiarFallos(int usuarioId);
}