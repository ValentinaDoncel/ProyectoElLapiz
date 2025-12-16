using System.ComponentModel.DataAnnotations;

namespace ElLapiz.Models
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }
        public string Documento { get; set; }
        public string NombreCompleto { get; set; }
        public string Email{ get; set; }
        public string Telefono { get; set; }
        public bool Estado { get; set; }
        public string FechaRegistro { get; set; }
    }
}
