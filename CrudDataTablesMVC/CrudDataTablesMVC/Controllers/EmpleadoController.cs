using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using CrudDataTablesMVC.Models; // Ajustar al namespace del proyecto

namespace CrudDataTablesMVC.Controllers
{
    public class EmpleadoController : Controller
    {
        // Instancia del contexto de base de datos de Entity Framework
        private EmpresaDBEntities db = new EmpresaDBEntities();

        // 1. READ: Listar empleados
        public ActionResult Index()
        {
            return View(db.Empleados.ToList());
        }

        // 2. CREATE: Mostrar formulario
        public ActionResult Create()
        {
            return View();
        }

        // 3. CREATE: Guardar datos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Nombre,Departamento,Salario")] Empleados empleado)
        {
            if (ModelState.IsValid)
            {
                db.Empleados.Add(empleado);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(empleado);
        }

        // 4. UPDATE: Mostrar formulario con datos
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Empleados empleado = db.Empleados.Find(id);
            if (empleado == null) return HttpNotFound();
            return View(empleado);
        }

        // 5. UPDATE: Guardar cambios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Nombre,Departamento,Salario")] Empleados empleado)
        {
            if (ModelState.IsValid)
            {
                db.Entry(empleado).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(empleado);
        }

        // 6. DELETE: Mostrar confirmación
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Empleados empleado = db.Empleados.Find(id);
            if (empleado == null) return HttpNotFound();
            return View(empleado);
        }

        // 7. DELETE: Confirmar y eliminar
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Empleados empleado = db.Empleados.Find(id);
            db.Empleados.Remove(empleado);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
