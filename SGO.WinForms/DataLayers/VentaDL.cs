using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SGO.WinForms.Models;

namespace SGO.WinForms.DataLayers
{
    public class VentaDL : DatabaseConnection
    {
        public int GenerarVenta(Venta venta)
        {
            int ventaId = 0;
            // Usaremos Transaction para asegurar consistencia
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction trans = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insertar Venta
                            string queryVenta = "INSERT INTO Ventas (ClienteID, Total) OUTPUT INSERTED.ID VALUES (@cli, @tot)";
                            using (var cmdVenta = new SqlCommand(queryVenta, connection, trans))
                            {
                                cmdVenta.Parameters.AddWithValue("@cli", venta.ClienteID.HasValue ? venta.ClienteID.Value : (object)DBNull.Value);
                                cmdVenta.Parameters.AddWithValue("@tot", venta.Total);
                                ventaId = Convert.ToInt32(cmdVenta.ExecuteScalar());
                            }

                            // 2. Insertar Detalles y Actualizar Stock
                            foreach (var det in venta.Detalles)
                            {
                                string queryDet = "INSERT INTO DetalleVentas (VentaID, ProductoID, Cantidad, PrecioUnitario, SubTotal) VALUES (@vid, @pid, @cant, @pu, @sub)";
                                using (var cmdDet = new SqlCommand(queryDet, connection, trans))
                                {
                                    cmdDet.Parameters.AddWithValue("@vid", ventaId);
                                    cmdDet.Parameters.AddWithValue("@pid", det.ProductoID);
                                    cmdDet.Parameters.AddWithValue("@cant", det.Cantidad);
                                    cmdDet.Parameters.AddWithValue("@pu", det.PrecioUnitario);
                                    cmdDet.Parameters.AddWithValue("@sub", det.SubTotal);
                                    cmdDet.ExecuteNonQuery();
                                }

                                string queryStock = "UPDATE Productos SET Stock = Stock - @cant WHERE ID = @pid";
                                using (var cmdStock = new SqlCommand(queryStock, connection, trans))
                                {
                                    cmdStock.Parameters.AddWithValue("@cant", det.Cantidad);
                                    cmdStock.Parameters.AddWithValue("@pid", det.ProductoID);
                                    cmdStock.ExecuteNonQuery();
                                }
                            }

                            // 3. Actualizar frecuencia del cliente si aplica
                            if (venta.ClienteID.HasValue)
                            {
                                string queryFreq = "UPDATE Clientes SET Frecuencia = Frecuencia + 1 WHERE ID = @cli";
                                using (var cmdFreq = new SqlCommand(queryFreq, connection, trans))
                                {
                                    cmdFreq.Parameters.AddWithValue("@cli", venta.ClienteID.Value);
                                    cmdFreq.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                        }
                        catch (Exception innerEx)
                        {
                            trans.Rollback();
                            throw new Exception("Error en la transacción: " + innerEx.Message);
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al generar venta: " + ex.Message); }
            
            return ventaId;
        }

        public List<Venta> GetHistorial()
        {
            var list = new List<Venta>();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT v.ID, v.ClienteID, v.Fecha, v.Total, ISNULL(c.Nombre, 'Consumidor Final') as Cliente 
                                     FROM Ventas v 
                                     LEFT JOIN Clientes c ON v.ClienteID = c.ID 
                                     ORDER BY v.Fecha DESC";
                    using (var cmd = new SqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Venta
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                ClienteID = reader["ClienteID"] != DBNull.Value ? Convert.ToInt32(reader["ClienteID"]) : (int?)null,
                                Fecha = Convert.ToDateTime(reader["Fecha"]),
                                Total = Convert.ToDecimal(reader["Total"]),
                                ClienteNombre = reader["Cliente"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener historial: " + ex.Message); }
            return list;
        }
    }
}
