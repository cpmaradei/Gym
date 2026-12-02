using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class EquiposController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        public ActionResult Index()
        {
            return View(db.Equipos.OrderBy(e => e.Categoria).ThenBy(e => e.Nombre).ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var equipo = db.Equipos
                .Include(e => e.Usos).ThenInclude(u => u.Cliente)
                .FirstOrDefault(e => e.Id == id);
            if (equipo == null) return HttpNotFound();
            return View(equipo);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Categoria,Estado,FechaAdquisicion")] Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                db.Equipos.Add(equipo);
                db.SaveChanges();
                TempData["Mensaje"] = "Equipo registrado correctamente.";
                return RedirectToAction("Index");
            }
            return View(equipo);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var equipo = db.Equipos.Find(id);
            if (equipo == null) return HttpNotFound();
            return View(equipo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Categoria,Estado,FechaAdquisicion")] Equipo equipo)
        {
            if (ModelState.IsValid)
            {
                db.Entry(equipo).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Equipo actualizado correctamente.";
                return RedirectToAction("Index");
            }
            return View(equipo);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var equipo = db.Equipos.FirstOrDefault(e => e.Id == id);
            if (equipo == null) return HttpNotFound();
            return View(equipo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var equipo = db.Equipos.Find(id);
            if (equipo != null)
            {
                db.Equipos.Remove(equipo);
                db.SaveChanges();
                TempData["Mensaje"] = "Equipo eliminado correctamente.";
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
