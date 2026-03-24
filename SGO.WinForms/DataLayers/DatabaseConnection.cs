using System;
using Microsoft.Data.SqlClient;

namespace SGO.WinForms.DataLayers
{
    public class DatabaseConnection
    {
        // Usa tu cadena de conexion local (MSI con Autenticación de Windows)
        private readonly string connectionString = "Server=MSI;Database=SGO_DB;Integrated Security=True;TrustServerCertificate=True;";

        public DatabaseConnection()
        {
        }

        protected SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
