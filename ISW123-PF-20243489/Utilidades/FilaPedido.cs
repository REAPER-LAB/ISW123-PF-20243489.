using System.ComponentModel;
using ISW123_PF_20243489.Modelos;

namespace ISW123_PF_20243489.Utilidades;

// Vista plana de un pedido: lo que se muestra en la tabla y en el reporte.
public class FilaPedido
{
    [Columna("Nº", 1)]
    public int Numero { get; init; }

    [Columna("Cliente", 2)]
    public string Cliente { get; init; } = "";

    [Columna("Entrega", 3)]
    public DateTime Entrega { get; init; }

    [Columna("Estado", 4)]
    public EstadoPedido Estado { get; init; }

    [Columna("Total", 5)]
    public decimal Total { get; init; }

    [Columna("Pagado", 6)]
    public decimal Pagado { get; init; }

    [Columna("Saldo", 7)]
    public decimal Saldo { get; init; }

    [Browsable(false)]   // no se muestra como columna; solo sirve para resaltar la fila
    public bool Atrasado { get; init; }

    public static FilaPedido Desde(Pedido pedido) => new()
    {
        Numero = pedido.Numero,
        Cliente = pedido.Cliente.Nombre,
        Entrega = pedido.FechaEntrega,
        Estado = pedido.Estado,
        Total = pedido.Total,
        Pagado = pedido.Pagado,
        Saldo = pedido.Saldo,
        Atrasado = pedido.EstaAtrasado
    };
}