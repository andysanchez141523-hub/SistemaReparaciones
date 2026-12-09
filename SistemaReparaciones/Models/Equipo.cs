using System.ComponentModel.DataAnnotations;
namespace SistemaReparaciones.Models
{
    public class Equipo
    {
        public int EquipoID { get; set; }
        [Required(ErrorMessage = "El tipo es obligatorio")]
        [Display(Name = "Tipo de equipo")]
        public string TipoEquipo { get; set; }
        [Required(ErrorMessage = "El modelo es obligatorio")]
        public string Modelo { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un usuario")]
        [Display(Name = "Usuario")]
        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; }
    }
}
