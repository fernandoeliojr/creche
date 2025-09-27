using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Turmas
{
    public class IndexModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public IndexModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Turmas> Turmas { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Turmas = await _context.Turmas.ToListAsync();
        }
    }
}
