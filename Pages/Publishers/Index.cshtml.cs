using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Matean_Razvan_Laborator2.Data;
using Matean_Razvan_Laborator2.Models;

namespace Matean_Razvan_Laborator2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context _context;

        public IndexModel(Matean_Razvan_Laborator2.Data.Matean_Razvan_Laborator2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Publisher = await _context.Publisher.ToListAsync();
        }
    }
}
