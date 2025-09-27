using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Atividades
{
    public class IndexModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public IndexModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Atividades> Atividades { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Atividades = await _context.Atividades
                .Include(a => a.Profissional).ToListAsync();
        }
    }
}
