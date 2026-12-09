using System.ComponentModel.DataAnnotations;
namespace SistemaReparaciones.Models
{
    public class Tecnico
    {
        public int TecnicoID { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }
        public string Especialidad { get; set; }
    }
}
