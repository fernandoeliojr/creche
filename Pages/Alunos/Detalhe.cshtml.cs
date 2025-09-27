
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Alunos
{
    public class DetalheModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DetalheModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Alunos Alunos { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alunos = await _context.Alunos.FirstOrDefaultAsync(m => m.Id == id);

            if (alunos is not null)
            {
                Alunos = alunos;

                return Page();
            }

            return NotFound();
        }
    }
}
