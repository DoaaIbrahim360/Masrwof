using Masrwof.Components.Model;
using Microsoft.EntityFrameworkCore;
 
namespace Masrwof.Components.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Category> Category { get; set; }
         //اضافة category 
    }
}