using System;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class ClienteRutina
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        [Display(Name = "Rutina")]
        public int RutinaId { get; set; }
        public Rutina Rutina { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de asignación")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Today;
    }
}
