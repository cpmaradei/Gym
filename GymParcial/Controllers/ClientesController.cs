using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GymParcial.Data;
using GymParcial.Models;
using Microsoft.EntityFrameworkCore;

namespace GymParcial.Controllers
{
    public class ClientesController : Controller
    {
        private readonly GymDbContext db = new GymDbContext();

        // GET: Clientes
        public ActionResult Index(string buscar)
        {
            var query = db.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                query = query.Where(c => c.Nombre.Contains(buscar)
                    || c.Apellido.Contains(buscar)
                    || c.Documento.Contains(buscar));
            }

            ViewBag.Buscar = buscar;
            var clientes = query.OrderBy(c => c.Apellido).ThenBy(c => c.Nombre).ToList();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var cliente = db.Clientes
                .Include(c => c.Inscripciones).ThenInclude(i => i.Membresia)
                .Include(c => c.ClienteRutinas).ThenInclude(cr => cr.Rutina)
                .Include(c => c.Asistencias)
                .FirstOrDefault(c => c.Id == id);

            if (cliente == null) return HttpNotFound();

            return View(cliente);
        }

        // GET: Clientes/Create
        public ActionResult Create()
        {
            return View(new Cliente { FechaRegistro = DateTime.Today });
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Apellido,Documento,Email,Telefono,FechaNacimiento,Direccion,FechaRegistro,Activo")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                db.Clientes.Add(cliente);
                db.SaveChanges();
                TempData["Mensaje"] = "Cliente registrado correctamente.";
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var cliente = db.Clientes.Find(id);
            if (cliente == null) return HttpNotFound();

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Apellido,Documento,Email,Telefono,FechaNacimiento,Direccion,FechaRegistro,Activo")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cliente).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Cliente actualizado correctamente.";
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var cliente = db.Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return HttpNotFound();

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var cliente = db.Clientes.Find(id);
            if (cliente != null)
            {
                db.Clientes.Remove(cliente);
                db.SaveChanges();
                TempData["Mensaje"] = "Cliente eliminado correctamente.";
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
