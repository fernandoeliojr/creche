using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Creche.Models;

namespace Creche.Pages_Turmas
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
            return Page();
        }

        [BindProperty]
        public Turmas Turmas { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Turmas.Add(Turmas);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
