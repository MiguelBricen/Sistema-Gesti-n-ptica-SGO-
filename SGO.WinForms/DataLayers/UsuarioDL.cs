using System;
using Microsoft.Data.SqlClient;
using SGO.WinForms.Models;

namespace SGO.WinForms.DataLayers
{
    public class UsuarioDL : DatabaseConnection
    {
        public Usuario Login(string username, string password)
        {
            Usuario usuario = null;
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = "SELECT ID, Usuario, Contrasena, Rol, FechaCreacion FROM Usuarios WHERE Usuario = @user AND Contrasena = @pass";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@user", username);
                        command.Parameters.AddWithValue("@pass", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                usuario = new Usuario
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    Username = reader["Usuario"].ToString(),
                                    Password = reader["Contrasena"].ToString(),
                                    Rol = reader["Rol"].ToString(),
                                    FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
                                };
                            }
                        }
                    }
                }
            }
            // Podríamos capturar SqlException aquí y manejar log, pero por simplicidad retornamos el error o null.
            catch (Exception ex)
            {
                throw new Exception("Error al intentar iniciar sesión: " + ex.Message);
            }
            return usuario;
        }
    }
}
