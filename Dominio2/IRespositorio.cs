namespace ISW123_PF_20243489.Modelos;

// Filas "planas" tal como están en la base de datos.
public record PedidoGuardado(int Id, string Cliente, string Telefono, DateTime Entrega, EstadoPedido Estado);
public record LineaGuardada(int PedidoId, string Codigo, string Nombre, string Categoria, int Cantidad, decimal PrecioUnitario);
public record PagoGuardado(int PedidoId, decimal Monto);
public record ServicioGuardado(string Codigo, string Nombre, string Categoria, decimal Precio, bool Activo);
public record VentaPeriodo(string Periodo, int Pedidos, decimal Vendido, decimal Cobrado);
public record CredencialGuardada(int Id, string Rol, byte[] Hash, byte[] Salt, int Fallos, DateTime? BloqueadoHasta);

// Contrato de acceso a datos: el negocio depende de esta interfaz, no de SQL Server.
public interface IRepositorio
{
    List<Servicio> ObtenerServicios();                  // solo los activos (catálogo)
    List<ServicioGuardado> ObtenerTodosServicios();     // activos e inactivos (administración)
    void CrearServicio(string codigo, string nombre, string categoria, decimal precio);
    void CambiarPrecio(string codigo, decimal precio);
    void CambiarActivo(string codigo, bool activo);

    List<PedidoGuardado> ObtenerPedidos();
    List<LineaGuardada> ObtenerLineas();
    List<PagoGuardado> ObtenerPagos();
    int CrearPedido(string nombre, string telefono, DateTime entrega);
    void AgregarLinea(int pedidoId, Servicio servicio, int cantidad);
    void CambiarEstado(int pedidoId, EstadoPedido estado);
    void RegistrarPago(int pedidoId, decimal monto, string metodo);
    List<VentaPeriodo> ObtenerVentas(bool porMes, DateTime desde, DateTime hasta);

    CredencialGuardada? ObtenerCredencial(string nombreUsuario);
    void RegistrarFallo(int usuarioId, int fallos, DateTime? bloqueadoHasta);
    void LimpiarFallos(int usuarioId);
}