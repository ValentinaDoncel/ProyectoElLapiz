using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Permiso
    {
        [Key]
        public int IdPermiso { get; set; }
        public Rol oRol { get; set; }
        public int IdRol { get; set; }
        public string NombreMenu { get; set; }
        public string FechaRegistro { get; set; }
    }
}
