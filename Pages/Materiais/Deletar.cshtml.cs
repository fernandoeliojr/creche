using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Materiais
{
    public class DeletarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DeletarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Materiais Materiais { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var materiais = await _context.Materiais.FirstOrDefaultAsync(m => m.Id == id);

            if (materiais is not null)
            {
                Materiais = materiais;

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

            var materiais = await _context.Materiais.FindAsync(id);
            if (materiais != null)
            {
                Materiais = materiais;
                _context.Materiais.Remove(Materiais);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
