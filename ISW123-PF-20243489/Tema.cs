namespace ISW123_PF_20243489;

// Estilo visual común: colores, fuente, botones y tablas. Se aplica con Tema.Aplicar(this).
public static class Tema
{
    public static readonly Color Primario = Color.FromArgb(31, 78, 121);      // azul oscuro
    public static readonly Color PrimarioClaro = Color.FromArgb(46, 117, 182);
    public static readonly Color Fondo = Color.FromArgb(244, 246, 249);
    public static readonly Color Texto = Color.FromArgb(33, 37, 41);
    public static readonly Color Secundario = Color.FromArgb(108, 117, 125);  // gris
    public static readonly Color Deshabilitado = Color.FromArgb(190, 196, 203);
    public static readonly Color Alterna = Color.FromArgb(236, 242, 249);
    public static readonly Font Fuente = new("Segoe UI", 9.5F);

    private static readonly string[] BotonesSecundarios = { "Cancelar", "Cerrar", "Salir" };

    public static void Aplicar(Form formulario)
    {
        formulario.BackColor = Fondo;
        formulario.Font = Fuente;
        formulario.ForeColor = Texto;
        Estilizar(formulario);
    }

    private static void Estilizar(Control padre)
    {
        foreach (Control c in padre.Controls)
        {
            switch (c)
            {
                case Button b:
                    EstiloBoton(b);
                    break;
                case DataGridView g:
                    EstiloTabla(g);
                    break;
                case Label l:
                    if (l.Font.Size >= 11F)
                        l.ForeColor = Primario;                 // títulos
                    else if (l.ForeColor == SystemColors.ControlText)
                        l.ForeColor = Texto;                    // respeta colores puestos a propósito (errores)
                    break;
                case TextBox t:
                    t.BackColor = Color.White;
                    break;
                case ListBox lb:
                    lb.BackColor = Color.White;
                    lb.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Color.White;
                    break;
            }

            if (c.HasChildren)
                Estilizar(c);
        }
    }

    private static void EstiloBoton(Button b)
    {
        bool secundario = BotonesSecundarios.Contains(b.Text);

        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.Cursor = Cursors.Hand;
        b.MinimumSize = new Size(0, 30);
        b.Padding = new Padding(8, 2, 8, 2);

        void Pintar()
        {
            var normal = secundario ? Secundario : Primario;
            b.BackColor = b.Enabled ? normal : Deshabilitado;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = secundario ? Color.FromArgb(90, 98, 104) : PrimarioClaro;
            b.FlatAppearance.MouseDownBackColor = Primario;
        }

        Pintar();
        b.EnabledChanged += (s, e) => Pintar();
    }

    private static void EstiloTabla(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.GridColor = Color.FromArgb(222, 226, 230);
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.RowHeadersVisible = false;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 34;

        g.ColumnHeadersDefaultCellStyle.BackColor = Primario;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primario;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.ForeColor = Texto;
        g.DefaultCellStyle.SelectionBackColor = PrimarioClaro;
        g.DefaultCellStyle.SelectionForeColor = Color.White;
        g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = Alterna;
        g.RowTemplate.Height = 30;
    }
}