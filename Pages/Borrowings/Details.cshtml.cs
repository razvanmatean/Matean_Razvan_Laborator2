using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Matean_Razvan_Laborator2.Data;
using Matean_Razvan_Laborator2.Models;
using System.Threading.Tasks;

namespace Matean_Razvan_Laborator2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Matean_Razvan_Laborator2Context _context;

        public DetailsModel(Matean_Razvan_Laborator2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book)
                    .ThenInclude(bk => bk.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
                return NotFound();

            return Page();
        }
    }
}
