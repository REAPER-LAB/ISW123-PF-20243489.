using Microsoft.Data.SqlClient;
using ISW123_PF_20243489.Modelos;

namespace ISW123_PF_20243489.Datos;

public class RepositorioDatos : IRepositorio
{
    public List<Servicio> ObtenerServicios()
    {
        var lista = new List<Servicio>();
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(
            "SELECT Codigo, Nombre, Categoria, Precio FROM Servicios WHERE Activo = 1 ORDER BY ServicioId", cn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string codigo = r.GetString(0), nombre = r.GetString(1), categoria = r.GetString(2);
            decimal precio = r.GetDecimal(3);
            lista.Add(categoria == "Acabado"
                ? new ServicioAcabado(codigo, nombre, precio)
                : new ServicioImpresion(codigo, nombre, precio));
        }
        return lista;
    }

    public List<PedidoGuardado> ObtenerPedidos()
    {
        var lista = new List<PedidoGuardado>();
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(@"
            SELECT p.PedidoId, c.Nombre, ISNULL(c.Telefono, ''), p.FechaEntrega, p.Estado
            FROM Pedidos p JOIN Clientes c ON c.ClienteId = p.ClienteId
            ORDER BY p.PedidoId", cn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new PedidoGuardado(r.GetInt32(0), r.GetString(1), r.GetString(2),
                r.GetDateTime(3), Enum.Parse<EstadoPedido>(r.GetString(4))));
        return lista;
    }

    public List<LineaGuardada> ObtenerLineas()
    {
        var lista = new List<LineaGuardada>();
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(@"
            SELECT d.PedidoId, s.Codigo, d.Cantidad
            FROM DetallePedido d JOIN Servicios s ON s.ServicioId = d.ServicioId
            ORDER BY d.DetalleId", cn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new LineaGuardada(r.GetInt32(0), r.GetString(1), r.GetInt32(2)));
        return lista;
    }

    // Busca el cliente por nombre+teléfono; si no existe lo crea. Devuelve el PedidoId nuevo.
    public int CrearPedido(string nombre, string telefono, DateTime entrega)
    {
        using var cn = BaseDatos.Abrir();

        using var buscar = new SqlCommand(
            "SELECT TOP 1 ClienteId FROM Clientes WHERE Nombre = @n AND ISNULL(Telefono,'') = @t", cn);
        buscar.Parameters.AddWithValue("@n", nombre);
        buscar.Parameters.AddWithValue("@t", telefono ?? "");
        object? existente = buscar.ExecuteScalar();

        int clienteId;
        if (existente is int id) clienteId = id;
        else
        {
            using var nuevo = new SqlCommand(
                "INSERT INTO Clientes (Nombre, Telefono) OUTPUT INSERTED.ClienteId VALUES (@n, @t)", cn);
            nuevo.Parameters.AddWithValue("@n", nombre);
            nuevo.Parameters.AddWithValue("@t", string.IsNullOrWhiteSpace(telefono) ? DBNull.Value : telefono);
            clienteId = (int)nuevo.ExecuteScalar()!;
        }

        using var ped = new SqlCommand(@"
            INSERT INTO Pedidos (ClienteId, FechaEntrega, Estado)
            OUTPUT INSERTED.PedidoId VALUES (@c, @e, 'Pendiente')", cn);
        ped.Parameters.AddWithValue("@c", clienteId);
        ped.Parameters.AddWithValue("@e", entrega.Date);
        return (int)ped.ExecuteScalar()!;
    }

    public void AgregarLinea(int pedidoId, Servicio servicio, int cantidad)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(@"
            INSERT INTO DetallePedido (PedidoId, ServicioId, Cantidad, PrecioUnitario)
            SELECT @p, ServicioId, @q, @precio FROM Servicios WHERE Codigo = @cod", cn);
        cmd.Parameters.AddWithValue("@p", pedidoId);
        cmd.Parameters.AddWithValue("@q", cantidad);
        cmd.Parameters.AddWithValue("@precio", servicio.Precio);
        cmd.Parameters.AddWithValue("@cod", servicio.Codigo);
        cmd.ExecuteNonQuery();
    }

    public void CambiarEstado(int pedidoId, EstadoPedido estado)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand("UPDATE Pedidos SET Estado = @e WHERE PedidoId = @p", cn);
        cmd.Parameters.AddWithValue("@e", estado.ToString());
        cmd.Parameters.AddWithValue("@p", pedidoId);
        cmd.ExecuteNonQuery();
    }

    public CredencialGuardada? ObtenerCredencial(string nombreUsuario)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(@"
            SELECT UsuarioId, Rol, ClaveHash, Salt, IntentosFallidos, BloqueadoHasta
            FROM Usuarios WHERE NombreUsuario = @u", cn);
        cmd.Parameters.AddWithValue("@u", nombreUsuario);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new CredencialGuardada(r.GetInt32(0), r.GetString(1), (byte[])r[2], (byte[])r[3],
            r.GetInt32(4), r.IsDBNull(5) ? null : r.GetDateTime(5));
    }

    public void RegistrarFallo(int usuarioId, int fallos, DateTime? bloqueadoHasta)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(
            "UPDATE Usuarios SET IntentosFallidos = @f, BloqueadoHasta = @b WHERE UsuarioId = @id", cn);
        cmd.Parameters.AddWithValue("@f", fallos);
        cmd.Parameters.AddWithValue("@b", (object?)bloqueadoHasta ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", usuarioId);
        cmd.ExecuteNonQuery();
    }

    public void LimpiarFallos(int usuarioId) => RegistrarFallo(usuarioId, 0, null);
}