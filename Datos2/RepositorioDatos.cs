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
            SELECT d.PedidoId, s.Codigo, s.Nombre, s.Categoria, d.Cantidad, d.PrecioUnitario
            FROM DetallePedido d JOIN Servicios s ON s.ServicioId = d.ServicioId
            ORDER BY d.DetalleId", cn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new LineaGuardada(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetInt32(4), r.GetDecimal(5)));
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
            nuevo.Parameters.AddWithValue("@t", telefono ?? "");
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

    public List<ServicioGuardado> ObtenerTodosServicios()
    {
        var lista = new List<ServicioGuardado>();
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(
            "SELECT Codigo, Nombre, Categoria, Precio, Activo FROM Servicios ORDER BY ServicioId", cn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new ServicioGuardado(r.GetString(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), r.GetBoolean(4)));
        return lista;
    }

    public void CrearServicio(string codigo, string nombre, string categoria, decimal precio)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(
            "INSERT INTO Servicios (Codigo, Nombre, Categoria, Precio) VALUES (@c, @n, @cat, @p)", cn);
        cmd.Parameters.AddWithValue("@c", codigo);
        cmd.Parameters.AddWithValue("@n", nombre);
        cmd.Parameters.AddWithValue("@cat", categoria);
        cmd.Parameters.AddWithValue("@p", precio);
        cmd.ExecuteNonQuery();
    }

    public void CambiarPrecio(string codigo, decimal precio)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand("UPDATE Servicios SET Precio = @p WHERE Codigo = @c", cn);
        cmd.Parameters.AddWithValue("@p", precio);
        cmd.Parameters.AddWithValue("@c", codigo);
        cmd.ExecuteNonQuery();
    }

    public void CambiarActivo(string codigo, bool activo)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand("UPDATE Servicios SET Activo = @a WHERE Codigo = @c", cn);
        cmd.Parameters.AddWithValue("@a", activo);
        cmd.Parameters.AddWithValue("@c", codigo);
        cmd.ExecuteNonQuery();
    }

    public List<PagoGuardado> ObtenerPagos()
    {
        var lista = new List<PagoGuardado>();
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand("SELECT PedidoId, Monto FROM Pagos ORDER BY PagoId", cn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new PagoGuardado(r.GetInt32(0), r.GetDecimal(1)));
        return lista;
    }

    public void RegistrarPago(int pedidoId, decimal monto, string metodo)
    {
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(
            "INSERT INTO Pagos (PedidoId, Monto, Metodo) VALUES (@p, @m, @t)", cn);
        cmd.Parameters.AddWithValue("@p", pedidoId);
        cmd.Parameters.AddWithValue("@m", monto);
        cmd.Parameters.AddWithValue("@t", metodo);
        cmd.ExecuteNonQuery();
    }

    // Ventas y cobros agrupados por día o por mes (GROUP BY sobre la vista y la tabla Pagos).
    public List<VentaPeriodo> ObtenerVentas(bool porMes, DateTime desde, DateTime hasta)
    {
        const string sql = @"
            WITH B AS (
                SELECT LEFT(CONVERT(char(10), p.Fecha, 126), @len) AS Periodo, p.PedidoId, d.Subtotal
                FROM Pedidos p
                INNER JOIN vw_DetalleCalculado d ON d.PedidoId = p.PedidoId
                WHERE p.Estado <> 'Cancelado' AND p.Fecha BETWEEN @desde AND @hasta),
            V AS (
                SELECT Periodo, COUNT(DISTINCT PedidoId) AS Pedidos, SUM(Subtotal) AS Vendido
                FROM B GROUP BY Periodo),
            P AS (
                SELECT LEFT(CONVERT(char(10), g.Fecha, 126), @len) AS Periodo, g.Monto
                FROM Pagos g
                WHERE g.Fecha BETWEEN @desde AND @hasta),
            C AS (
                SELECT Periodo, SUM(Monto) AS Cobrado FROM P GROUP BY Periodo)
            SELECT COALESCE(V.Periodo, C.Periodo), ISNULL(V.Pedidos, 0),
                   ISNULL(V.Vendido, 0), ISNULL(C.Cobrado, 0)
            FROM V FULL OUTER JOIN C ON C.Periodo = V.Periodo
            ORDER BY 1 DESC";

        var lista = new List<VentaPeriodo>();
        using var cn = BaseDatos.Abrir();
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddWithValue("@len", porMes ? 7 : 10);
        cmd.Parameters.AddWithValue("@desde", desde.Date);
        cmd.Parameters.AddWithValue("@hasta", hasta.Date);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            lista.Add(new VentaPeriodo(rd.GetString(0), rd.GetInt32(1), rd.GetDecimal(2), rd.GetDecimal(3)));
        return lista;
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