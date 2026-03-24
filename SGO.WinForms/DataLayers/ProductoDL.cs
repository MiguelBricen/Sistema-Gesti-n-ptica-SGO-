using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SGO.WinForms.Models;

namespace SGO.WinForms.DataLayers
{
    public class ProductoDL : DatabaseConnection
    {
        public List<Producto> GetAll()
        {
            var list = new List<Producto>();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "SELECT ID, Codigo, Nombre, Descripcion, Precio, Stock, Categoria FROM Productos";
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Producto
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    Codigo = reader["Codigo"].ToString(),
                                    Nombre = reader["Nombre"].ToString(),
                                    Descripcion = reader["Descripcion"].ToString(),
                                    Precio = Convert.ToDecimal(reader["Precio"]),
                                    Stock = Convert.ToInt32(reader["Stock"]),
                                    Categoria = reader["Categoria"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener productos: " + ex.Message); }
            return list;
        }

        public void Insert(Producto p)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Productos (Codigo, Nombre, Descripcion, Precio, Stock, Categoria) VALUES (@cod, @nom, @desc, @pre, @stock, @cat)";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@cod", p.Codigo);
                        command.Parameters.AddWithValue("@nom", p.Nombre);
                        command.Parameters.AddWithValue("@desc", p.Descripcion ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@pre", p.Precio);
                        command.Parameters.AddWithValue("@stock", p.Stock);
                        command.Parameters.AddWithValue("@cat", p.Categoria ?? (object)DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al insertar producto: " + ex.Message); }
        }

        public void Update(Producto p)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Productos SET Codigo = @cod, Nombre = @nom, Descripcion = @desc, Precio = @pre, Stock = @stock, Categoria = @cat WHERE ID = @id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", p.ID);
                        command.Parameters.AddWithValue("@cod", p.Codigo);
                        command.Parameters.AddWithValue("@nom", p.Nombre);
                        command.Parameters.AddWithValue("@desc", p.Descripcion ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@pre", p.Precio);
                        command.Parameters.AddWithValue("@stock", p.Stock);
                        command.Parameters.AddWithValue("@cat", p.Categoria ?? (object)DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al actualizar producto: " + ex.Message); }
        }

        public void Delete(int id)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Productos WHERE ID = @id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al eliminar producto: " + ex.Message); }
        }
    }
}
