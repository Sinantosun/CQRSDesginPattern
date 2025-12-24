using CQRSDesginPattern.Dal.Entites;
using Microsoft.EntityFrameworkCore;

namespace CQRSDesginPattern.Dal.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options):base(options)
        {
            
        }
        public DbSet<Category> Categories { get; set; }
    }
}
