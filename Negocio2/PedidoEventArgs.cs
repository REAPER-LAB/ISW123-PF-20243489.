using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ISW123_PF_20243489.Modelos;

namespace ISW123_PF_20243489.Servicios;

public class PedidoEventArgs : EventArgs
{
    public Pedido Pedido { get; }
    public string Accion { get; }

    public PedidoEventArgs(Pedido pedido, string accion)
    {
        Pedido = pedido;
        Accion = accion;
    }
}