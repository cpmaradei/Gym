using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class MembresiasController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        // GET: Membresias
        public ActionResult Index()
        {
            var membresias = db.Membresias.OrderBy(m => m.DuracionDias).ToList();
            return View(membresias);
        }

        // GET: Membresias/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var membresia = db.Membresias
                .Include(m => m.Inscripciones).ThenInclude(i => i.Cliente)
                .FirstOrDefault(m => m.Id == id);

            if (membresia == null) return HttpNotFound();

            return View(membresia);
        }

        // GET: Membresias/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Membresias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Descripcion,DuracionDias,Precio,Activa")] Membresia membresia)
        {
            if (ModelState.IsValid)
            {
                db.Membresias.Add(membresia);
                db.SaveChanges();
                TempData["Mensaje"] = "Plan de membresía creado correctamente.";
                return RedirectToAction("Index");
            }
            return View(membresia);
        }

        // GET: Membresias/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var membresia = db.Membresias.Find(id);
            if (membresia == null) return HttpNotFound();

            return View(membresia);
        }

        // POST: Membresias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Descripcion,DuracionDias,Precio,Activa")] Membresia membresia)
        {
            if (ModelState.IsValid)
            {
                db.Entry(membresia).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Plan de membresía actualizado correctamente.";
                return RedirectToAction("Index");
            }
            return View(membresia);
        }

        // GET: Membresias/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var membresia = db.Membresias.FirstOrDefault(m => m.Id == id);
            if (membresia == null) return HttpNotFound();

            return View(membresia);
        }

        // POST: Membresias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var membresia = db.Membresias.Find(id);
            if (membresia != null)
            {
                bool enUso = db.Inscripciones.Any(i => i.MembresiaId == id);
                if (enUso)
                {
                    TempData["Error"] = "No se puede eliminar: la membresía tiene inscripciones asociadas.";
                    return RedirectToAction("Index");
                }
                db.Membresias.Remove(membresia);
                db.SaveChanges();
                TempData["Mensaje"] = "Plan de membresía eliminado correctamente.";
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
