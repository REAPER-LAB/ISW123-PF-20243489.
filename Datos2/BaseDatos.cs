using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;

namespace ISW123_PF_20243489.Datos;

public static class BaseDatos
{
    // Autenticación de Windows: no hay usuario ni contraseña de SQL escritos en el código.
    private const string Cadena =
        "Server=localhost;Database=ImprentaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection Abrir()
    {
        var conexion = new SqlConnection(Cadena);
        conexion.Open();
        return conexion;
    }
}
