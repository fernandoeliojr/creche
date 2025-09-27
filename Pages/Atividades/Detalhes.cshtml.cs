using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Creche.Pages_Atividades
{
    public class DetalhesModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DetalhesModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}
