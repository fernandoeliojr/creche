using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Recados
{
    public class EditarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public EditarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Recados Recados { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recados =  await _context.Recados.FirstOrDefaultAsync(m => m.Id == id);
            if (recados == null)
            {
                return NotFound();
            }
            Recados = recados;
           ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Recados).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecadosExists(Recados.Id))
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

        private bool RecadosExists(int id)
        {
            return _context.Recados.Any(e => e.Id == id);
        }
    }
}
