using ISW123_PF_20243489.Modelos;

namespace ISW123_PF_20243489.Servicios;

// Error genérico de la capa de datos, para que la presentación no dependa de SQL Server.
public class ErrorBaseDatosException : Exception
{
    public ErrorBaseDatosException(string mensaje, Exception inner) : base(mensaje, inner) { }
}

public class GestorPedidos
{
    private readonly IRepositorio _repo;
    private List<Pedido> _pedidos = new();
    private Dictionary<string, Servicio> _catalogo = new(StringComparer.OrdinalIgnoreCase);

    public event EventHandler<PedidoEventArgs>? PedidoCambiado;

    public IReadOnlyList<Pedido> Pedidos => _pedidos;
    public IReadOnlyCollection<Servicio> Catalogo => _catalogo.Values;

    public GestorPedidos(IRepositorio repo)
    {
        _repo = repo;
        Recargar();
    }

    // Lee catálogo, pedidos y líneas desde la base y reemplaza lo que hay en memoria.
    public void Recargar()
    {
        try
        {
            var catalogo = new Dictionary<string, Servicio>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in _repo.ObtenerServicios())
                catalogo[s.Codigo] = s;

            var pedidos = new Dictionary<int, Pedido>();
            foreach (var p in _repo.ObtenerPedidos())
                pedidos[p.Id] = Pedido.Restaurar(p.Id, new Cliente(p.Cliente, p.Telefono), p.Entrega, p.Estado);

            foreach (var l in _repo.ObtenerLineas())
            {
                if (pedidos.TryGetValue(l.PedidoId, out var pedido)
                    && catalogo.TryGetValue(l.CodigoServicio, out var servicio))
                    pedido.RestaurarLinea(servicio, l.Cantidad);
            }

            _catalogo = catalogo;
            _pedidos = pedidos.Values.OrderBy(p => p.Numero).ToList();
        }
        catch (Exception ex) when (ex is not PedidoInvalidoException)
        {
            throw new ErrorBaseDatosException("No se pudo leer la base de datos: " + ex.Message, ex);
        }
    }

    public Servicio ObtenerServicio(string codigo) =>
        _catalogo.TryGetValue(codigo, out var servicio)
            ? servicio
            : throw new PedidoInvalidoException($"No existe el servicio {codigo}.");

    public Pedido CrearPedido(Cliente cliente, DateTime fechaEntrega)
    {
        _ = new Pedido(0, cliente, fechaEntrega);   // valida la fecha antes de tocar la base

        int id = Persistir(() => _repo.CrearPedido(cliente.Nombre, cliente.Telefono, fechaEntrega));

        var pedido = new Pedido(id, cliente, fechaEntrega);
        _pedidos.Add(pedido);
        OnPedidoCambiado(pedido, "creado");
        return pedido;
    }

    public void AgregarLinea(int numero, string codigoServicio, int cantidad)
    {
        var pedido = ObtenerPedido(numero);
        var servicio = ObtenerServicio(codigoServicio);

        pedido.Agregar(servicio, cantidad);   // valida estado y cantidad en memoria
        Persistir(() => _repo.AgregarLinea(numero, servicio, cantidad));

        OnPedidoCambiado(pedido, $"se agregó {codigoServicio} x{cantidad}");
    }

    public void CambiarEstado(int numero, EstadoPedido nuevo)
    {
        var pedido = ObtenerPedido(numero);
        var anterior = pedido.Estado;

        pedido.CambiarEstado(nuevo);          // valida la transición en memoria
        Persistir(() => _repo.CambiarEstado(numero, nuevo));

        OnPedidoCambiado(pedido, $"{anterior} → {nuevo}");
    }

    public Pedido ObtenerPedido(int numero) =>
        _pedidos.FirstOrDefault(p => p.Numero == numero)
        ?? throw new PedidoInvalidoException($"No existe el pedido #{numero}.");

    public List<Pedido> Buscar(Func<Pedido, bool> filtro) =>
        _pedidos.Where(filtro).ToList();

    public Dictionary<EstadoPedido, int> ResumenPorEstado()
    {
        var resumen = new Dictionary<EstadoPedido, int>();
        foreach (var pedido in _pedidos)
            resumen[pedido.Estado] = resumen.GetValueOrDefault(pedido.Estado) + 1;
        return resumen;
    }

    // Guarda en la base; si falla, vuelve a leer para que memoria y base queden iguales.
    private T Persistir<T>(Func<T> operacion)
    {
        try { return operacion(); }
        catch (Exception ex) when (ex is not PedidoInvalidoException)
        {
            try { Recargar(); } catch { /* si tampoco se puede leer, se informa el error original */ }
            throw new ErrorBaseDatosException("No se pudo guardar en la base de datos: " + ex.Message, ex);
        }
    }

    private void Persistir(Action operacion) => Persistir<object?>(() => { operacion(); return null; });

    protected virtual void OnPedidoCambiado(Pedido pedido, string accion) =>
        PedidoCambiado?.Invoke(this, new PedidoEventArgs(pedido, accion));
}