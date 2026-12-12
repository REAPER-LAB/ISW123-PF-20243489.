#nullable disable
namespace ISW123_PF_20243489;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        raiz = new TableLayoutPanel();
        fila1 = new FlowLayoutPanel();
        fila2 = new FlowLayoutPanel();
        fila3 = new FlowLayoutPanel();
        fila4 = new FlowLayoutPanel();
        inferior = new TableLayoutPanel();
        lblCliente = new Label();
        lblTelefono = new Label();
        lblEntrega = new Label();
        lblServicio = new Label();
        lblCantidad = new Label();
        lblEstado = new Label();
        lblBuscar = new Label();
        lblAviso = new Label();
        txtNombre = new TextBox();
        txtTelefono = new TextBox();
        dtpEntrega = new DateTimePicker();
        btnCrear = new Button();
        cboServicio = new ComboBox();
        nudCantidad = new NumericUpDown();
        btnAgregar = new Button();
        cboEstado = new ComboBox();
        btnEstado = new Button();
        txtBuscar = new TextBox();
        grid = new DataGridView();
        btnExportar = new Button();
        btnCancelar = new Button();
        progreso = new ProgressBar();
        btnPagos = new Button();
        btnServicios = new Button();
        btnVentas = new Button();
        txtReporte = new TextBox();
        lstActividad = new ListBox();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        raiz.SuspendLayout();
        fila1.SuspendLayout();
        fila2.SuspendLayout();
        fila3.SuspendLayout();
        fila4.SuspendLayout();
        inferior.SuspendLayout();
        SuspendLayout();
        //
        // raiz
        //
        raiz.ColumnCount = 1;
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.Controls.Add(fila1, 0, 0);
        raiz.Controls.Add(fila2, 0, 1);
        raiz.Controls.Add(fila3, 0, 2);
        raiz.Controls.Add(grid, 0, 3);
        raiz.Controls.Add(fila4, 0, 4);
        raiz.Controls.Add(inferior, 0, 5);
        raiz.Dock = DockStyle.Fill;
        raiz.Name = "raiz";
        raiz.RowCount = 6;
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        //
        // fila1
        //
        fila1.AutoSize = true;
        fila1.Dock = DockStyle.Fill;
        fila1.Controls.Add(lblCliente);
        fila1.Controls.Add(txtNombre);
        fila1.Controls.Add(lblTelefono);
        fila1.Controls.Add(txtTelefono);
        fila1.Controls.Add(lblEntrega);
        fila1.Controls.Add(dtpEntrega);
        fila1.Controls.Add(btnCrear);
        fila1.Name = "fila1";
        fila1.Padding = new Padding(4);
        //
        // fila2
        //
        fila2.AutoSize = true;
        fila2.Dock = DockStyle.Fill;
        fila2.Controls.Add(lblServicio);
        fila2.Controls.Add(cboServicio);
        fila2.Controls.Add(lblCantidad);
        fila2.Controls.Add(nudCantidad);
        fila2.Controls.Add(btnAgregar);
        fila2.Name = "fila2";
        fila2.Padding = new Padding(4);
        //
        // fila3
        //
        fila3.AutoSize = true;
        fila3.Dock = DockStyle.Fill;
        fila3.Controls.Add(lblEstado);
        fila3.Controls.Add(cboEstado);
        fila3.Controls.Add(btnEstado);
        fila3.Controls.Add(lblBuscar);
        fila3.Controls.Add(txtBuscar);
        fila3.Controls.Add(lblAviso);
        fila3.Name = "fila3";
        fila3.Padding = new Padding(4);
        //
        // fila4
        //
        fila4.AutoSize = true;
        fila4.Dock = DockStyle.Fill;
        fila4.Controls.Add(btnExportar);
        fila4.Controls.Add(btnCancelar);
        fila4.Controls.Add(progreso);
        fila4.Controls.Add(btnPagos);
        fila4.Controls.Add(btnServicios);
        fila4.Controls.Add(btnVentas);
        fila4.Name = "fila4";
        fila4.Padding = new Padding(4);
        //
        // inferior
        //
        inferior.ColumnCount = 2;
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        inferior.Controls.Add(txtReporte, 0, 0);
        inferior.Controls.Add(lstActividad, 1, 0);
        inferior.Dock = DockStyle.Fill;
        inferior.Name = "inferior";
        inferior.RowCount = 1;
        inferior.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // etiquetas
        //
        lblCliente.AutoSize = true;
        lblCliente.Margin = new Padding(6, 8, 3, 0);
        lblCliente.Name = "lblCliente";
        lblCliente.Text = "Cliente:";
        lblTelefono.AutoSize = true;
        lblTelefono.Margin = new Padding(6, 8, 3, 0);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Text = "Teléfono:";
        lblEntrega.AutoSize = true;
        lblEntrega.Margin = new Padding(6, 8, 3, 0);
        lblEntrega.Name = "lblEntrega";
        lblEntrega.Text = "Entrega:";
        lblServicio.AutoSize = true;
        lblServicio.Margin = new Padding(6, 8, 3, 0);
        lblServicio.Name = "lblServicio";
        lblServicio.Text = "Servicio:";
        lblCantidad.AutoSize = true;
        lblCantidad.Margin = new Padding(6, 8, 3, 0);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Text = "Cantidad:";
        lblEstado.AutoSize = true;
        lblEstado.Margin = new Padding(6, 8, 3, 0);
        lblEstado.Name = "lblEstado";
        lblEstado.Text = "Estado:";
        lblBuscar.AutoSize = true;
        lblBuscar.Margin = new Padding(6, 8, 3, 0);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Text = "Buscar:";
        lblAviso.AutoSize = true;
        lblAviso.Margin = new Padding(6, 8, 3, 0);
        lblAviso.Name = "lblAviso";
        lblAviso.Text = "Listo.";
        //
        // fila 1
        //
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(160, 23);
        txtTelefono.Name = "txtTelefono";
        txtTelefono.Size = new Size(110, 23);
        dtpEntrega.Format = DateTimePickerFormat.Short;
        dtpEntrega.Name = "dtpEntrega";
        dtpEntrega.Size = new Size(100, 23);
        btnCrear.AutoSize = true;
        btnCrear.Name = "btnCrear";
        btnCrear.Text = "Crear pedido";
        //
        // fila 2
        //
        cboServicio.DropDownStyle = ComboBoxStyle.DropDownList;
        cboServicio.Name = "cboServicio";
        cboServicio.Size = new Size(240, 23);
        nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudCantidad.Name = "nudCantidad";
        nudCantidad.Size = new Size(80, 23);
        nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
        btnAgregar.AutoSize = true;
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Text = "Agregar al pedido seleccionado";
        //
        // fila 3
        //
        cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEstado.Name = "cboEstado";
        cboEstado.Size = new Size(120, 23);
        btnEstado.AutoSize = true;
        btnEstado.Name = "btnEstado";
        btnEstado.Text = "Cambiar estado";
        txtBuscar.Name = "txtBuscar";
        txtBuscar.PlaceholderText = "Buscar cliente...";
        txtBuscar.Size = new Size(160, 23);
        //
        // grid
        //
        grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Dock = DockStyle.Fill;
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        //
        // fila 4
        //
        btnExportar.AutoSize = true;
        btnExportar.Name = "btnExportar";
        btnExportar.Text = "Generar reporte";
        btnCancelar.AutoSize = true;
        btnCancelar.Enabled = false;
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Text = "Cancelar";
        progreso.Name = "progreso";
        progreso.Size = new Size(180, 23);
        btnPagos.AutoSize = true;
        btnPagos.Margin = new Padding(12, 3, 3, 3);
        btnPagos.Name = "btnPagos";
        btnPagos.Text = "Pagos del pedido...";
        btnServicios.AutoSize = true;
        btnServicios.Name = "btnServicios";
        btnServicios.Text = "Administrar servicios...";
        btnVentas.AutoSize = true;
        btnVentas.Name = "btnVentas";
        btnVentas.Text = "Reporte de ventas...";
        //
        // inferior
        //
        txtReporte.Dock = DockStyle.Fill;
        txtReporte.Font = new System.Drawing.Font("Consolas", 9.5F);
        txtReporte.Multiline = true;
        txtReporte.Name = "txtReporte";
        txtReporte.ReadOnly = true;
        txtReporte.ScrollBars = ScrollBars.Both;
        txtReporte.WordWrap = false;
        lstActividad.Dock = DockStyle.Fill;
        lstActividad.Name = "lstActividad";
        //
        // Form1
        //
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 701);
        Controls.Add(raiz);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Imprenta y Fotocopiadora";
        ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        raiz.ResumeLayout(false);
        raiz.PerformLayout();
        fila1.ResumeLayout(false);
        fila1.PerformLayout();
        fila2.ResumeLayout(false);
        fila2.PerformLayout();
        fila3.ResumeLayout(false);
        fila3.PerformLayout();
        fila4.ResumeLayout(false);
        fila4.PerformLayout();
        inferior.ResumeLayout(false);
        inferior.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel raiz;
    private TableLayoutPanel inferior;
    private FlowLayoutPanel fila1;
    private FlowLayoutPanel fila2;
    private FlowLayoutPanel fila3;
    private FlowLayoutPanel fila4;
    private Label lblCliente;
    private Label lblTelefono;
    private Label lblEntrega;
    private Label lblServicio;
    private Label lblCantidad;
    private Label lblEstado;
    private Label lblBuscar;
    private Label lblAviso;
    private TextBox txtNombre;
    private TextBox txtTelefono;
    private DateTimePicker dtpEntrega;
    private Button btnCrear;
    private ComboBox cboServicio;
    private NumericUpDown nudCantidad;
    private Button btnAgregar;
    private ComboBox cboEstado;
    private Button btnEstado;
    private TextBox txtBuscar;
    private DataGridView grid;
    private Button btnExportar;
    private Button btnCancelar;
    private ProgressBar progreso;
    private Button btnPagos;
    private Button btnServicios;
    private Button btnVentas;
    private TextBox txtReporte;
    private ListBox lstActividad;
}