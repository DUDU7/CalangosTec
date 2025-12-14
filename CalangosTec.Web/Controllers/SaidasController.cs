using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CalangosTec.Data;
using CalangosTec.Models;

namespace CalangosTec.Web.Controllers
{
    public class SaidasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SaidasController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Saidas.Include(s => s.Donatario);
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saida = await _context.Saidas
                .Include(s => s.Donatario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (saida == null)
            {
                return NotFound();
            }

            return View(saida);
        }
        public IActionResult Create()
        {
            ViewData["DonatarioId"] = new SelectList(_context.Donatarios, "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NomeItem,Quantidade,DataSaida,DonatarioId")] Saida saida)
        {
            if (ModelState.IsValid)
            {
                _context.Add(saida);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DonatarioId"] = new SelectList(_context.Donatarios, "Id", "Nome", saida.DonatarioId);
            return View(saida);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saida = await _context.Saidas.FindAsync(id);
            if (saida == null)
            {
                return NotFound();
            }
            ViewData["DonatarioId"] = new SelectList(_context.Donatarios, "Id", "Nome", saida.DonatarioId);
            return View(saida);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomeItem,Quantidade,DataSaida,DonatarioId")] Saida saida)
        {
            if (id != saida.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(saida);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SaidaExists(saida.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DonatarioId"] = new SelectList(_context.Donatarios, "Id", "Nome", saida.DonatarioId);
            return View(saida);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saida = await _context.Saidas
                .Include(s => s.Donatario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (saida == null)
            {
                return NotFound();
            }

            return View(saida);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var saida = await _context.Saidas.FindAsync(id);
            if (saida != null)
            {
                _context.Saidas.Remove(saida);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SaidaExists(int id)
        {
            return _context.Saidas.Any(e => e.Id == id);
        }
    }
}
