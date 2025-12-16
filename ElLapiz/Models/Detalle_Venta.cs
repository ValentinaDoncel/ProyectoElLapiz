using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Detalle_Venta
    {
        [Key]
        public int IdDetalle_Venta { get; set; }
        public Venta oVenta { get; set; }
        public Producto oProducto { get; set; }
        public int IdProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
        public string FechaRegistro { get; set; }
    }
}
