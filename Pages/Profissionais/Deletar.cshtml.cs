using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Profissionais
{
    public class DeletarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DeletarModel(Creche.Data.ApplicationDbContext context)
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

            var profissionais = await _context.Profissionais.FirstOrDefaultAsync(m => m.Id == id);

            if (profissionais is not null)
            {
                Profissionais = profissionais;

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

            var profissionais = await _context.Profissionais.FindAsync(id);
            if (profissionais != null)
            {
                Profissionais = profissionais;
                _context.Profissionais.Remove(Profissionais);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
