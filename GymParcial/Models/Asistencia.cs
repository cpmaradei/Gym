using System;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class Asistencia
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Hora de entrada")]
        public TimeSpan HoraEntrada { get; set; }

        [Display(Name = "Hora de salida")]
        public TimeSpan? HoraSalida { get; set; }
    }
}
