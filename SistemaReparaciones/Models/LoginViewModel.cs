using System.ComponentModel.DataAnnotations;
namespace SistemaReparaciones.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese el usuario")]
        public string Usuario { get; set; }
        [Required(ErrorMessage = "Ingrese la contraseña")]
        [DataType(DataType.Password)]
        public string Clave { get; set; }
    }
}
