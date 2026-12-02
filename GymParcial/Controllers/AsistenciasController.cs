using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class AsistenciasController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        public ActionResult Index()
        {
            var asistencias = db.Asistencias
                .Include(a => a.Cliente)
                .OrderByDescending(a => a.Fecha).ThenByDescending(a => a.HoraEntrada)
                .Take(200)
                .ToList();
            return View(asistencias);
        }

        public ActionResult Create()
        {
            CargarClientes();
            return View(new Asistencia { Fecha = DateTime.Today, HoraEntrada = DateTime.Now.TimeOfDay });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ClienteId,Fecha,HoraEntrada,HoraSalida")] Asistencia asistencia)
        {
            if (ModelState.IsValid)
            {
                db.Asistencias.Add(asistencia);
                db.SaveChanges();
                TempData["Mensaje"] = "Asistencia registrada correctamente.";
                return RedirectToAction("Index");
            }
            CargarClientes(asistencia.ClienteId);
            return View(asistencia);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var asistencia = db.Asistencias.Find(id);
            if (asistencia == null) return HttpNotFound();
            CargarClientes(asistencia.ClienteId);
            return View(asistencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ClienteId,Fecha,HoraEntrada,HoraSalida")] Asistencia asistencia)
        {
            if (ModelState.IsValid)
            {
                db.Entry(asistencia).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Asistencia actualizada correctamente.";
                return RedirectToAction("Index");
            }
            CargarClientes(asistencia.ClienteId);
            return View(asistencia);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var asistencia = db.Asistencias.Include(a => a.Cliente).FirstOrDefault(a => a.Id == id);
            if (asistencia == null) return HttpNotFound();
            return View(asistencia);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var asistencia = db.Asistencias.Find(id);
            if (asistencia != null)
            {
                db.Asistencias.Remove(asistencia);
                db.SaveChanges();
                TempData["Mensaje"] = "Asistencia eliminada correctamente.";
            }
            return RedirectToAction("Index");
        }

        private void CargarClientes(object seleccionado = null)
        {
            ViewBag.ClienteId = new SelectList(db.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "NombreCompleto", seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
