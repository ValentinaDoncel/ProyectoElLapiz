using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public int IdRol { get; set; }
        public string Contraseña { get; set; }

    }

    public class UsuarioDto
    {
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public int IdRol { get; set; }
        public string Contraseña { get; set; }
    }
}
