using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISW123_PF_20243489.Servicios;

public class RegistroActividad
{
    private readonly List<string> _lineas = new();
    public IReadOnlyList<string> Lineas => _lineas;

    public RegistroActividad(GestorPedidos gestor)
    {
        gestor.PedidoCambiado += AlCambiarPedido;
    }

    private void AlCambiarPedido(object? sender, PedidoEventArgs e) =>
        _lineas.Add($"{DateTime.Now:HH:mm:ss} · Pedido #{e.Pedido.Numero}: {e.Accion}");
}