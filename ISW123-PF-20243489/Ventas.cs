using ISW123_PF_20243489.Modelos;
using ISW123_PF_20243489.Servicios;
using ISW123_PF_20243489.Utilidades;

namespace ISW123_PF_20243489;

// Reporte de ventas y cobros por día o por mes, en un rango de fechas.
public class VentasForm : Form
{
    private readonly GestorPedidos _gestor;
    private readonly ComboBox _cboAgrupar = new() { Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpDesde = new() { Width = 110, Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _dtpHasta = new() { Width = 110, Format = DateTimePickerFormat.Short };
    private readonly Button _btnGenerar = new() { Text = "Generar", AutoSize = true };
    private readonly Button _btnCerrar = new() { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly Label _lblTotales = new()
    {
        Dock = DockStyle.Bottom,
        Height = 34,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(8, 0, 0, 0),
        Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold)
    };

    public VentasForm(GestorPedidos gestor)
    {
        _gestor = gestor;

        Text = "Reporte de ventas";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 420);
        MinimizeBox = false;
        MaximizeBox = false;
        CancelButton = _btnCerrar;

        _cboAgrupar.Items.AddRange(new object[] { "Por día", "Por mes" });
        _cboAgrupar.SelectedIndex = 0;
        _dtpDesde.Value = DateTime.Today.AddMonths(-3);
        _dtpHasta.Value = DateTime.Today;

        var filtros = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        filtros.Controls.Add(Etiqueta("Agrupar:"));
        filtros.Controls.Add(_cboAgrupar);
        filtros.Controls.Add(Etiqueta("Desde:"));
        filtros.Controls.Add(_dtpDesde);
        filtros.Controls.Add(Etiqueta("Hasta:"));
        filtros.Controls.Add(_dtpHasta);
        filtros.Controls.Add(_btnGenerar);
        filtros.Controls.Add(_btnCerrar);

        Controls.Add(_grid);
        Controls.Add(_lblTotales);
        Controls.Add(filtros);

        _btnGenerar.Click += (s, e) => Generar();
        _btnCerrar.Click += (s, e) => Close();

        Tema.Aplicar(this);
        Generar();
    }

    private static Label Etiqueta(string texto) =>
        new() { Text = texto, AutoSize = true, Margin = new Padding(8, 8, 3, 0) };

    private void Generar()
    {
        try
        {
            var filas = _gestor.ReporteVentas(_cboAgrupar.SelectedIndex == 1, _dtpDesde.Value, _dtpHasta.Value);
            _grid.DataSource = filas;

            _grid.Columns["Periodo"]!.HeaderText = _cboAgrupar.SelectedIndex == 1 ? "Mes" : "Día";
            _grid.Columns["Pedidos"]!.HeaderText = "Pedidos";
            foreach (var nombre in new[] { "Vendido", "Cobrado" })
            {
                _grid.Columns[nombre]!.DefaultCellStyle.Format = "C2";
                _grid.Columns[nombre]!.DefaultCellStyle.FormatProvider = Extensiones.Cultura;
            }

            decimal vendido = filas.Sum(f => f.Vendido);
            decimal cobrado = filas.Sum(f => f.Cobrado);
            _lblTotales.Text = $"Vendido: {vendido.ComoPesos()}     Cobrado: {cobrado.ComoPesos()}     " +
                               $"Pedidos: {filas.Sum(f => f.Pedidos)}";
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