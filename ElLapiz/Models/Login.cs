using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Login
    {
        [Key]
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Contraseña { get; set; }
    }
    public class LoginDto
    {
        public string Email { get; set; }
        public string Contraseña { get; set; }
    }
}
