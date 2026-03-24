using System;

namespace SGO.WinForms.Models
{
    public class Usuario
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Rol { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
