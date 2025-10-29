using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Matean_Razvan_Laborator2.Data;
using Matean_Razvan_Laborator2.Models;

namespace Matean_Razvan_Laborator2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context _context;

        public IndexModel(Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context context)
        {
            _context = context;
        }
        public Category SelectedCategory { get; set; } = default!;
        public IList<Book> BooksInCategory { get; set; } = new List<Book>();

        public IList<Category> Category { get; set; } = default!;

        public async Task OnGetAsync(int? id)
        {
            Category = await _context.Category
                .Include(c => c.BookCategories)
                .ThenInclude(bc => bc.Book)
                .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                SelectedCategory = Category.FirstOrDefault(c => c.ID == id);

                if (SelectedCategory != null)
                {
                    BooksInCategory = SelectedCategory.BookCategories
                        .Select(bc => bc.Book)
                        .Distinct()
                        .ToList();
                }
            }
        }
    }
}
