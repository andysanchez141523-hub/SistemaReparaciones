using System.ComponentModel.DataAnnotations;
namespace SistemaReparaciones.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo inválido")]
        [Display(Name = "Correo electrónico")]
        public string CorreoElectronico { get; set; }
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }
    }
}
