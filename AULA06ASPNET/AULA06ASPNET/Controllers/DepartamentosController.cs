using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AULA05ASPNET.Models;
using AULA06ASPNET.Data;

namespace AULA06ASPNET.Controllers
{
    public class DepartamentosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartamentosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Departamentos
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Departamento
                .Include(d => d.instituicao);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Departamentos/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null || _context.Departamento == null)
            {
                return NotFound();
            }

            var departamento = await _context.Departamento
                .Include(d => d.instituicao)
                .FirstOrDefaultAsync(m => m.DepartamentoID == id);

            if (departamento == null)
            {
                return NotFound();
            }

            return View(departamento);
        }

        // GET: Departamentos/Create
        public IActionResult Create()
        {
            ViewData["InstituicaoID"] = new SelectList(
                _context.Instituicao,
                "InstituicaoID",
                "endereco"
            );

            return View();
        }

        // POST: Departamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("nome,InstituicaoID")] Departamento departamento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(departamento);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["InstituicaoID"] = new SelectList(
                _context.Instituicao,
                "InstituicaoID",
                "endereco",
                departamento.InstituicaoID
            );

            return View(departamento);
        }

        // GET: Departamentos/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null || _context.Departamento == null)
            {
                return NotFound();
            }

            var departamento = await _context.Departamento.FindAsync(id);

            if (departamento == null)
            {
                return NotFound();
            }

            ViewData["InstituicaoID"] = new SelectList(
                _context.Instituicao,
                "InstituicaoID",
                "endereco",
                departamento.InstituicaoID
            );

            return View(departamento);
        }

        // POST: Departamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            long? id,
            [Bind("DepartamentoID,nome,InstituicaoID")] Departamento departamento)
        {
            if (id != departamento.DepartamentoID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(departamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartamentoExists(departamento.DepartamentoID))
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

            ViewData["InstituicaoID"] = new SelectList(
                _context.Instituicao,
                "InstituicaoID",
                "endereco",
                departamento.InstituicaoID
            );

            return View(departamento);
        }

        // GET: Departamentos/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null || _context.Departamento == null)
            {
                return NotFound();
            }

            var departamento = await _context.Departamento
                .Include(d => d.instituicao)
                .FirstOrDefaultAsync(m => m.DepartamentoID == id);

            if (departamento == null)
            {
                return NotFound();
            }

            return View(departamento);
        }

        // POST: Departamentos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long? id)
        {
            if (_context.Departamento == null)
            {
                return Problem(
                    "Entity set 'ApplicationDbContext.Departamento' is null."
                );
            }

            var departamento = await _context.Departamento.FindAsync(id);

            if (departamento != null)
            {
                _context.Departamento.Remove(departamento);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool DepartamentoExists(long id)
        {
            return _context.Departamento.Any(
                e => e.DepartamentoID == id
            );
        }
    }
}