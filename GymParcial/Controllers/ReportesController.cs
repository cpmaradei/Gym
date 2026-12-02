using System;
using System.Linq;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models.Reportes;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class ReportesController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        private static readonly string[] MesesEs =
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        };

        public ActionResult Index()
        {
            return View();
        }

        // 1. Miembros activos
        public ActionResult MiembrosActivos()
        {
            var hoy = DateTime.Today;
            var inscripciones = db.Inscripciones
                .Include(i => i.Cliente).Include(i => i.Membresia)
                .Where(i => i.FechaFin >= hoy)
                .ToList();

            var modelo = inscripciones
                .GroupBy(i => i.ClienteId)
                .Select(g => g.OrderByDescending(i => i.FechaFin).First())
                .Select(i => new MiembroActivoVm
                {
                    ClienteId = i.ClienteId,
                    Cliente = i.Cliente.NombreCompleto,
                    Membresia = i.Membresia.Nombre,
                    FechaInicio = i.FechaInicio,
                    FechaFin = i.FechaFin,
                    DiasRestantes = (i.FechaFin.Date - hoy).Days,
                })
                .OrderBy(v => v.DiasRestantes)
                .ToList();

            ViewBag.Total = modelo.Count;
            return View(modelo);
        }

        // 2. Miembros vencidos
        public ActionResult MiembrosVencidos()
        {
            var hoy = DateTime.Today;
            var inscripciones = db.Inscripciones
                .Include(i => i.Cliente).Include(i => i.Membresia)
                .ToList();

            var modelo = inscripciones
                .GroupBy(i => i.ClienteId)
                .Select(g => g.OrderByDescending(i => i.FechaFin).First())
                .Where(i => i.FechaFin < hoy)
                .Select(i => new MiembroVencidoVm
                {
                    ClienteId = i.ClienteId,
                    Cliente = i.Cliente.NombreCompleto,
                    Membresia = i.Membresia.Nombre,
                    FechaFin = i.FechaFin,
                    DiasVencido = (hoy - i.FechaFin.Date).Days,
                })
                .OrderByDescending(v => v.DiasVencido)
                .ToList();

            ViewBag.Total = modelo.Count;
            return View(modelo);
        }

        // 3. Membresías vendidas
        public ActionResult MembresiasVendidas()
        {
            var inscripciones = db.Inscripciones.Include(i => i.Membresia).ToList();

            var modelo = inscripciones
                .GroupBy(i => i.Membresia.Nombre)
                .Select(g => new MembresiaVendidaVm
                {
                    Membresia = g.Key,
                    Cantidad = g.Count(),
                    Total = g.Sum(i => i.Precio),
                })
                .OrderByDescending(v => v.Cantidad)
                .ToList();

            ViewBag.TotalVendidas = modelo.Sum(v => v.Cantidad);
            ViewBag.TotalIngresos = modelo.Sum(v => v.Total);
            return View(modelo);
        }

        // 4. Ingresos mensuales
        public ActionResult IngresosMensuales()
        {
            var pagos = db.Pagos.ToList();

            var modelo = pagos
                .GroupBy(p => new { p.Fecha.Year, p.Fecha.Month })
                .Select(g => new IngresoMensualVm
                {
                    Anio = g.Key.Year,
                    Mes = g.Key.Month,
                    MesNombre = $"{MesesEs[g.Key.Month - 1]} {g.Key.Year}",
                    Total = g.Sum(p => p.Monto),
                })
                .OrderByDescending(v => v.Anio).ThenByDescending(v => v.Mes)
                .ToList();

            ViewBag.TotalGeneral = modelo.Sum(v => v.Total);
            return View(modelo);
        }

        // 5. Rutinas asignadas
        public ActionResult RutinasAsignadas()
        {
            var asignaciones = db.ClienteRutinas
                .Include(cr => cr.Cliente)
                .Include(cr => cr.Rutina).ThenInclude(r => r.Entrenador)
                .OrderByDescending(cr => cr.FechaAsignacion)
                .ToList()
                .Select(cr => new RutinaAsignadaVm
                {
                    Cliente = cr.Cliente.NombreCompleto,
                    Rutina = cr.Rutina.Nombre,
                    Entrenador = cr.Rutina.Entrenador != null ? cr.Rutina.Entrenador.NombreCompleto : "Sin asignar",
                    FechaAsignacion = cr.FechaAsignacion,
                })
                .ToList();

            ViewBag.Total = asignaciones.Count;
            return View(asignaciones);
        }

        // 6. Entrenadores más solicitados
        public ActionResult EntrenadoresMasSolicitados()
        {
            var asignaciones = db.ClienteRutinas
                .Include(cr => cr.Rutina).ThenInclude(r => r.Entrenador)
                .ToList();

            var modelo = asignaciones
                .Where(cr => cr.Rutina.Entrenador != null)
                .GroupBy(cr => cr.Rutina.Entrenador)
                .Select(g => new EntrenadorSolicitadoVm
                {
                    Entrenador = g.Key.NombreCompleto,
                    Especialidad = g.Key.Especialidad,
                    CantidadAsignaciones = g.Count(),
                })
                .OrderByDescending(v => v.CantidadAsignaciones)
                .ToList();

            return View(modelo);
        }

        // 7. Asistencias por día
        public ActionResult AsistenciasPorDia()
        {
            var desde = DateTime.Today.AddDays(-30);
            var asistencias = db.Asistencias
                .Where(a => a.Fecha >= desde)
                .ToList();

            var modelo = asistencias
                .GroupBy(a => a.Fecha.Date)
                .Select(g => new AsistenciaPorDiaVm { Fecha = g.Key, Cantidad = g.Count() })
                .OrderByDescending(v => v.Fecha)
                .ToList();

            ViewBag.PromedioDiario = modelo.Count > 0 ? modelo.Average(v => v.Cantidad) : 0;
            return View(modelo);
        }

        // 8. Clientes frecuentes
        public ActionResult ClientesFrecuentes()
        {
            var asistencias = db.Asistencias.Include(a => a.Cliente).ToList();

            var modelo = asistencias
                .GroupBy(a => a.Cliente)
                .Select(g => new ClienteFrecuenteVm
                {
                    Cliente = g.Key.NombreCompleto,
                    CantidadVisitas = g.Count(),
                    UltimaVisita = g.Max(a => a.Fecha),
                })
                .OrderByDescending(v => v.CantidadVisitas)
                .Take(20)
                .ToList();

            return View(modelo);
        }

        // 9. Historial de pagos
        public ActionResult HistorialPagos()
        {
            var modelo = db.Pagos
                .Include(p => p.Cliente)
                .OrderByDescending(p => p.Fecha)
                .ToList()
                .Select(p => new PagoHistorialVm
                {
                    Cliente = p.Cliente.NombreCompleto,
                    Fecha = p.Fecha,
                    Monto = p.Monto,
                    MetodoPago = p.MetodoPago,
                    Concepto = p.Concepto,
                })
                .ToList();

            ViewBag.TotalRecaudado = modelo.Sum(v => v.Monto);
            return View(modelo);
        }

        // 10. Indicador de permanencia
        public ActionResult IndicadorPermanencia()
        {
            var hoy = DateTime.Today;
            var clientes = db.Clientes.Where(c => c.Activo).ToList();

            var modelo = clientes
                .Select(c => new PermanenciaClienteVm
                {
                    Cliente = c.NombreCompleto,
                    FechaRegistro = c.FechaRegistro,
                    DiasComoMiembro = (hoy - c.FechaRegistro.Date).Days,
                })
                .OrderByDescending(v => v.DiasComoMiembro)
                .ToList();

            ViewBag.PromedioDias = modelo.Count > 0 ? modelo.Average(v => v.DiasComoMiembro) : 0;
            return View(modelo);
        }

        // 11. Membresías por tipo
        public ActionResult MembresiasPorTipo()
        {
            var hoy = DateTime.Today;
            var inscripciones = db.Inscripciones
                .Include(i => i.Membresia)
                .Where(i => i.FechaFin >= hoy)
                .ToList();

            var activasPorCliente = inscripciones
                .GroupBy(i => i.ClienteId)
                .Select(g => g.OrderByDescending(i => i.FechaFin).First())
                .ToList();

            int total = activasPorCliente.Count;

            var modelo = activasPorCliente
                .GroupBy(i => i.Membresia.Nombre)
                .Select(g => new MembresiaPorTipoVm
                {
                    Membresia = g.Key,
                    CantidadActivas = g.Count(),
                    Porcentaje = total > 0 ? Math.Round(g.Count() * 100.0 / total, 1) : 0,
                })
                .OrderByDescending(v => v.CantidadActivas)
                .ToList();

            ViewBag.Total = total;
            return View(modelo);
        }

        // 12. Renovaciones realizadas
        public ActionResult RenovacionesRealizadas()
        {
            var modelo = db.Inscripciones
                .Include(i => i.Cliente).Include(i => i.Membresia)
                .Where(i => i.EsRenovacion)
                .OrderByDescending(i => i.FechaInicio)
                .ToList()
                .Select(i => new RenovacionVm
                {
                    Cliente = i.Cliente.NombreCompleto,
                    Membresia = i.Membresia.Nombre,
                    FechaInicio = i.FechaInicio,
                    FechaFin = i.FechaFin,
                    Precio = i.Precio,
                })
                .ToList();

            ViewBag.Total = modelo.Count;
            return View(modelo);
        }

        // 13. Nuevos afiliados
        public ActionResult NuevosAfiliados()
        {
            var desde = DateTime.Today.AddDays(-90);
            var modelo = db.Clientes
                .Where(c => c.FechaRegistro >= desde)
                .OrderByDescending(c => c.FechaRegistro)
                .ToList()
                .Select(c => new NuevoAfiliadoVm { Cliente = c.NombreCompleto, FechaRegistro = c.FechaRegistro })
                .ToList();

            ViewBag.Total = modelo.Count;
            return View(modelo);
        }

        // 14. Horarios más concurridos
        public ActionResult HorariosConcurridos()
        {
            var asistencias = db.Asistencias.ToList();

            var modelo = asistencias
                .GroupBy(a => a.HoraEntrada.Hours)
                .Select(g => new HorarioConcurridoVm
                {
                    RangoHora = $"{g.Key:D2}:00 - {(g.Key + 1):D2}:00",
                    Cantidad = g.Count(),
                })
                .OrderBy(v => v.RangoHora)
                .ToList();

            return View(modelo);
        }

        // 15. Utilización de equipos
        public ActionResult UtilizacionEquipos()
        {
            var usos = db.UsosEquipo.Include(u => u.Equipo).ToList();

            var modelo = usos
                .GroupBy(u => u.Equipo)
                .Select(g => new UtilizacionEquipoVm
                {
                    Equipo = g.Key.Nombre,
                    Categoria = g.Key.Categoria,
                    CantidadUsos = g.Count(),
                    MinutosTotales = g.Sum(u => u.DuracionMinutos),
                })
                .OrderByDescending(v => v.CantidadUsos)
                .ToList();

            return View(modelo);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
