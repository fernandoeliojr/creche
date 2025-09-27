using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Recados
{
    public class DeletarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DeletarModel(Creche.Data.ApplicationDbContext context)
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

            var recados = await _context.Recados.FirstOrDefaultAsync(m => m.Id == id);

            if (recados is not null)
            {
                Recados = recados;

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

            var recados = await _context.Recados.FindAsync(id);
            if (recados != null)
            {
                Recados = recados;
                _context.Recados.Remove(Recados);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
