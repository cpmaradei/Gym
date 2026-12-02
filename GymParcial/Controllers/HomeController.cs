using System;
using System.Linq;
using System.Web.Mvc;
using GymParcial.Data;

namespace GymParcial.Controllers
{
    public class HomeController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        public ActionResult Index()
        {
            var hoy = DateTime.Today;
            var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

            ViewBag.TotalClientes = db.Clientes.Count();
            ViewBag.MiembrosActivos = db.Inscripciones.Count(i => i.FechaFin >= hoy);
            ViewBag.MembresiasActivas = db.Membresias.Count(m => m.Activa);
            ViewBag.IngresosMes = db.Pagos.Where(p => p.Fecha >= inicioMes).Sum(p => (decimal?)p.Monto) ?? 0m;

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
