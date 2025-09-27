using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Profissionais
{
    public class IndexModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public IndexModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Profissionais> Profissionais { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Profissionais = await _context.Profissionais.ToListAsync();
        }
    }
}
