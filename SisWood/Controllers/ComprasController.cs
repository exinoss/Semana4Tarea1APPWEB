using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisWood.Data;
using SisWood.Models;

namespace SisWood.Controllers
{
    public class ComprasController : Controller
    {
        private readonly WoodDbContext _context;

        public ComprasController(WoodDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var compras = _context.Compras.Include(c => c.Proveedor);
            return View(await compras.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.DetalleCompras)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (compra == null) return NotFound();

            return View(compra);
        }

        public IActionResult Create()
        {
            ViewData["ProveedorId"] = new SelectList(_context.Proveedores, "Id", "Nombre");
            ViewBag.Productos = _context.Productos.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Compra compra, List<DetalleCompra> DetalleCompras)
        {
            // Remover validaciones de navegación
            ModelState.Remove("Proveedor");
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("DetalleCompras")).ToList())
            {
                ModelState.Remove(key);
            }

            if (ModelState.IsValid && DetalleCompras != null && DetalleCompras.Any())
            {
                compra.Fecha = DateTime.Now;
                
                // Calcular subtotales y total
                decimal total = 0;
                foreach (var detalle in DetalleCompras)
                {
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                    total += detalle.Subtotal;
                }
                compra.Total = total;
                compra.DetalleCompras = DetalleCompras;

                _context.Add(compra);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["ProveedorId"] = new SelectList(_context.Proveedores, "Id", "Nombre", compra.ProveedorId);
            ViewBag.Productos = _context.Productos.ToList();
            return View(compra);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var compra = await _context.Compras
                .Include(c => c.DetalleCompras)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (compra == null) return NotFound();

            ViewData["ProveedorId"] = new SelectList(_context.Proveedores, "Id", "Nombre", compra.ProveedorId);
            ViewBag.Productos = _context.Productos.ToList();
            return View(compra);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Compra compra, List<DetalleCompra> DetalleCompras)
        {
            if (id != compra.Id) return NotFound();

            ModelState.Remove("Proveedor");
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("DetalleCompras")).ToList())
            {
                ModelState.Remove(key);
            }

            if (ModelState.IsValid && DetalleCompras != null && DetalleCompras.Any())
            {
                try
                {
                    // Eliminar detalles anteriores
                    var existingDetails = await _context.DetalleCompras.Where(d => d.CompraId == id).ToListAsync();
                    _context.DetalleCompras.RemoveRange(existingDetails);

                    // Calcular subtotales y total
                    decimal total = 0;
                    foreach (var detalle in DetalleCompras)
                    {
                        detalle.CompraId = id;
                        detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                        total += detalle.Subtotal;
                        _context.DetalleCompras.Add(detalle);
                    }
                    compra.Total = total;

                    _context.Update(compra);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompraExists(compra.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProveedorId"] = new SelectList(_context.Proveedores, "Id", "Nombre", compra.ProveedorId);
            ViewBag.Productos = _context.Productos.ToList();
            return View(compra);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (compra == null) return NotFound();

            return View(compra);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra != null)
            {
                _context.Compras.Remove(compra);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CompraExists(int id)
        {
            return _context.Compras.Any(e => e.Id == id);
        }
    }
}
