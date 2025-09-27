using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Recados
{
    public class DetalhesModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public DetalhesModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Recados Recados { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recados = await _context.Recados.FirstOrDefaultAsync(m => m.Id == id);

            if (recados is not null)
            {
                Recados = recados;

                return Page();
            }

            return NotFound();
        }
    }
}
