using AuthModule.Modeles;
using Microsoft.EntityFrameworkCore;

namespace AuthModule.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; } = null!;
    }
}
