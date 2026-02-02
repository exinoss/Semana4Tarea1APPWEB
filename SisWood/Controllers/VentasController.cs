using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisWood.Data;
using SisWood.Models;

namespace SisWood.Controllers
{
    public class VentasController : Controller
    {
        private readonly WoodDbContext _context;

        public VentasController(WoodDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = _context.Ventas.Include(v => v.Cliente);
            return View(await ventas.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.DetalleVentas)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null) return NotFound();

            return View(venta);
        }

        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre");
            ViewBag.Productos = _context.Productos.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venta venta, List<DetalleVenta> DetalleVentas)
        {
            // Remover validaciones de navegación
            ModelState.Remove("Cliente");
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("DetalleVentas")).ToList())
            {
                ModelState.Remove(key);
            }

            if (ModelState.IsValid && DetalleVentas != null && DetalleVentas.Any())
            {
                venta.Fecha = DateTime.Now;
                
                // Calcular subtotales y total
                decimal total = 0;
                foreach (var detalle in DetalleVentas)
                {
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                    total += detalle.Subtotal;
                }
                venta.Total = total;
                venta.DetalleVentas = DetalleVentas;

                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", venta.ClienteId);
            ViewBag.Productos = _context.Productos.ToList();
            return View(venta);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas
                .Include(v => v.DetalleVentas)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (venta == null) return NotFound();

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", venta.ClienteId);
            ViewBag.Productos = _context.Productos.ToList();
            return View(venta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venta venta, List<DetalleVenta> DetalleVentas)
        {
            if (id != venta.Id) return NotFound();

            ModelState.Remove("Cliente");
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("DetalleVentas")).ToList())
            {
                ModelState.Remove(key);
            }

            if (ModelState.IsValid && DetalleVentas != null && DetalleVentas.Any())
            {
                try
                {
                    // Eliminar detalles anteriores
                    var existingDetails = await _context.DetalleVentas.Where(d => d.VentaId == id).ToListAsync();
                    _context.DetalleVentas.RemoveRange(existingDetails);

                    // Calcular subtotales y total
                    decimal total = 0;
                    foreach (var detalle in DetalleVentas)
                    {
                        detalle.VentaId = id;
                        detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                        total += detalle.Subtotal;
                        _context.DetalleVentas.Add(detalle);
                    }
                    venta.Total = total;

                    _context.Update(venta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentaExists(venta.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nombre", venta.ClienteId);
            ViewBag.Productos = _context.Productos.ToList();
            return View(venta);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null) return NotFound();

            return View(venta);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VentaExists(int id)
        {
            return _context.Ventas.Any(e => e.Id == id);
        }
    }
}
