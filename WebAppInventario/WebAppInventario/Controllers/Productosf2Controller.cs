using System;
using System.Linq;
using System.Web.Mvc;
using WebAppInventario.Models;

namespace TuProyecto.Controllers
{
    public class Productosf2Controller : Controller
    {
        InventarioDBEntities db = new InventarioDBEntities();

        public ActionResult Index()
        {
            return View();
        }

        // 🔹 LISTAR PRODUCTOS
        public JsonResult Listar()
        {
            var lista = db.Productos
                .Select(p => new
                {
                    p.IdProducto,
                    p.Nombre,
                    p.Precio,
                    p.IdCategoria,
                    Categoria = p.Categorias.Nombre
                }).ToList();

            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        // 🔹 LISTAR CATEGORIAS (IMPORTANTE PARA EL COMBO)
        public JsonResult ListarCategorias()
        {
            var lista = db.Categorias
                .Select(c => new
                {
                    c.IdCategoria,
                    c.Nombre
                }).ToList();

            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        // 🔹 GUARDAR (INSERT Y UPDATE)
        [HttpPost]
        public JsonResult Guardar(Productos obj)
        {
            try
            {
                if (obj.IdProducto == 0)
                {
                    db.Productos.Add(obj);
                }
                else
                {
                    var data = db.Productos.Find(obj.IdProducto);

                    data.Nombre = obj.Nombre;
                    data.Precio = obj.Precio;
                    data.IdCategoria = obj.IdCategoria;
                }

                db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // 🔹 ELIMINAR
        [HttpPost]
        public JsonResult Eliminar(int id)
        {
            try
            {
                var data = db.Productos.Find(id);
                db.Productos.Remove(data);
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }
    }
}
