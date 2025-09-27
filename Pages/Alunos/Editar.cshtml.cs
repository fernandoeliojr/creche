
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Alunos
{
    public class EditarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public EditarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Alunos Alunos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alunos =  await _context.Alunos.FirstOrDefaultAsync(m => m.Id == id);
            if (alunos == null)
            {
                return NotFound();
            }
            Alunos = alunos;
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Alunos).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlunosExists(Alunos.Id))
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

        private bool AlunosExists(int id)
        {
            return _context.Alunos.Any(e => e.Id == id);
        }
    }
}
