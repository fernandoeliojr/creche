using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Atividades
{
    public class DeletarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DeletarModel(Creche.Data.ApplicationDbContext context)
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

            var atividades = await _context.Atividades.FirstOrDefaultAsync(m => m.Id == id);

            if (atividades is not null)
            {
                Atividades = atividades;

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

            var atividades = await _context.Atividades.FindAsync(id);
            if (atividades != null)
            {
                Atividades = atividades;
                _context.Atividades.Remove(Atividades);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
