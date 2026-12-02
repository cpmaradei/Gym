using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        public ActionResult Index()
        {
            var inscripciones = db.Inscripciones
                .Include(i => i.Cliente)
                .Include(i => i.Membresia)
                .OrderByDescending(i => i.FechaInicio)
                .ToList();
            return View(inscripciones);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var inscripcion = db.Inscripciones
                .Include(i => i.Cliente)
                .Include(i => i.Membresia)
                .FirstOrDefault(i => i.Id == id);
            if (inscripcion == null) return HttpNotFound();
            return View(inscripcion);
        }

        public ActionResult Create()
        {
            CargarListas();
            return View(new Inscripcion { FechaInicio = DateTime.Today, FechaRegistro = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ClienteId,MembresiaId,FechaInicio,Precio,EsRenovacion")] Inscripcion inscripcion)
        {
            var membresia = db.Membresias.Find(inscripcion.MembresiaId);
            if (membresia != null)
            {
                inscripcion.FechaFin = inscripcion.FechaInicio.AddDays(membresia.DuracionDias);
                if (inscripcion.Precio <= 0) inscripcion.Precio = membresia.Precio;
            }
            inscripcion.FechaRegistro = DateTime.Today;

            if (ModelState.IsValid)
            {
                db.Inscripciones.Add(inscripcion);
                db.SaveChanges();

                db.Pagos.Add(new Pago
                {
                    ClienteId = inscripcion.ClienteId,
                    InscripcionId = inscripcion.Id,
                    Fecha = inscripcion.FechaInicio,
                    Monto = inscripcion.Precio,
                    MetodoPago = "Efectivo",
                    Concepto = inscripcion.EsRenovacion ? "Renovación de membresía" : "Inscripción de membresía",
                });
                db.SaveChanges();

                TempData["Mensaje"] = "Inscripción registrada correctamente.";
                return RedirectToAction("Index");
            }
            CargarListas(inscripcion.ClienteId, inscripcion.MembresiaId);
            return View(inscripcion);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var inscripcion = db.Inscripciones.Find(id);
            if (inscripcion == null) return HttpNotFound();
            CargarListas(inscripcion.ClienteId, inscripcion.MembresiaId);
            return View(inscripcion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ClienteId,MembresiaId,FechaInicio,FechaFin,Precio,EsRenovacion,FechaRegistro")] Inscripcion inscripcion)
        {
            if (ModelState.IsValid)
            {
                db.Entry(inscripcion).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Inscripción actualizada correctamente.";
                return RedirectToAction("Index");
            }
            CargarListas(inscripcion.ClienteId, inscripcion.MembresiaId);
            return View(inscripcion);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var inscripcion = db.Inscripciones
                .Include(i => i.Cliente)
                .Include(i => i.Membresia)
                .FirstOrDefault(i => i.Id == id);
            if (inscripcion == null) return HttpNotFound();
            return View(inscripcion);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var inscripcion = db.Inscripciones.Find(id);
            if (inscripcion != null)
            {
                db.Inscripciones.Remove(inscripcion);
                db.SaveChanges();
                TempData["Mensaje"] = "Inscripción eliminada correctamente.";
            }
            return RedirectToAction("Index");
        }

        private void CargarListas(object cliente = null, object membresia = null)
        {
            ViewBag.ClienteId = new SelectList(db.Clientes.OrderBy(c => c.Nombre), "Id", "NombreCompleto", cliente);
            ViewBag.MembresiaId = new SelectList(db.Membresias.Where(m => m.Activa).OrderBy(m => m.DuracionDias), "Id", "Nombre", membresia);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
