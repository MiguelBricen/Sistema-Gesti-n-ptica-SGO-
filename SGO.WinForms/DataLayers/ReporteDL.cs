using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SGO.WinForms.DataLayers
{
    public class ReporteDL : DatabaseConnection
    {
        public DataTable GetVentasPorPeriodo(DateTime inicio, DateTime fin)
        {
            var dt = new DataTable();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT CAST(Fecha AS DATE) as FechaVenta, SUM(Total) as Ingresos, COUNT(ID) as CantidadVentas 
                                     FROM Ventas 
                                     WHERE Fecha >= @inicio AND Fecha <= @fin 
                                     GROUP BY CAST(Fecha AS DATE) 
                                     ORDER BY FechaVenta DESC";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@inicio", inicio.Date);
                        cmd.Parameters.AddWithValue("@fin", fin.Date.AddDays(1).AddTicks(-1));
                        using (var da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error en reporte de ventas: " + ex.Message); }
            return dt;
        }

        public DataTable GetProductosMasVendidos(int top = 5)
        {
            var dt = new DataTable();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = $@"SELECT TOP {top} p.Nombre, p.Categoria, SUM(d.Cantidad) as UnidadesVendidas
                                     FROM DetalleVentas d
                                     INNER JOIN Productos p ON d.ProductoID = p.ID
                                     GROUP BY p.Nombre, p.Categoria
                                     ORDER BY SUM(d.Cantidad) DESC";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        using (var da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error en reporte de productos: " + ex.Message); }
            return dt;
        }

        public DataTable GetClientesMasFrecuentes(int top = 5)
        {
            var dt = new DataTable();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = $@"SELECT TOP {top} Nombre, Telefono, Frecuencia as Visitas 
                                     FROM Clientes 
                                     WHERE Frecuencia > 0 
                                     ORDER BY Frecuencia DESC";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        using (var da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error en reporte de clientes: " + ex.Message); }
            return dt;
        }

        public decimal GetTotalIngresosHistorial()
        {
            decimal total = 0;
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "SELECT ISNULL(SUM(Total), 0) FROM Ventas";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        total = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch { /* Ignore or Log */ }
            return total;
        }
    }
}
