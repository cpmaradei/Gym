using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class RutinasController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        // GET: Rutinas
        public ActionResult Index()
        {
            var rutinas = db.Rutinas.Include(r => r.Entrenador).OrderBy(r => r.Nombre).ToList();
            return View(rutinas);
        }

        // GET: Rutinas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var rutina = db.Rutinas
                .Include(r => r.Entrenador)
                .Include(r => r.ClienteRutinas).ThenInclude(cr => cr.Cliente)
                .FirstOrDefault(r => r.Id == id);

            if (rutina == null) return HttpNotFound();

            return View(rutina);
        }

        // GET: Rutinas/Create
        public ActionResult Create()
        {
            CargarEntrenadores();
            return View();
        }

        // POST: Rutinas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Descripcion,NivelDificultad,EntrenadorId")] Rutina rutina)
        {
            if (ModelState.IsValid)
            {
                db.Rutinas.Add(rutina);
                db.SaveChanges();
                TempData["Mensaje"] = "Rutina creada correctamente.";
                return RedirectToAction("Index");
            }
            CargarEntrenadores(rutina.EntrenadorId);
            return View(rutina);
        }

        // GET: Rutinas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var rutina = db.Rutinas.Find(id);
            if (rutina == null) return HttpNotFound();

            CargarEntrenadores(rutina.EntrenadorId);
            return View(rutina);
        }

        // POST: Rutinas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Descripcion,NivelDificultad,EntrenadorId")] Rutina rutina)
        {
            if (ModelState.IsValid)
            {
                db.Entry(rutina).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Rutina actualizada correctamente.";
                return RedirectToAction("Index");
            }
            CargarEntrenadores(rutina.EntrenadorId);
            return View(rutina);
        }

        // GET: Rutinas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var rutina = db.Rutinas.Include(r => r.Entrenador).FirstOrDefault(r => r.Id == id);
            if (rutina == null) return HttpNotFound();

            return View(rutina);
        }

        // POST: Rutinas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var rutina = db.Rutinas.Find(id);
            if (rutina != null)
            {
                db.Rutinas.Remove(rutina);
                db.SaveChanges();
                TempData["Mensaje"] = "Rutina eliminada correctamente.";
            }
            return RedirectToAction("Index");
        }

        private void CargarEntrenadores(object seleccionado = null)
        {
            ViewBag.EntrenadorId = new SelectList(
                db.Entrenadores.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "NombreCompleto", seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
