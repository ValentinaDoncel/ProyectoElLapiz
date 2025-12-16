using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Negocio
    {
        [Key]
        public int IdNegocio { get; set; }
        public string Nombre { get; set; }
        public string RUC { get; set; }
        public string Direccion { get; set; }
    }
}
