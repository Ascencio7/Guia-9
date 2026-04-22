using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using WebAppInventario.Models;

namespace WebAppInventario.Controllers
{
    public class ProductosController : Controller
    {
        // Instancia del contexto de Entity Framework
        private InventarioDBEntities db = new InventarioDBEntities();

        // GET: Productos
        public ActionResult Index()
        {
            // Enviamos las categorías a la vista para llenar el DropDownList (Select)
            ViewBag.Categorias = db.Categorias.ToList();
            return View();
        }


        // 2. LISTAR (AJAX)
        [HttpGet]
        public JsonResult Listar()
        {
            // Proyectamos a un tipo anónimo para evitar el error de referencia circular de EF al serializar a JSON
            var productos = db.Productos.Select(p => new {
                p.IdProducto,
                p.Nombre,
                p.Precio,
                p.IdCategoria,
                NombreCategoria = p.Categorias.Nombre
            }).ToList();

            return Json(productos, JsonRequestBehavior.AllowGet);
        }

        // 3. GUARDAR Y MODIFICAR (AJAX)
        [HttpPost]
        public JsonResult Guardar(Productos producto)
        {
            try
            {
                if (producto.IdProducto == 0)
                {
                    // Crear nuevo
                    db.Productos.Add(producto);
                }
                else
                {
                    // Modificar existente
                    var obj = db.Productos.Find(producto.IdProducto);
                    if (obj != null)
                    {
                        obj.Nombre = producto.Nombre;
                        obj.Precio = producto.Precio;
                        obj.IdCategoria = producto.IdCategoria;
                    }
                }
                db.SaveChanges();
                return Json(new { success = true, message = "Guardado con éxito" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // 4. ELIMINAR (AJAX)
        [HttpPost]
        public JsonResult Eliminar(int id)
        {
            try
            {
                var producto = db.Productos.Find(id);
                if (producto != null)
                {
                    db.Productos.Remove(producto);
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Producto no encontrado" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
