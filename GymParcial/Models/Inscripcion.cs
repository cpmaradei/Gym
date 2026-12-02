using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymParcial.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        [Display(Name = "Membresía")]
        public int MembresiaId { get; set; }
        public Membresia Membresia { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de inicio")]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de vencimiento")]
        public DateTime FechaFin { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Precio pagado")]
        public decimal Precio { get; set; }

        [Display(Name = "Es renovación")]
        public bool EsRenovacion { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Today;

        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();

        [NotMapped]
        public bool EstaActiva => FechaFin.Date >= DateTime.Today;
    }
}
