using System;

namespace GymParcial.Models.Reportes
{
    public class MiembroActivoVm
    {
        public int ClienteId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Membresia { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int DiasRestantes { get; set; }
    }

    public class MiembroVencidoVm
    {
        public int ClienteId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Membresia { get; set; } = string.Empty;
        public DateTime FechaFin { get; set; }
        public int DiasVencido { get; set; }
    }

    public class MembresiaVendidaVm
    {
        public string Membresia { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }

    public class IngresoMensualVm
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string MesNombre { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class RutinaAsignadaVm
    {
        public string Cliente { get; set; } = string.Empty;
        public string Rutina { get; set; } = string.Empty;
        public string Entrenador { get; set; } = string.Empty;
        public DateTime FechaAsignacion { get; set; }
    }

    public class EntrenadorSolicitadoVm
    {
        public string Entrenador { get; set; } = string.Empty;
        public string Especialidad { get; set; }
        public int CantidadAsignaciones { get; set; }
    }

    public class AsistenciaPorDiaVm
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
    }

    public class ClienteFrecuenteVm
    {
        public string Cliente { get; set; } = string.Empty;
        public int CantidadVisitas { get; set; }
        public DateTime? UltimaVisita { get; set; }
    }

    public class PagoHistorialVm
    {
        public string Cliente { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string Concepto { get; set; }
    }

    public class PermanenciaClienteVm
    {
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int DiasComoMiembro { get; set; }
    }

    public class MembresiaPorTipoVm
    {
        public string Membresia { get; set; } = string.Empty;
        public int CantidadActivas { get; set; }
        public double Porcentaje { get; set; }
    }

    public class RenovacionVm
    {
        public string Cliente { get; set; } = string.Empty;
        public string Membresia { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
    }

    public class NuevoAfiliadoVm
    {
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }

    public class HorarioConcurridoVm
    {
        public string RangoHora { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class UtilizacionEquipoVm
    {
        public string Equipo { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int CantidadUsos { get; set; }
        public int MinutosTotales { get; set; }
    }
}
