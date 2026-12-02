using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class PagosController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        public ActionResult Index()
        {
            var pagos = db.Pagos.Include(p => p.Cliente).OrderByDescending(p => p.Fecha).ToList();
            return View(pagos);
        }

        public ActionResult Create()
        {
            CargarClientes();
            return View(new Pago { Fecha = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ClienteId,InscripcionId,Fecha,Monto,MetodoPago,Concepto")] Pago pago)
        {
            if (ModelState.IsValid)
            {
                db.Pagos.Add(pago);
                db.SaveChanges();
                TempData["Mensaje"] = "Pago registrado correctamente.";
                return RedirectToAction("Index");
            }
            CargarClientes(pago.ClienteId);
            return View(pago);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var pago = db.Pagos.Find(id);
            if (pago == null) return HttpNotFound();
            CargarClientes(pago.ClienteId);
            return View(pago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ClienteId,InscripcionId,Fecha,Monto,MetodoPago,Concepto")] Pago pago)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pago).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Pago actualizado correctamente.";
                return RedirectToAction("Index");
            }
            CargarClientes(pago.ClienteId);
            return View(pago);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var pago = db.Pagos.Include(p => p.Cliente).FirstOrDefault(p => p.Id == id);
            if (pago == null) return HttpNotFound();
            return View(pago);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var pago = db.Pagos.Find(id);
            if (pago != null)
            {
                db.Pagos.Remove(pago);
                db.SaveChanges();
                TempData["Mensaje"] = "Pago eliminado correctamente.";
            }
            return RedirectToAction("Index");
        }

        private void CargarClientes(object seleccionado = null)
        {
            ViewBag.ClienteId = new SelectList(db.Clientes.OrderBy(c => c.Nombre), "Id", "NombreCompleto", seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
