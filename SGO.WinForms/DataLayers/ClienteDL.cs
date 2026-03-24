using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SGO.WinForms.Models;

namespace SGO.WinForms.DataLayers
{
    public class ClienteDL : DatabaseConnection
    {
        public List<Cliente> GetAll()
        {
            var list = new List<Cliente>();
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "SELECT ID, Nombre, Telefono, Direccion, DNI, Frecuencia, FechaRegistro FROM Clientes";
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Cliente
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Telefono = reader["Telefono"].ToString(),
                                    Direccion = reader["Direccion"].ToString(),
                                    Cedula = reader["DNI"].ToString(),
                                    Frecuencia = Convert.ToInt32(reader["Frecuencia"]),
                                    FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener clientes: " + ex.Message); }
            return list;
        }

        public void Insert(Cliente cliente)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Clientes (Nombre, Telefono, Direccion, DNI) VALUES (@nom, @tel, @dir, @dni)";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nom", cliente.Nombre);
                        command.Parameters.AddWithValue("@tel", cliente.Telefono ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@dir", cliente.Direccion ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@dni", cliente.Cedula ?? (object)DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al insertar cliente: " + ex.Message); }
        }

        public void Update(Cliente cliente)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Clientes SET Nombre = @nom, Telefono = @tel, Direccion = @dir, DNI = @dni WHERE ID = @id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", cliente.ID);
                        command.Parameters.AddWithValue("@nom", cliente.Nombre);
                        command.Parameters.AddWithValue("@tel", cliente.Telefono ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@dir", cliente.Direccion ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@dni", cliente.Cedula ?? (object)DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al actualizar cliente: " + ex.Message); }
        }

        public void Delete(int id)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Clientes WHERE ID = @id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al eliminar cliente: " + ex.Message); }
        }
    }
}
