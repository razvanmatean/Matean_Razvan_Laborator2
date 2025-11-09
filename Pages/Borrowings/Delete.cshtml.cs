using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Matean_Razvan_Laborator2.Data;
using Matean_Razvan_Laborator2.Models;
using System.Threading.Tasks;

namespace Matean_Razvan_Laborator2.Pages.Borrowings
{
    public class DeleteModel : PageModel
    {
        private readonly Matean_Razvan_Laborator2Context _context;

        public DeleteModel(Matean_Razvan_Laborator2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; }

        // GET: Delete
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book)
                    .ThenInclude(bk => bk.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
            {
                return NotFound();
            }

            return Page();
        }

        // POST: Delete
        public async Task<IActionResult> OnPostAsync()
        {
            if (Borrowing == null || Borrowing.ID == 0)
            {
                return NotFound();
            }

            var borrowingToDelete = await _context.Borrowing.FindAsync(Borrowing.ID);

            if (borrowingToDelete != null)
            {
                _context.Borrowing.Remove(borrowingToDelete);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
