using System.Collections;

namespace ISW123_PF_20243489.Modelos;

public enum EstadoPedido
{
    Pendiente,
    EnProceso,
    Listo,
    Entregado,
    Cancelado
}

public class PedidoInvalidoException : Exception
{
    public PedidoInvalidoException(string mensaje) : base(mensaje) { }
}

public record DetallePedido(Servicio Servicio, int Cantidad)
{
    public decimal Subtotal { get; } = Servicio.CalcularSubtotal(Cantidad);
}

public class Pedido : IEnumerable<DetallePedido>
{
    private readonly List<DetallePedido> _detalles = new();

    public int Numero { get; }
    public Cliente Cliente { get; }
    public DateTime FechaEntrega { get; }
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Pendiente;
    public decimal Total => _detalles.Sum(d => d.Subtotal);

    // Pedido nuevo: se valida que la entrega no sea en el pasado.
    public Pedido(int numero, Cliente cliente, DateTime fechaEntrega)
    {
        if (fechaEntrega.Date < DateTime.Today)
            throw new PedidoInvalidoException("La entrega no puede ser en una fecha pasada.");

        Numero = numero;
        Cliente = cliente;
        FechaEntrega = fechaEntrega.Date;
    }

    // Constructor privado usado solo al cargar un pedido ya guardado en la base de datos.
    private Pedido(int numero, Cliente cliente, DateTime fechaEntrega, EstadoPedido estado)
    {
        Numero = numero;
        Cliente = cliente;
        FechaEntrega = fechaEntrega.Date;
        Estado = estado;
    }

    // Reconstruye un pedido existente: no valida la fecha (puede ser pasada) y conserva su estado.
    public static Pedido Restaurar(int numero, Cliente cliente, DateTime fechaEntrega, EstadoPedido estado) =>
        new(numero, cliente, fechaEntrega, estado);

    // Reconstruye una línea ya guardada: no exige que el pedido esté pendiente.
    public void RestaurarLinea(Servicio servicio, int cantidad) =>
        _detalles.Add(new DetallePedido(servicio, cantidad));

    public void Agregar(Servicio servicio, int cantidad)
    {
        if (Estado != EstadoPedido.Pendiente)
            throw new PedidoInvalidoException("Solo se puede modificar un pedido pendiente.");

        _detalles.Add(new DetallePedido(servicio, cantidad));
    }

    public void CambiarEstado(EstadoPedido nuevo)
    {
        bool permitido = (Estado, nuevo) switch
        {
            (EstadoPedido.Pendiente, EstadoPedido.EnProceso) => _detalles.Count > 0,
            (EstadoPedido.EnProceso, EstadoPedido.Listo) => true,
            (EstadoPedido.Listo, EstadoPedido.Entregado) => true,
            (EstadoPedido.Pendiente or EstadoPedido.EnProceso, EstadoPedido.Cancelado) => true,
            _ => false
        };

        if (!permitido)
            throw new PedidoInvalidoException($"No se puede pasar de {Estado} a {nuevo}.");

        Estado = nuevo;
    }

    public IEnumerator<DetallePedido> GetEnumerator() => _detalles.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}