using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Compra
    {
        [Key]
        public int IdCompra { get; set; }
        public Usuario oUsuario { get; set; }
        public int IdUsuario { get; set; }
        public Proveedor oProveedor { get; set; }
        public int IdProveedor { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public decimal MontoTotal { get; set; }
        public List<Detalle_Compra> oDetalleCompra { get; set; }
        public string FechaRegistro { get; set; }
    }
}
