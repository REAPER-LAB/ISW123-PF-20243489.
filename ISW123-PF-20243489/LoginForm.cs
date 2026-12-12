using ISW123_PF_20243489.Modelos;
using ISW123_PF_20243489.Servicios;

namespace ISW123_PF_20243489;

public partial class LoginForm : Form
{
    private readonly ServicioAutenticacion _autenticacion;

    public Usuario? UsuarioActual { get; private set; }

    public LoginForm(ServicioAutenticacion autenticacion)
    {
        InitializeComponent();
        _autenticacion = autenticacion;
        btnEntrar.Click += BtnEntrar_Click;
        Tema.Aplicar(this);
    }

    private void BtnEntrar_Click(object? sender, EventArgs e)
    {
        try
        {
            UsuarioActual = _autenticacion.Iniciar(txtUsuario.Text, txtClave.Text);
            DialogResult = DialogResult.OK;
        }
        catch (CredencialesInvalidasException ex)
        {
            lblError.Text = ex.Message;
            txtClave.Clear();
            txtClave.Focus();
        }
        catch (Exception ex) when (ex is not CredencialesInvalidasException)
        {
            lblError.Text = "Error de base de datos: " + ex.Message;
        }
    }
}