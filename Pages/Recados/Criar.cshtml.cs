using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Creche.Models;

namespace Creche.Pages_Recados
{
    public class CriarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public CriarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome");
            return Page();
        }

        [BindProperty]
        public Recados Recados { get; set; } = default!;
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Recados.Add(Recados);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
