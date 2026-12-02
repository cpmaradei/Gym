using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class Entrenador
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(80)]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(80)]
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [EmailAddress]
        [StringLength(120)]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        public ICollection<Rutina> Rutinas { get; set; } = new List<Rutina>();

        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
