using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Atividades
{
    public class EditarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public EditarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Atividades Atividades { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atividades =  await _context.Atividades.FirstOrDefaultAsync(m => m.Id == id);
            if (atividades == null)
            {
                return NotFound();
            }
            Atividades = atividades;
           ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Atividades).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AtividadesExists(Atividades.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool AtividadesExists(int id)
        {
            return _context.Atividades.Any(e => e.Id == id);
        }
    }
}
