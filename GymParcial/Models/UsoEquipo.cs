using System;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class UsoEquipo
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Equipo")]
        public int EquipoId { get; set; }
        public Equipo Equipo { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required]
        [Range(1, 600, ErrorMessage = "La duración debe estar entre 1 y 600 minutos")]
        [Display(Name = "Duración (minutos)")]
        public int DuracionMinutos { get; set; }
    }
}
