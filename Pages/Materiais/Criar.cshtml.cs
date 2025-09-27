using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Creche.Models;

namespace Creche.Pages_Materiais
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
        ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome");
            return Page();
        }

        [BindProperty]
        public Materiais Materiais { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Materiais.Add(Materiais);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
