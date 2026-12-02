using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymParcial.Models
{
    public class Membresia
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del plan es obligatorio")]
        [StringLength(60)]
        [Display(Name = "Nombre del plan")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Range(1, 3650, ErrorMessage = "La duración debe estar entre 1 y 3650 días")]
        [Display(Name = "Duración (días)")]
        public int DuracionDias { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "El precio debe ser mayor o igual a 0")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Display(Name = "Activa")]
        public bool Activa { get; set; } = true;

        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }
}
