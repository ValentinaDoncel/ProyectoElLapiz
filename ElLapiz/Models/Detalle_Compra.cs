using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Detalle_Compra
    {
        [Key]
        public int IdDetalle_Compra { get; set; }
        public Producto oProducto { get; set; }
        public int IdProducto { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Cantidad { get; set; }
        public decimal MontoTotal { get; set; }
        public string FechaRegistro { get; set; }
    }
}
