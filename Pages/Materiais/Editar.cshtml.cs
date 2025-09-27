using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Creche.Models;

namespace Creche.Pages_Materiais
{
    public class EditarModel : PageModel
    {
        private readonly Creche.Data.ApplicationDbContext _context;

        public EditarModel(Creche.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Materiais Materiais { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var materiais =  await _context.Materiais.FirstOrDefaultAsync(m => m.Id == id);
            if (materiais == null)
            {
                return NotFound();
            }
            Materiais = materiais;
            return Page();
        }
        
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Materiais).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MateriaisExists(Materiais.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool MateriaisExists(int id)
        {
            return _context.Materiais.Any(e => e.Id == id);
        }
    }
}
