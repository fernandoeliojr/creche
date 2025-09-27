using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Creche.Pages_Materiais
{
    public class DetalhesModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DetalhesModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Materiais Materiais { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var materiais = await _context.Materiais.FirstOrDefaultAsync(m => m.Id == id);
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome");

            if (materiais is not null)
            {
                Materiais = materiais;

                return Page();
            }

            return NotFound();
        }
    }
}
