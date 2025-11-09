using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matean_Razvan_Laborator2.Models;

namespace Matean_Razvan_Laborator2.Data
{
    public class Matean_Razvan_Laborator2Context : DbContext
    {
        public Matean_Razvan_Laborator2Context (DbContextOptions<Matean_Razvan_Laborator2Context> options)
            : base(options)
        {
        }

        public DbSet<Matean_Razvan_Laborator2.Models.Book> Book { get; set; } = default!;
        public DbSet<Matean_Razvan_Laborator2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Authors { get; set; } = default!;
        public DbSet<Matean_Razvan_Laborator2.Models.Category> Category { get; set; } = default!;
        public DbSet<Matean_Razvan_Laborator2.Models.Member> Member { get; set; } = default!;
        public DbSet<Matean_Razvan_Laborator2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
