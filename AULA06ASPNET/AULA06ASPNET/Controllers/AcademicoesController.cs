using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AULA06ASPNET.Data;
using AULA06ASPNET.Models;

namespace AULA06ASPNET.Controllers
{
    public class AcademicoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcademicoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Academicoes
        public async Task<IActionResult> Index()
        {
            return _context.Academico != null ?
                        View(await _context.Academico.ToListAsync()) :
                        Problem("Entity set 'ApplicationDbContext.Academico'  is null.");
        }

        // GET: Academicoes/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null || _context.Academico == null)
            {
                return NotFound();
            }

            var academico = await _context.Academico
                .FirstOrDefaultAsync(m => m.AcademicoID == id);
            if (academico == null)
            {
                return NotFound();
            }

            return View(academico);
        }

        // GET: Academicoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Academicoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AcademicoID,RegistroAcademico,Nome,Nascimento,formFile")] Academico academico)
        {
            // Converte o arquivo enviado (IFormFile) para byte[] antes de validar/salvar
            if (academico.formFile != null && academico.formFile.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await academico.formFile.CopyToAsync(ms);
                    academico.Foto = ms.ToArray();
                    academico.FotoMimeType = academico.formFile.ContentType;
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(academico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(academico);
        }

        // GET: Academicoes/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null || _context.Academico == null)
            {
                return NotFound();
            }

            var academico = await _context.Academico.FindAsync(id);
            if (academico == null)
            {
                return NotFound();
            }
            return View(academico);
        }

        // POST: Academicoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long? id, [Bind("AcademicoID,RegistroAcademico,Nome,Nascimento,formFile")] Academico academico)
        {
            if (id != academico.AcademicoID)
            {
                return NotFound();
            }

            // Só sobrescreve a foto existente se o usuário enviou um novo arquivo
            if (academico.formFile != null && academico.formFile.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await academico.formFile.CopyToAsync(ms);
                    academico.Foto = ms.ToArray();
                    academico.FotoMimeType = academico.formFile.ContentType;
                }
            }
            else
            {
                // Mantém a foto que já estava salva no banco, já que o Bind não trouxe Foto/FotoMimeType
                var existente = await _context.Academico
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.AcademicoID == id);
                if (existente != null)
                {
                    academico.Foto = existente.Foto;
                    academico.FotoMimeType = existente.FotoMimeType;
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(academico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AcademicoExists(academico.AcademicoID))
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
            return View(academico);
        }

        // GET: Academicoes/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null || _context.Academico == null)
            {
                return NotFound();
            }

            var academico = await _context.Academico
                .FirstOrDefaultAsync(m => m.AcademicoID == id);
            if (academico == null)
            {
                return NotFound();
            }

            return View(academico);
        }

        // POST: Academicoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long? id)
        {
            if (_context.Academico == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Academico'  is null.");
            }
            var academico = await _context.Academico.FindAsync(id);
            if (academico != null)
            {
                _context.Academico.Remove(academico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AcademicoExists(long? id)
        {
            return (_context.Academico?.Any(e => e.AcademicoID == id)).GetValueOrDefault();
        }
    }
}