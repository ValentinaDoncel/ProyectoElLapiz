using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Proveedor
    {
        [Key]
        public int IdProveedor { get; set; }
        public string Documento { get; set; }
        public string RazonSocial { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public bool Estado { get; set; }
        public string FechaRegistro { get; set; }

    }
}
