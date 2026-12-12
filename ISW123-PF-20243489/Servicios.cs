using ISW123_PF_20243489.Modelos;
using ISW123_PF_20243489.Servicios;

namespace ISW123_PF_20243489;

// Ventana para que el administrador cree servicios, cambie precios y los active o desactive.
public class ServiciosForm : Form
{
    private readonly GestorPedidos _gestor;
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly TextBox _txtCodigo = new() { Width = 90, MaxLength = 10 };
    private readonly TextBox _txtNombre = new() { Width = 220, MaxLength = 80 };
    private readonly ComboBox _cboCategoria = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _nudPrecio = new()
    {
        Width = 90,
        DecimalPlaces = 2,
        Minimum = 0.01m,
        Maximum = 1000000m,
        Value = 1m
    };
    private readonly Button _btnCrear = new() { Text = "Crear servicio", AutoSize = true };
    private readonly Button _btnPrecio = new() { Text = "Cambiar precio del seleccionado", AutoSize = true };
    private readonly Button _btnActivo = new() { Text = "Activar / desactivar seleccionado", AutoSize = true };

    public ServiciosForm(GestorPedidos gestor)
    {
        _gestor = gestor;

        Text = "Administrar servicios";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(760, 420);
        MinimizeBox = false;
        MaximizeBox = false;

        _cboCategoria.DataSource = _gestor.CategoriasServicio.ToList();

        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        panel.Controls.Add(Etiqueta("Código:"));
        panel.Controls.Add(_txtCodigo);
        panel.Controls.Add(Etiqueta("Nombre:"));
        panel.Controls.Add(_txtNombre);
        panel.Controls.Add(Etiqueta("Categoría:"));
        panel.Controls.Add(_cboCategoria);
        panel.Controls.Add(Etiqueta("Precio:"));
        panel.Controls.Add(_nudPrecio);

        var acciones = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        acciones.Controls.Add(_btnCrear);
        acciones.Controls.Add(_btnPrecio);
        acciones.Controls.Add(_btnActivo);

        Controls.Add(_grid);
        Controls.Add(acciones);
        Controls.Add(panel);

        _btnCrear.Click += (s, e) => Ejecutar(() =>
        {
            _gestor.CrearServicio(_txtCodigo.Text, _txtNombre.Text, (string)_cboCategoria.SelectedItem!, _nudPrecio.Value);
            _txtCodigo.Clear();
            _txtNombre.Clear();
        });

        _btnPrecio.Click += (s, e) => Ejecutar(() =>
            _gestor.CambiarPrecio(CodigoSeleccionado(), _nudPrecio.Value));

        _btnActivo.Click += (s, e) => Ejecutar(() =>
        {
            var actual = ServicioSeleccionado();
            _gestor.CambiarActivo(actual.Codigo, !actual.Activo);
        });

        Tema.Aplicar(this);
        Cargar();
    }

    private static Label Etiqueta(string texto) =>
        new() { Text = texto, AutoSize = true, Margin = new Padding(6, 8, 3, 0) };

    private ServicioGuardado ServicioSeleccionado() =>
        _grid.CurrentRow?.DataBoundItem as ServicioGuardado
        ?? throw new PedidoInvalidoException("Seleccione un servicio de la tabla.");

    private string CodigoSeleccionado() => ServicioSeleccionado().Codigo;

    private void Cargar()
    {
        var codigo = (_grid.CurrentRow?.DataBoundItem as ServicioGuardado)?.Codigo;
        _grid.DataSource = _gestor.ListarServicios();

        foreach (DataGridViewRow fila in _grid.Rows)
        {
            if (fila.DataBoundItem is ServicioGuardado s && s.Codigo == codigo)
            {
                _grid.CurrentCell = fila.Cells[0];
                break;
            }
        }
    }

    private void Ejecutar(Action accion)
    {
        try
        {
            accion();
            Cargar();
        }
        catch (PedidoInvalidoException ex)
        {
            Aviso(ex.Message, "Regla del negocio");
        }
        catch (ArgumentException ex)
        {
            Aviso(ex.Message, "Dato inválido");
        }
        catch (ErrorBaseDatosException ex)
        {
            Aviso(ex.Message, "Base de datos");
        }
    }

    private static void Aviso(string mensaje, string titulo) =>
        MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
}