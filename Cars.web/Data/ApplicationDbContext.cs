using Cars.web.Models;
using Microsoft.EntityFrameworkCore;

namespace Cars.web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> Options) : base(Options)
        { 
        }
        public DbSet<Brand> Brand { get; set; }

    }
}
