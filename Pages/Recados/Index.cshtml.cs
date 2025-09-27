using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Recados
{
    public class IndexModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public IndexModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Recados> Recados { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Recados = await _context.Recados
                .Include(r => r.Profissional).ToListAsync();
        }
    }
}
