using Microsoft.EntityFrameworkCore;

namespace Password_Security_Analyzer.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pass> Passes { get; set; }
    }
}