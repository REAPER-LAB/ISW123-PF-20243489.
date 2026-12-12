using ISW123_PF_20243489.Modelos;
using ISW123_PF_20243489.Servicios;
using ISW123_PF_20243489.Utilidades;

namespace ISW123_PF_20243489;

public partial class Form1 : Form
{
    private readonly GestorPedidos _gestor;
    private readonly RegistroActividad _registro;
    private CancellationTokenSource? _cts;
    private readonly Usuario _usuario;

    public Form1(Usuario usuario, GestorPedidos gestor)
    {
        InitializeComponent();
        _usuario = usuario;
        _gestor = gestor;
        Text += $" · {usuario.NombreUsuario} ({usuario.Rol})";

        // Suscriptor 1: registro de actividad. Suscriptor 2: aviso en pantalla (lambda).
        _registro = new RegistroActividad(_gestor);
        _gestor.PedidoCambiado += (s, e) =>
        {
            lblAviso.Text = $"Pedido #{e.Pedido.Numero}: {e.Accion}";
            lstActividad.Items.Clear();
            lstActividad.Items.AddRange(_registro.Lineas.Cast<object>().ToArray());
            RefrescarPedidos();
        };

        cboServicio.DataSource = _gestor.Catalogo.ToList();
        cboEstado.DataSource = Enum.GetValues<EstadoPedido>();
        dtpEntrega.Value = DateTime.Today.AddDays(1);

        btnCrear.Click += (s, e) => Ejecutar(() =>
        {
            var cliente = new Cliente(txtNombre.Text, txtTelefono.Text);
            _gestor.CrearPedido(cliente, dtpEntrega.Value);
            txtNombre.Clear();
            txtTelefono.Clear();
        });

        btnAgregar.Click += (s, e) => Ejecutar(() =>
        {
            var servicio = (Servicio)cboServicio.SelectedItem!;
            _gestor.AgregarLinea(NumeroSeleccionado(), servicio.Codigo, (int)nudCantidad.Value);
        });

        btnEstado.Click += (s, e) => Ejecutar(() =>
        {
            var nuevo = (EstadoPedido)cboEstado.SelectedItem!;
            if (nuevo == EstadoPedido.Cancelado && _usuario.Rol != RolUsuario.Administrador)
                throw new PedidoInvalidoException("Solo un administrador puede cancelar pedidos.");

            _gestor.CambiarEstado(NumeroSeleccionado(), nuevo);
        });

        txtBuscar.TextChanged += (s, e) => RefrescarPedidos();
        btnExportar.Click += BtnExportar_Click;
        btnCancelar.Click += (s, e) => _cts?.Cancel();

        btnPagos.Click += (s, e) => Ejecutar(AbrirPagos);
        btnVentas.Click += (s, e) => Ejecutar(AbrirVentas);
        btnServicios.Enabled = _usuario.Rol == RolUsuario.Administrador;
        btnServicios.Click += (s, e) => Ejecutar(AbrirServicios);

        Tema.Aplicar(this);
        RefrescarPedidos();
    }

    private int NumeroSeleccionado() =>
        grid.CurrentRow?.DataBoundItem is FilaPedido fila
            ? fila.Numero
            : throw new PedidoInvalidoException("Seleccione un pedido de la tabla.");

    private void RefrescarPedidos()
    {
        int? seleccionado = grid.CurrentRow?.DataBoundItem is FilaPedido actual ? actual.Numero : null;

        var texto = txtBuscar.Text.Trim();
        var pedidos = texto.Length == 0
            ? _gestor.Pedidos.ToList()
            : _gestor.Buscar(p => p.Cliente.Nombre.ContieneIgnorandoMayusculas(texto));

        grid.DataSource = pedidos.Select(FilaPedido.Desde).ToList();

        foreach (var nombre in new[] { "Total", "Pagado", "Saldo" })
        {
            if (grid.Columns.Contains(nombre))
            {
                grid.Columns[nombre]!.DefaultCellStyle.Format = "C2";
                grid.Columns[nombre]!.DefaultCellStyle.FormatProvider = Extensiones.Cultura;
            }
        }

        // Alerta de entrega: en rojo los pedidos cuya fecha ya pasó y aún no están listos.
        foreach (DataGridViewRow fila in grid.Rows)
        {
            if (fila.DataBoundItem is FilaPedido atrasado && atrasado.Atrasado)
            {
                fila.DefaultCellStyle.BackColor = Color.MistyRose;
                fila.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
        }

        foreach (DataGridViewRow fila in grid.Rows)
        {
            if (fila.DataBoundItem is FilaPedido f && f.Numero == seleccionado)
            {
                grid.CurrentCell = fila.Cells[0];
                break;
            }
        }
    }

    // Ningún dato inválido cierra el programa: cada excepción se atrapa por tipo.
    private void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (PedidoInvalidoException ex)
        {
            Mostrar(ex.Message, "Regla del negocio");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Mostrar(ex.Message, "Cantidad inválida");
        }
        catch (ArgumentException ex)
        {
            Mostrar(ex.Message, "Dato inválido");
        }
        catch (ErrorBaseDatosException ex)
        {
            Mostrar(ex.Message, "Base de datos");
            RefrescarPedidos();
        }
    }

    private void AbrirPagos()
    {
        int numero = NumeroSeleccionado();
        using var ventana = new PagosForm(_gestor, numero);
        ventana.ShowDialog(this);
        RefrescarPedidos();
    }

    private void AbrirVentas()
    {
        using var ventana = new VentasForm(_gestor);
        ventana.ShowDialog(this);
    }

    private void AbrirServicios()
    {
        if (_usuario.Rol != RolUsuario.Administrador)
            throw new PedidoInvalidoException("Solo un administrador puede administrar servicios.");

        using var ventana = new ServiciosForm(_gestor);
        ventana.ShowDialog(this);
        cboServicio.DataSource = _gestor.Catalogo.ToList();
    }

    private static void Mostrar(string mensaje, string titulo = "Aviso") =>
        MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private async void BtnExportar_Click(object? sender, EventArgs e)
    {
        _cts = new CancellationTokenSource();
        btnExportar.Enabled = false;
        btnCancelar.Enabled = true;
        progreso.Value = 0;
        txtReporte.Clear();

        try
        {
            var filas = _gestor.Pedidos.Select(FilaPedido.Desde).ToList();
            if (filas.Count == 0)
                throw new PedidoInvalidoException("No hay pedidos para exportar.");

            var avance = new Progress<int>(v => progreso.Value = v);
            txtReporte.Text = await GenerarAsync(filas, avance, _cts.Token);
            lblAviso.Text = "Reporte generado.";
        }
        catch (PedidoInvalidoException ex)
        {
            Mostrar(ex.Message, "Regla del negocio");
        }
        catch (OperationCanceledException)
        {
            lblAviso.Text = "Exportación cancelada.";
            progreso.Value = 0;
        }
        finally
        {
            btnExportar.Enabled = true;
            btnCancelar.Enabled = false;
            _cts?.Dispose();
        }
    }

    private static async Task<string> GenerarAsync(
        List<FilaPedido> filas, IProgress<int> progreso, CancellationToken ct)
    {
        var procesadas = new List<FilaPedido>();
        for (int i = 0; i < filas.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            await Task.Delay(500, ct);   // simula trabajo pesado sin congelar la ventana
            procesadas.Add(filas[i]);
            progreso.Report((i + 1) * 100 / filas.Count);
        }
        return new ReporteTabla<FilaPedido>().Generar(procesadas);
    }
}