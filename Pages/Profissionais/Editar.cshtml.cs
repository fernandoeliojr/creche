using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Profissionais
{
    public class EditarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public EditarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Profissionais Profissionais { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profissionais =  await _context.Profissionais.FirstOrDefaultAsync(m => m.Id == id);
            if (profissionais == null)
            {
                return NotFound();
            }
            Profissionais = profissionais;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Profissionais).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProfissionaisExists(Profissionais.Id))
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

        private bool ProfissionaisExists(int id)
        {
            return _context.Profissionais.Any(e => e.Id == id);
        }
    }
}
