using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymParcial.Models
{
    public class Cliente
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

        [Required(ErrorMessage = "El documento es obligatorio")]
        [StringLength(20)]
        [Display(Name = "Documento de identidad")]
        public string Documento { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [StringLength(120)]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [StringLength(150)]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Today;

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
        public ICollection<ClienteRutina> ClienteRutinas { get; set; } = new List<ClienteRutina>();
        public ICollection<UsoEquipo> UsosEquipo { get; set; } = new List<UsoEquipo>();

        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
