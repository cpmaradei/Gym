using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class Equipo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del equipo es obligatorio")]
        [StringLength(80)]
        [Display(Name = "Nombre del equipo")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; } = "Cardio";

        [Required]
        [StringLength(30)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Disponible";

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de adquisición")]
        public DateTime? FechaAdquisicion { get; set; }

        public ICollection<UsoEquipo> Usos { get; set; } = new List<UsoEquipo>();
    }
}
