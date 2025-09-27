using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Materiais
{
    public class IndexModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public IndexModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Materiais> Materiais { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Materiais = await _context.Materiais
                .Include(m => m.Aluno).ToListAsync();
        }
    }
}
