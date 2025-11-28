using Microsoft.EntityFrameworkCore;

namespace AFP.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Students>Students { get; set; }
        public DbSet<Result>Results { get; set; }
    }
}
