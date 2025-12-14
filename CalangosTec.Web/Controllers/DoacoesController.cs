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
    public class DoacoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly ILogger<DoacoesController> _logger;

        public DoacoesController(ApplicationDbContext context, ILogger<DoacoesController> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Doacoes.Include(d => d.Doador);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doacao = await _context.Doacoes
                .Include(d => d.Doador)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doacao == null)
            {
                return NotFound();
            }

            return View(doacao);
        }
        public IActionResult Create()
        {
            ViewData["DoadorId"] = new SelectList(_context.Doadores, "Id", "CPF");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NomeItem,Quantidade,DataDoacao,DoadorId")] Doacao doacao)
        {
            if (ModelState.IsValid)
            {
                _logger.LogInformation("AUDITORIA: Nova doação registrada! Item: {Item} | Quantidade: {Qtd} | Data: {Data}",
                    doacao.NomeItem, doacao.Quantidade, DateTime.Now);
                _context.Add(doacao);
                await _context.SaveChangesAsync();

                TempData["MensagemSucesso"] = "Doação registrada com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            ViewData["DoadorId"] = new SelectList(_context.Doadores, "Id", "CPF", doacao.DoadorId);
            return View(doacao);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doacao = await _context.Doacoes.FindAsync(id);
            if (doacao == null)
            {
                return NotFound();
            }
            ViewData["DoadorId"] = new SelectList(_context.Doadores, "Id", "CPF", doacao.DoadorId);
            return View(doacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomeItem,Quantidade,DataDoacao,DoadorId")] Doacao doacao)
        {
            if (id != doacao.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(doacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoacaoExists(doacao.Id))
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
            ViewData["DoadorId"] = new SelectList(_context.Doadores, "Id", "CPF", doacao.DoadorId);
            return View(doacao);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doacao = await _context.Doacoes
                .Include(d => d.Doador)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doacao == null)
            {
                return NotFound();
            }

            return View(doacao);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doacao = await _context.Doacoes.FindAsync(id);
            if (doacao != null)
            {
                _context.Doacoes.Remove(doacao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DoacaoExists(int id)
        {
            return _context.Doacoes.Any(e => e.Id == id);
        }
    }
}
