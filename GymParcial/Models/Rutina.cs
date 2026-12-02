using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class Rutina
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la rutina es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre de la rutina")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Nivel de dificultad")]
        public string NivelDificultad { get; set; } = "Principiante";

        [Display(Name = "Entrenador")]
        public int? EntrenadorId { get; set; }
        public Entrenador Entrenador { get; set; }

        public ICollection<ClienteRutina> ClienteRutinas { get; set; } = new List<ClienteRutina>();
    }
}
