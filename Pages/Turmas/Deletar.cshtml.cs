using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Turmas
{
    public class DeletarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DeletarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Turmas Turmas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turmas = await _context.Turmas.FirstOrDefaultAsync(m => m.Id == id);

            if (turmas is not null)
            {
                Turmas = turmas;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turmas = await _context.Turmas.FindAsync(id);
            if (turmas != null)
            {
                Turmas = turmas;
                _context.Turmas.Remove(Turmas);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
