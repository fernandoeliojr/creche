using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Creche.Pages_Turmas
{
    public class DetalhesModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DetalhesModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Turmas Turmas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turmas = await _context.Turmas.FirstOrDefaultAsync(m => m.Id == id);
            ViewData["ProfissionalId"] = new SelectList(_context.Alunos, "Id", "Nome");
            

            if (turmas is not null)
            {
                Turmas = turmas;

                return Page();
            }

            return NotFound();
        }
    }
}
