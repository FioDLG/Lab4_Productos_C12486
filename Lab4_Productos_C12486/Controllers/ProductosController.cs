using Lab4_Productos_C12486.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab4_Productos_C12486.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            var lista = ProductoRepositorio.ObtenerTodos();
            return View(lista);
        }

        public IActionResult Detalles(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Producto producto)
        {
            if (ModelState.IsValid)
            {
                ProductoRepositorio.Agregar(producto);
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        public IActionResult Editar(Producto producto)
        {
            if (ModelState.IsValid)
            {
                ProductoRepositorio.Actualizar(producto);
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Eliminar")]
        public IActionResult ConfirmarEliminar(int id)
        {
            ProductoRepositorio.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}

