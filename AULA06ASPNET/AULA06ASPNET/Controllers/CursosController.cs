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
    public class CursosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cursos
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Curso
                .Include(c => c.departamento);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Cursos/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null || _context.Curso == null)
            {
                return NotFound();
            }

            var curso = await _context.Curso
                .Include(c => c.departamento)
                .FirstOrDefaultAsync(m => m.cursoID == id);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        // GET: Cursos/Create
        public IActionResult Create()
        {
            ViewData["DepartamentoID"] = new SelectList(
                _context.Departamento,
                "DepartamentoID",
                "nome"
            );

            return View();
        }

        // POST: Cursos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("nome,DepartamentoID")] Curso curso)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var erro in item.Value.Errors)
                    {
                        Console.WriteLine(
                            $"CAMPO: {item.Key} - ERRO: {erro.ErrorMessage}"
                        );
                    }
                }

                ViewData["DepartamentoID"] = new SelectList(
                    _context.Departamento,
                    "DepartamentoID",
                    "nome",
                    curso.DepartamentoID
                );

                return View(curso);
            }

            _context.Add(curso);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Cursos/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null || _context.Curso == null)
            {
                return NotFound();
            }

            var curso = await _context.Curso.FindAsync(id);

            if (curso == null)
            {
                return NotFound();
            }

            ViewData["DepartamentoID"] = new SelectList(
                _context.Departamento,
                "DepartamentoID",
                "nome",
                curso.DepartamentoID
            );

            return View(curso);
        }

        // POST: Cursos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            long? id,
            [Bind("cursoID,nome,DepartamentoID")] Curso curso)
        {
            if (id != curso.cursoID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(curso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CursoExists(curso.cursoID))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["DepartamentoID"] = new SelectList(
                _context.Departamento,
                "DepartamentoID",
                "nome",
                curso.DepartamentoID
            );

            return View(curso);
        }

        // GET: Cursos/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null || _context.Curso == null)
            {
                return NotFound();
            }

            var curso = await _context.Curso
                .Include(c => c.departamento)
                .FirstOrDefaultAsync(m => m.cursoID == id);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        // POST: Cursos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long? id)
        {
            if (_context.Curso == null)
            {
                return Problem(
                    "Entity set 'ApplicationDbContext.Curso' is null."
                );
            }

            var curso = await _context.Curso.FindAsync(id);

            if (curso != null)
            {
                _context.Curso.Remove(curso);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool CursoExists(long id)
        {
            return _context.Curso.Any(
                e => e.cursoID == id
            );
        }
    }
}