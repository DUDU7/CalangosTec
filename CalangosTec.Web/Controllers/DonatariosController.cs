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
    public class DonatariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonatariosController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Donatarios.ToListAsync());
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donatario = await _context.Donatarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (donatario == null)
            {
                return NotFound();
            }

            return View(donatario);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Documento,Endereco,Telefone")] Donatario donatario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(donatario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(donatario);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donatario = await _context.Donatarios.FindAsync(id);
            if (donatario == null)
            {
                return NotFound();
            }
            return View(donatario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Documento,Endereco,Telefone")] Donatario donatario)
        {
            if (id != donatario.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donatario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonatarioExists(donatario.Id))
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
            return View(donatario);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donatario = await _context.Donatarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (donatario == null)
            {
                return NotFound();
            }

            return View(donatario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donatario = await _context.Donatarios.FindAsync(id);
            if (donatario != null)
            {
                _context.Donatarios.Remove(donatario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DonatarioExists(int id)
        {
            return _context.Donatarios.Any(e => e.Id == id);
        }
    }
}
