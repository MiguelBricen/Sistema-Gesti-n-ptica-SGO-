using System;

namespace SGO.WinForms.Models
{
    public class Cliente
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Cedula { get; set; } // Representa al DNI en DB
        public int Frecuencia { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
