using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Matean_Razvan_Laborator2.Data;
using Matean_Razvan_Laborator2.Models;

namespace Matean_Razvan_Laborator2.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context _context;

        public CreateModel(Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            AuthorList = new SelectList(_context.Authors, "ID", "LastName");
            return Page();
        }

        [BindProperty]
        public Author Author { get; set; } = default!;
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                AuthorList = new SelectList(_context.Authors, "ID", "LastName");
                return Page();
            }

            _context.Authors.Add(Author);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
        public SelectList AuthorList { get; set; } = default!;
    }
}
