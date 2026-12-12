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
        raiz = new TableLayoutPanel();
        fila1 = new FlowLayoutPanel();
        lblCliente = new Label();
        txtNombre = new TextBox();
        lblTelefono = new Label();
        txtTelefono = new TextBox();
        lblEntrega = new Label();
        dtpEntrega = new DateTimePicker();
        btnCrear = new Button();
        fila2 = new FlowLayoutPanel();
        lblServicio = new Label();
        cboServicio = new ComboBox();
        lblCantidad = new Label();
        nudCantidad = new NumericUpDown();
        btnAgregar = new Button();
        fila3 = new FlowLayoutPanel();
        lblEstado = new Label();
        cboEstado = new ComboBox();
        btnEstado = new Button();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        lblAviso = new Label();
        grid = new DataGridView();
        fila4 = new FlowLayoutPanel();
        btnExportar = new Button();
        btnCancelar = new Button();
        progreso = new ProgressBar();
        inferior = new TableLayoutPanel();
        txtReporte = new TextBox();
        lstActividad = new ListBox();
        raiz.SuspendLayout();
        fila1.SuspendLayout();
        fila2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
        fila3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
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
        raiz.Location = new Point(0, 0);
        raiz.Name = "raiz";
        raiz.RowCount = 6;
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        raiz.RowStyles.Add(new RowStyle());
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        raiz.Size = new Size(964, 701);
        raiz.TabIndex = 0;
        // 
        // fila1
        // 
        fila1.AutoSize = true;
        fila1.Controls.Add(lblCliente);
        fila1.Controls.Add(txtNombre);
        fila1.Controls.Add(lblTelefono);
        fila1.Controls.Add(txtTelefono);
        fila1.Controls.Add(lblEntrega);
        fila1.Controls.Add(dtpEntrega);
        fila1.Controls.Add(btnCrear);
        fila1.Dock = DockStyle.Fill;
        fila1.Location = new Point(3, 3);
        fila1.Name = "fila1";
        fila1.Padding = new Padding(4);
        fila1.Size = new Size(958, 39);
        fila1.TabIndex = 0;
        // 
        // lblCliente
        // 
        lblCliente.AutoSize = true;
        lblCliente.Location = new Point(10, 12);
        lblCliente.Margin = new Padding(6, 8, 3, 0);
        lblCliente.Name = "lblCliente";
        lblCliente.Size = new Size(47, 15);
        lblCliente.TabIndex = 0;
        lblCliente.Text = "Cliente:";
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(63, 7);
        txtNombre.MaxLength = 20;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(160, 23);
        txtNombre.TabIndex = 1;
        // 
        // lblTelefono
        // 
        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(232, 12);
        lblTelefono.Margin = new Padding(6, 8, 3, 0);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Size = new Size(56, 15);
        lblTelefono.TabIndex = 2;
        lblTelefono.Text = "Teléfono:";
        // 
        // txtTelefono
        // 
        txtTelefono.Location = new Point(294, 7);
        txtTelefono.MaxLength = 20;
        txtTelefono.Name = "txtTelefono";
        txtTelefono.Size = new Size(110, 23);
        txtTelefono.TabIndex = 3;
        // 
        // lblEntrega
        // 
        lblEntrega.AutoSize = true;
        lblEntrega.Location = new Point(413, 12);
        lblEntrega.Margin = new Padding(6, 8, 3, 0);
        lblEntrega.Name = "lblEntrega";
        lblEntrega.Size = new Size(50, 15);
        lblEntrega.TabIndex = 4;
        lblEntrega.Text = "Entrega:";
        // 
        // dtpEntrega
        // 
        dtpEntrega.Format = DateTimePickerFormat.Short;
        dtpEntrega.Location = new Point(469, 7);
        dtpEntrega.Name = "dtpEntrega";
        dtpEntrega.Size = new Size(100, 23);
        dtpEntrega.TabIndex = 5;
        // 
        // btnCrear
        // 
        btnCrear.AutoSize = true;
        btnCrear.Location = new Point(575, 7);
        btnCrear.Name = "btnCrear";
        btnCrear.Size = new Size(85, 25);
        btnCrear.TabIndex = 6;
        btnCrear.Text = "Crear pedido";
        // 
        // fila2
        // 
        fila2.AutoSize = true;
        fila2.Controls.Add(lblServicio);
        fila2.Controls.Add(cboServicio);
        fila2.Controls.Add(lblCantidad);
        fila2.Controls.Add(nudCantidad);
        fila2.Controls.Add(btnAgregar);
        fila2.Dock = DockStyle.Fill;
        fila2.Location = new Point(3, 48);
        fila2.Name = "fila2";
        fila2.Padding = new Padding(4);
        fila2.Size = new Size(958, 39);
        fila2.TabIndex = 1;
        // 
        // lblServicio
        // 
        lblServicio.AutoSize = true;
        lblServicio.Location = new Point(10, 12);
        lblServicio.Margin = new Padding(6, 8, 3, 0);
        lblServicio.Name = "lblServicio";
        lblServicio.Size = new Size(51, 15);
        lblServicio.TabIndex = 0;
        lblServicio.Text = "Servicio:";
        // 
        // cboServicio
        // 
        cboServicio.DropDownStyle = ComboBoxStyle.DropDownList;
        cboServicio.Location = new Point(67, 7);
        cboServicio.Name = "cboServicio";
        cboServicio.Size = new Size(240, 23);
        cboServicio.TabIndex = 1;
        // 
        // lblCantidad
        // 
        lblCantidad.AutoSize = true;
        lblCantidad.Location = new Point(316, 12);
        lblCantidad.Margin = new Padding(6, 8, 3, 0);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(58, 15);
        lblCantidad.TabIndex = 2;
        lblCantidad.Text = "Cantidad:";
        // 
        // nudCantidad
        // 
        nudCantidad.Location = new Point(380, 7);
        nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudCantidad.Name = "nudCantidad";
        nudCantidad.Size = new Size(80, 23);
        nudCantidad.TabIndex = 3;
        nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // btnAgregar
        // 
        btnAgregar.AutoSize = true;
        btnAgregar.Location = new Point(466, 7);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(183, 25);
        btnAgregar.TabIndex = 4;
        btnAgregar.Text = "Agregar al pedido seleccionado";
        // 
        // fila3
        // 
        fila3.AutoSize = true;
        fila3.Controls.Add(lblEstado);
        fila3.Controls.Add(cboEstado);
        fila3.Controls.Add(btnEstado);
        fila3.Controls.Add(lblBuscar);
        fila3.Controls.Add(txtBuscar);
        fila3.Controls.Add(lblAviso);
        fila3.Dock = DockStyle.Fill;
        fila3.Location = new Point(3, 93);
        fila3.Name = "fila3";
        fila3.Padding = new Padding(4);
        fila3.Size = new Size(958, 39);
        fila3.TabIndex = 2;
        // 
        // lblEstado
        // 
        lblEstado.AutoSize = true;
        lblEstado.Location = new Point(10, 12);
        lblEstado.Margin = new Padding(6, 8, 3, 0);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(45, 15);
        lblEstado.TabIndex = 0;
        lblEstado.Text = "Estado:";
        // 
        // cboEstado
        // 
        cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEstado.Location = new Point(61, 7);
        cboEstado.Name = "cboEstado";
        cboEstado.Size = new Size(120, 23);
        cboEstado.TabIndex = 1;
        // 
        // btnEstado
        // 
        btnEstado.AutoSize = true;
        btnEstado.Location = new Point(187, 7);
        btnEstado.Name = "btnEstado";
        btnEstado.Size = new Size(100, 25);
        btnEstado.TabIndex = 2;
        btnEstado.Text = "Cambiar estado";
        // 
        // lblBuscar
        // 
        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(296, 12);
        lblBuscar.Margin = new Padding(6, 8, 3, 0);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(45, 15);
        lblBuscar.TabIndex = 3;
        lblBuscar.Text = "Buscar:";
        // 
        // txtBuscar
        // 
        txtBuscar.Location = new Point(347, 7);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.PlaceholderText = "Buscar cliente...";
        txtBuscar.Size = new Size(160, 23);
        txtBuscar.TabIndex = 4;
        // 
        // lblAviso
        // 
        lblAviso.AutoSize = true;
        lblAviso.Location = new Point(516, 12);
        lblAviso.Margin = new Padding(6, 8, 3, 0);
        lblAviso.Name = "lblAviso";
        lblAviso.Size = new Size(35, 15);
        lblAviso.TabIndex = 5;
        lblAviso.Text = "Listo.";
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(3, 138);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(958, 254);
        grid.TabIndex = 3;
        // 
        // fila4
        // 
        fila4.AutoSize = true;
        fila4.Controls.Add(btnExportar);
        fila4.Controls.Add(btnCancelar);
        fila4.Controls.Add(progreso);
        fila4.Dock = DockStyle.Fill;
        fila4.Location = new Point(3, 398);
        fila4.Name = "fila4";
        fila4.Padding = new Padding(4);
        fila4.Size = new Size(958, 39);
        fila4.TabIndex = 4;
        // 
        // btnExportar
        // 
        btnExportar.AutoSize = true;
        btnExportar.Location = new Point(7, 7);
        btnExportar.Name = "btnExportar";
        btnExportar.Size = new Size(99, 25);
        btnExportar.TabIndex = 0;
        btnExportar.Text = "Generar reporte";
        // 
        // btnCancelar
        // 
        btnCancelar.AutoSize = true;
        btnCancelar.Enabled = false;
        btnCancelar.Location = new Point(112, 7);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(75, 25);
        btnCancelar.TabIndex = 1;
        btnCancelar.Text = "Cancelar";
        // 
        // progreso
        // 
        progreso.Location = new Point(193, 7);
        progreso.Name = "progreso";
        progreso.Size = new Size(250, 23);
        progreso.TabIndex = 2;
        // 
        // inferior
        // 
        inferior.ColumnCount = 2;
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        inferior.Controls.Add(txtReporte, 0, 0);
        inferior.Controls.Add(lstActividad, 1, 0);
        inferior.Dock = DockStyle.Fill;
        inferior.Location = new Point(3, 443);
        inferior.Name = "inferior";
        inferior.RowCount = 1;
        inferior.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inferior.Size = new Size(958, 255);
        inferior.TabIndex = 5;
        // 
        // txtReporte
        // 
        txtReporte.Dock = DockStyle.Fill;
        txtReporte.Font = new Font("Consolas", 9.5F);
        txtReporte.Location = new Point(3, 3);
        txtReporte.Multiline = true;
        txtReporte.Name = "txtReporte";
        txtReporte.ReadOnly = true;
        txtReporte.ScrollBars = ScrollBars.Both;
        txtReporte.Size = new Size(616, 249);
        txtReporte.TabIndex = 0;
        txtReporte.WordWrap = false;
        // 
        // lstActividad
        // 
        lstActividad.Dock = DockStyle.Fill;
        lstActividad.Location = new Point(625, 3);
        lstActividad.Name = "lstActividad";
        lstActividad.Size = new Size(330, 249);
        lstActividad.TabIndex = 1;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(964, 701);
        Controls.Add(raiz);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Imprenta y Fotocopiadora";
        raiz.ResumeLayout(false);
        raiz.PerformLayout();
        fila1.ResumeLayout(false);
        fila1.PerformLayout();
        fila2.ResumeLayout(false);
        fila2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
        fila3.ResumeLayout(false);
        fila3.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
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
    private TextBox txtReporte;
    private ListBox lstActividad;
}