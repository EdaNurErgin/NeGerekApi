using Microsoft.EntityFrameworkCore;

namespace NeGerekApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 🔹 Buraya DbSet<T> ekleyeceksin:
        // public DbSet<User> Users { get; set; }
        // public DbSet<Item> Items { get; set; }
    }
}
