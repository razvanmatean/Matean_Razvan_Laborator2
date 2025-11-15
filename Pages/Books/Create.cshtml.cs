using Matean_Razvan_Laborator2.Data;
using Matean_Razvan_Laborator2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Matean_Razvan_Laborator2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context _context;

        public CreateModel(Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            AuthorList = new SelectList(_context.Authors, "ID", "LastName");
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID",
            "PublisherName");
            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);
            Book = book;
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;
            public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            var newBook = new Book();
            if (selectedCategories != null)
            {
                newBook.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }
            Book.BookCategories = newBook.BookCategories;
            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
        public SelectList AuthorList { get; set; } = default!;
    }
}
