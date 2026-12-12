using ISW123_PF_20243489.Datos;
using ISW123_PF_20243489.Modelos;
using ISW123_PF_20243489.Servicios;

namespace ISW123_PF_20243489;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try { BaseDatos.Abrir().Dispose(); }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo conectar a ImprentaDB. Verifique que SQL Server esté en ejecución y que ejecutó ImprentaDB.sql.\n\n" + ex.Message,
                "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        IRepositorio repositorio = new RepositorioDatos();

        using var login = new LoginForm(new ServicioAutenticacion(repositorio));
        if (login.ShowDialog() != DialogResult.OK)
            return;

        GestorPedidos gestor;
        try { gestor = new GestorPedidos(repositorio); }
        catch (ErrorBaseDatosException ex)
        {
            MessageBox.Show(ex.Message, "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new Form1(login.UsuarioActual!, gestor));
    }
}