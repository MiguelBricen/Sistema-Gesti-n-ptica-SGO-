using System;
using System.Collections.Generic;

namespace SGO.WinForms.Models
{
    public class DetalleVenta
    {
        public int ID { get; set; }
        public int VentaID { get; set; }
        public int ProductoID { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }

        // Extra info for display
        public string ProductoNombre { get; set; }
    }

    public class Venta
    {
        public int ID { get; set; }
        public int? ClienteID { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
        
        // Extra info
        public string ClienteNombre { get; set; }
    }
}
