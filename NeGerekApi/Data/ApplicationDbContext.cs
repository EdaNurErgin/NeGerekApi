using Microsoft.EntityFrameworkCore;
using NeGerekApi.Models;

namespace NeGerekApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<DonationRequest> DonationRequests => Set<DonationRequest>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Combo> Combos => Set<Combo>();
    public DbSet<ComboItem> ComboItems => Set<ComboItem>();
    public DbSet<UserTransaction> UserTransactions => Set<UserTransaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Enumları string sakla
        b.Entity<User>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<Listing>().Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        b.Entity<Listing>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<Order>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<DonationRequest>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<Donation>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<Combo>().Property(x => x.Visibility).HasConversion<string>().HasMaxLength(20);
        b.Entity<Combo>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<UserSettings>().Property(x => x.Language).HasConversion<string>().HasMaxLength(5);
        b.Entity<UserSettings>().Property(x => x.FontSize).HasConversion<string>().HasMaxLength(10);
        b.Entity<UserTransaction>().Property(x => x.Direction).HasConversion<string>().HasMaxLength(10);

        // Index ve varsayılan zamanlar
        b.Entity<User>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Category>().HasIndex(x => x.Slug).IsUnique();

        //CreatedAt için değer vermezsen, SQL Server otomatik olarak şu anki UTC zamanı ata
        b.Entity<User>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<UserSettings>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Category>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Item>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Listing>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Order>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<OrderItem>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<DonationRequest>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Donation>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Combo>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<ComboItem>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<Notification>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<UserTransaction>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        // Örnek kısıtlar
        b.Entity<Listing>().HasCheckConstraint(
            "CK_Listings_Price_ByType",
            "( [Type] = 'Sale' AND [Price] IS NOT NULL AND [Price] > 0 ) OR ( [Type] = 'DonateEligible' AND [Price] IS NULL )"
        );

        b.Entity<Listing>()
          .HasIndex("ItemId", "Status")
          .HasFilter("[Status] = 'Active'")
          .IsUnique();

        b.Entity<ComboItem>()
          .HasIndex(ci => new { ci.ComboId, ci.ItemId })
          .IsUnique();
    }
}
