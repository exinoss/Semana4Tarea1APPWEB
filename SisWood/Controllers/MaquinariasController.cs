using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SisWood.Data;
using SisWood.Models;

namespace SisWood.Controllers
{
    public class MaquinariasController : Controller
    {
        private readonly WoodDbContext _context;

        public MaquinariasController(WoodDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Maquinarias.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var maquinaria = await _context.Maquinarias.FirstOrDefaultAsync(m => m.Id == id);
            if (maquinaria == null) return NotFound();

            return View(maquinaria);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Marca,Modelo,FechaAdquisicion,Estado")] Maquinaria maquinaria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(maquinaria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(maquinaria);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var maquinaria = await _context.Maquinarias.FindAsync(id);
            if (maquinaria == null) return NotFound();

            return View(maquinaria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Marca,Modelo,FechaAdquisicion,Estado")] Maquinaria maquinaria)
        {
            if (id != maquinaria.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(maquinaria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MaquinariaExists(maquinaria.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(maquinaria);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var maquinaria = await _context.Maquinarias.FirstOrDefaultAsync(m => m.Id == id);
            if (maquinaria == null) return NotFound();

            return View(maquinaria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var maquinaria = await _context.Maquinarias.FindAsync(id);
            if (maquinaria != null)
            {
                _context.Maquinarias.Remove(maquinaria);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MaquinariaExists(int id)
        {
            return _context.Maquinarias.Any(e => e.Id == id);
        }
    }
}
