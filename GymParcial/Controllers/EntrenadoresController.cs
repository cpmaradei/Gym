using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class EntrenadoresController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        public ActionResult Index()
        {
            return View(db.Entrenadores.OrderBy(e => e.Nombre).ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var entrenador = db.Entrenadores.Include(e => e.Rutinas).FirstOrDefault(e => e.Id == id);
            if (entrenador == null) return HttpNotFound();
            return View(entrenador);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Apellido,Especialidad,Telefono,Email,Activo")] Entrenador entrenador)
        {
            if (ModelState.IsValid)
            {
                db.Entrenadores.Add(entrenador);
                db.SaveChanges();
                TempData["Mensaje"] = "Entrenador registrado correctamente.";
                return RedirectToAction("Index");
            }
            return View(entrenador);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var entrenador = db.Entrenadores.Find(id);
            if (entrenador == null) return HttpNotFound();
            return View(entrenador);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Apellido,Especialidad,Telefono,Email,Activo")] Entrenador entrenador)
        {
            if (ModelState.IsValid)
            {
                db.Entry(entrenador).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Entrenador actualizado correctamente.";
                return RedirectToAction("Index");
            }
            return View(entrenador);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var entrenador = db.Entrenadores.FirstOrDefault(e => e.Id == id);
            if (entrenador == null) return HttpNotFound();
            return View(entrenador);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var entrenador = db.Entrenadores.Find(id);
            if (entrenador != null)
            {
                db.Entrenadores.Remove(entrenador);
                db.SaveChanges();
                TempData["Mensaje"] = "Entrenador eliminado correctamente.";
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
