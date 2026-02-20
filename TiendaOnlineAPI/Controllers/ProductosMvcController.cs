using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaOnlineAPI.Models;

namespace TiendaOnlineAPI.Controllers
{
    public class ProductosMvcController : Controller
    {
        private readonly TiendaContext _context;

        public ProductosMvcController(TiendaContext context)
        {
            _context = context;
        }

        // GET: ProductosMvcController
        public ActionResult Index()
        {
            var productos = _context.Productos
            .Include(p => p.Categoria)
            .ToList();

            return View(productos);
        }

        // GET: ProductosMvcController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProductosMvcController/Create
        public ActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre");
            return View();
        }

        // POST: ProductosMvcController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoriaId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                    _context.Categorias, "CategoriaId", "Nombre", producto.CategoriaId
                );
                return View(producto);
            }

            _context.Productos.Add(producto);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: ProductosMvcController/Edit/5
        public ActionResult Edit(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return NotFound();

            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", producto.CategoriaId);
            return View(producto);
        }

        // POST: ProductosMvcController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Producto producto)
        {
            if (id != producto.ProductoId) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", producto.CategoriaId);
                return View(producto);
            }

            var productoDb = _context.Productos.Find(id);
            if (productoDb == null) return NotFound();

     
            productoDb.Nombre = producto.Nombre;
            productoDb.Descripcion = producto.Descripcion;
            productoDb.Precio = producto.Precio;
            productoDb.UrlImage = producto.UrlImage;
            productoDb.CategoriaId = producto.CategoriaId;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        // POST: ProductosMvcController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return NotFound();

            _context.Productos.Remove(producto);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
