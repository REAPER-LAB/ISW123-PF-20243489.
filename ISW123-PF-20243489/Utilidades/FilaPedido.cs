using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ISW123_PF_20243489.Modelos;

namespace ISW123_PF_20243489.Utilidades;

public class FilaPedido
{
    [Columna("N°", 1)] public int Numero { get; init; }
    [Columna("Cliente", 2)] public string Cliente { get; init; } = "";
    [Columna("Entrega", 3)] public DateTime Entrega { get; init; }
    [Columna("Estado", 4)] public EstadoPedido Estado { get; init; }
    [Columna("Total", 5)] public decimal Total { get; init; }

    public static FilaPedido Desde(Pedido p) => new()
    {
        Numero = p.Numero,
        Cliente = p.Cliente.Nombre,
        Entrega = p.FechaEntrega,
        Estado = p.Estado,
        Total = p.Total
    };
}