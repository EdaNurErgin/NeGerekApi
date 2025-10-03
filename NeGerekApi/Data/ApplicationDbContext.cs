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




        // Money/amount columns
        b.Entity<Listing>().Property(x => x.Price).HasColumnType("decimal(18,2)");
        b.Entity<Order>().Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
        b.Entity<OrderItem>().Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        b.Entity<User>().Property(x => x.MonthlySpendTarget).HasColumnType("decimal(18,2)");
        b.Entity<UserTransaction>().Property(x => x.Amount).HasColumnType("decimal(18,2)");

        b.Entity<OrderItem>()
          .Property(oi => oi.LineTotal)
          .HasColumnType("decimal(18,2)")
          .HasComputedColumnSql("[Quantity] * [UnitPrice]", stored: true);

        //  kısıtlar
        b.Entity<Listing>().HasCheckConstraint(
            "CK_Listings_Price_ByType",
            "( [Type] = 'Sale' AND [Price] IS NOT NULL AND [Price] > 0 ) OR ( [Type] = 'DonateEligible' AND [Price] IS NULL )"
        );

        b.Entity<ComboItem>()
          .HasIndex(ci => new { ci.ComboId, ci.ItemId })
          .IsUnique();

        // Donation  User (Donor / Receiver)
        b.Entity<Donation>()
            .HasOne(d => d.Donor)
            .WithMany(u => u.DonationsGiven)
            .HasForeignKey(d => d.DonorId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Donation>()
            .HasOne(d => d.Receiver)
            .WithMany(u => u.DonationsReceived)
            .HasForeignKey(d => d.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Donation  Listing
        b.Entity<Donation>()
            .HasOne(d => d.Listing)
            .WithMany() // 
            .HasForeignKey(d => d.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        // Item Owner (User)
        b.Entity<Item>()
          .HasOne(i => i.Owner)
          .WithMany(u => u.Items)
          .HasForeignKey(i => i.OwnerId)
          .OnDelete(DeleteBehavior.Restrict);

        // Item  Category
        b.Entity<Item>()
          .HasOne(i => i.Category)
          .WithMany(c => c.Items)
          .HasForeignKey(i => i.CategoryId)
          .OnDelete(DeleteBehavior.Restrict);

        // Order  Buyer (User)
        b.Entity<Order>()
          .HasOne(o => o.Buyer)
          .WithMany(u => u.Orders)
          .HasForeignKey(o => o.BuyerId)
          .OnDelete(DeleteBehavior.Restrict);

        // OrderItem  Order
        b.Entity<OrderItem>()
          .HasOne(oi => oi.Order)
          .WithMany(o => o.Items)
          .HasForeignKey(oi => oi.OrderId)
          .OnDelete(DeleteBehavior.Cascade);

        // OrderItem  Listing
        b.Entity<OrderItem>()
          .HasOne(oi => oi.Listing)
          .WithMany(l => l.OrderItems)
          .HasForeignKey(oi => oi.ListingId)
          .OnDelete(DeleteBehavior.Restrict);

        // DonationRequest  Listing
        b.Entity<DonationRequest>()
          .HasOne(dr => dr.Listing)
          .WithMany(l => l.DonationRequests)
          .HasForeignKey(dr => dr.ListingId)
          .OnDelete(DeleteBehavior.Cascade);

        // DonationRequest  Requester (User)
        b.Entity<DonationRequest>()
          .HasOne(dr => dr.Requester)
          .WithMany(u => u.DonationRequests)
          .HasForeignKey(dr => dr.RequesterId)
          .OnDelete(DeleteBehavior.Restrict);

        // Notification  User
        b.Entity<Notification>()
          .HasOne(n => n.User)
          .WithMany(u => u.Notifications)
          .HasForeignKey(n => n.UserId)
          .OnDelete(DeleteBehavior.Cascade);

        // Combo  Owner (User)
        b.Entity<Combo>()
          .HasOne(c => c.Owner)
          .WithMany(u => u.Combos)
          .HasForeignKey(c => c.OwnerId)
          .OnDelete(DeleteBehavior.Cascade);

        // ComboItem  Combo
        b.Entity<ComboItem>()
          .HasOne(ci => ci.Combo)
          .WithMany(c => c.Items)
          .HasForeignKey(ci => ci.ComboId)
          .OnDelete(DeleteBehavior.Cascade);

        // ComboItem  Item
        b.Entity<ComboItem>()
          .HasOne(ci => ci.Item)
          .WithMany(i => i.InCombos)
          .HasForeignKey(ci => ci.ItemId)
          .OnDelete(DeleteBehavior.Restrict);


        b.Entity<Listing>()
          .HasOne(l => l.Owner)
          .WithMany(u => u.Listings)
          .HasForeignKey(l => l.OwnerId)
          .OnDelete(DeleteBehavior.Restrict); 
      
        b.Entity<Listing>()
          .HasIndex(l => l.OwnerId);


        b.Entity<Listing>()
          .HasOne(l => l.Item)
          .WithMany(i => i.Listings)
          .HasForeignKey(l => l.ItemId)
          .OnDelete(DeleteBehavior.Restrict); 

        
        b.Entity<Listing>()
          .HasIndex("ItemId", "Status")
          .HasFilter("[Status] = 'Active'")
          .IsUnique();

       
        b.Entity<User>()
          .HasOne(u => u.Settings)
          .WithOne(s => s.User)
          .HasForeignKey<UserSettings>(s => s.UserId)
          .OnDelete(DeleteBehavior.Cascade); // veya Restrict tercihine göre


        b.Entity<OrderItem>()
           .HasCheckConstraint("CK_OrderItem_Quantity_Positive", "[Quantity] >= 1");

        b.Entity<OrderItem>()
          .HasCheckConstraint("CK_OrderItem_UnitPrice_NonNegative", "[UnitPrice] >= 0");
        b.Entity<UserTransaction>()
          .HasCheckConstraint("CK_UserTransaction_Amount_Positive", "[Amount] > 0");




    }
}
