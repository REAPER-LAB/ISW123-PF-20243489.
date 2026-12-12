using ISW123_PF_20243489.Modelos;
using ISW123_PF_20243489.Servicios;
using ISW123_PF_20243489.Utilidades;

namespace ISW123_PF_20243489;

// Ventana de pagos de un pedido: muestra total, pagado y saldo, y registra nuevos abonos.
public class PagosForm : Form
{
    private readonly GestorPedidos _gestor;
    private readonly int _numero;

    private readonly Label _lblPedido = new() { AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold) };
    private readonly Label _lblTotal = new() { AutoSize = true };
    private readonly Label _lblPagado = new() { AutoSize = true };
    private readonly Label _lblSaldo = new() { AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold) };
    private readonly NumericUpDown _nudMonto = new()
    {
        Width = 120,
        DecimalPlaces = 2,
        Minimum = 0.01m,
        Maximum = 1000000m,
        Value = 1m
    };
    private readonly ComboBox _cboMetodo = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnRegistrar = new() { Text = "Registrar pago", AutoSize = true };
    private readonly Button _btnCerrar = new() { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };

    public PagosForm(GestorPedidos gestor, int numeroPedido)
    {
        _gestor = gestor;
        _numero = numeroPedido;

        Text = "Pagos del pedido";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        CancelButton = _btnCerrar;

        _cboMetodo.DataSource = _gestor.Metodos.ToList();

        var tabla = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Padding = new Padding(14)
        };

        tabla.Controls.Add(_lblPedido, 0, 0);
        tabla.SetColumnSpan(_lblPedido, 2);
        Fila(tabla, 1, "Total:", _lblTotal);
        Fila(tabla, 2, "Pagado:", _lblPagado);
        Fila(tabla, 3, "Saldo pendiente:", _lblSaldo);
        Fila(tabla, 4, "Monto a pagar:", _nudMonto);
        Fila(tabla, 5, "Método:", _cboMetodo);

        var botones = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
        botones.Controls.Add(_btnRegistrar);
        botones.Controls.Add(_btnCerrar);
        tabla.Controls.Add(botones, 1, 6);

        Controls.Add(tabla);

        _btnRegistrar.Click += (s, e) => Registrar();
        _btnCerrar.Click += (s, e) => Close();

        Tema.Aplicar(this);
        Mostrar();
    }

    private static void Fila(TableLayoutPanel tabla, int fila, string texto, Control control)
    {
        tabla.Controls.Add(new Label { Text = texto, AutoSize = true, Margin = new Padding(3, 8, 10, 3) }, 0, fila);
        tabla.Controls.Add(control, 1, fila);
    }

    private void Mostrar()
    {
        var pedido = _gestor.ObtenerPedido(_numero);
        _lblPedido.Text = $"Pedido #{pedido.Numero} - {pedido.Cliente.Nombre} ({pedido.Estado})";
        _lblTotal.Text = pedido.Total.ComoPesos();
        _lblPagado.Text = pedido.Pagado.ComoPesos();
        _lblSaldo.Text = pedido.Saldo.ComoPesos();

        // Sugiere el saldo restante como monto del próximo pago.
        if (pedido.Saldo > 0)
            _nudMonto.Value = Math.Min(_nudMonto.Maximum, Math.Max(_nudMonto.Minimum, pedido.Saldo));
    }

    private void Registrar()
    {
        try
        {
            _gestor.RegistrarPago(_numero, _nudMonto.Value, (string)_cboMetodo.SelectedItem!);
            Mostrar();
        }
        catch (PedidoInvalidoException ex)
        {
            Aviso(ex.Message, "Regla del negocio");
        }
        catch (ErrorBaseDatosException ex)
        {
            Aviso(ex.Message, "Base de datos");
        }
    }

    private static void Aviso(string mensaje, string titulo) =>
        MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
}