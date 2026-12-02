using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymParcial.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Display(Name = "Inscripción asociada")]
        public int? InscripcionId { get; set; }
        public Inscripcion Inscripcion { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de pago")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required]
        [Range(0, 100000, ErrorMessage = "El monto debe ser mayor o igual a 0")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Método de pago")]
        public string MetodoPago { get; set; } = "Efectivo";

        [StringLength(150)]
        [Display(Name = "Concepto")]
        public string Concepto { get; set; }
    }
}
