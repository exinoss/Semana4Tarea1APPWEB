using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisWood.Data;
using SisWood.Models;

namespace SisWood.Controllers
{
    public class InventariosController : Controller
    {
        private readonly WoodDbContext _context;

        public InventariosController(WoodDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var inventarios = _context.Inventarios.Include(i => i.Producto);
            return View(await inventarios.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var inventario = await _context.Inventarios
                .Include(i => i.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inventario == null) return NotFound();

            return View(inventario);
        }

        public IActionResult Create()
        {
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductoId,Cantidad,Ubicacion,FechaActualizacion,Observaciones")] Inventario inventario)
        {
            if (ModelState.IsValid)
            {
                inventario.FechaActualizacion = DateTime.Now;
                _context.Add(inventario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", inventario.ProductoId);
            return View(inventario);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var inventario = await _context.Inventarios.FindAsync(id);
            if (inventario == null) return NotFound();

            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", inventario.ProductoId);
            return View(inventario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductoId,Cantidad,Ubicacion,FechaActualizacion,Observaciones")] Inventario inventario)
        {
            if (id != inventario.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    inventario.FechaActualizacion = DateTime.Now;
                    _context.Update(inventario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventarioExists(inventario.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", inventario.ProductoId);
            return View(inventario);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var inventario = await _context.Inventarios
                .Include(i => i.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inventario == null) return NotFound();

            return View(inventario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inventario = await _context.Inventarios.FindAsync(id);
            if (inventario != null)
            {
                _context.Inventarios.Remove(inventario);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool InventarioExists(int id)
        {
            return _context.Inventarios.Any(e => e.Id == id);
        }
    }
}
