using Dinevora.Data;
using DInevora.Entities.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class DinevoraContext : IdentityDbContext<ApplicationUser>
{
    public DinevoraContext(DbContextOptions<DinevoraContext> options) : base(options)
    {
    }

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<RestaurantTable> RestaurantTables => Set<RestaurantTable>();
    public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<GuestSession> GuestSessions => Set<GuestSession>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Restaurant
        b.Entity<Restaurant>(e =>
        {
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.RadiusMeters).HasDefaultValue(50);
        });

        // Subscription (1:1 with Restaurant)
        b.Entity<Subscription>(e =>
        {
            e.HasIndex(x => x.RestaurantId).IsUnique();
            e.HasOne(x => x.Restaurant)
             .WithOne(r => r.Subscription)
             .HasForeignKey<Subscription>(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // RestaurantTable
        b.Entity<RestaurantTable>(e =>
        {
            e.HasIndex(x => x.QrToken).IsUnique();
            e.HasIndex(x => new { x.RestaurantId, x.TableNumber }).IsUnique();
            e.HasOne(x => x.Restaurant)
             .WithMany(r => r.Tables)
             .HasForeignKey(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // MenuCategory
        b.Entity<MenuCategory>(e =>
        {
            e.HasIndex(x => new { x.RestaurantId, x.SortOrder });
            e.HasOne(x => x.Restaurant)
             .WithMany(r => r.Categories)
             .HasForeignKey(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // MenuItem
        b.Entity<MenuItem>(e =>
        {
            e.HasIndex(x => new { x.RestaurantId, x.CategoryId });
            e.HasOne(x => x.Category)
             .WithMany(c => c.Items)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Restaurant)
             .WithMany(r => r.MenuItems)
             .HasForeignKey(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Order
        b.Entity<Order>(e =>
        {
            e.HasIndex(x => x.OrderNumber).IsUnique();
            e.HasIndex(x => new { x.RestaurantId, x.Status, x.CreatedAt });
            e.HasIndex(x => x.GuestSessionId);
            e.HasOne(x => x.Table)
             .WithMany(t => t.Orders)
             .HasForeignKey(x => x.TableId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Restaurant)
             .WithMany(r => r.Orders)
             .HasForeignKey(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderItem
        b.Entity<OrderItem>(e =>
        {
            e.HasIndex(x => x.OrderId);
            e.HasOne(x => x.Order)
             .WithMany(o => o.Items)
             .HasForeignKey(x => x.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.MenuItem)
             .WithMany(m => m.OrderItems)
             .HasForeignKey(x => x.MenuItemId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment
        b.Entity<Payment>(e =>
        {
            e.HasIndex(x => x.OrderId);
            e.HasOne(x => x.Order)
             .WithOne(o => o.Payment)
             .HasForeignKey<Payment>(x => x.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // GuestSession
        b.Entity<GuestSession>(e =>
        {
            e.HasIndex(x => new { x.RestaurantId, x.IsInsideRadius });
            e.HasIndex(x => x.OutsideSince);
            e.HasOne(x => x.Restaurant)
             .WithMany(r => r.GuestSessions)
             .HasForeignKey(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Table)
             .WithMany()
             .HasForeignKey(x => x.TableId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ApplicationUser -> Restaurant
        b.Entity<ApplicationUser>(e =>
        {
            e.HasOne(x => x.Restaurant)
             .WithMany()
             .HasForeignKey(x => x.RestaurantId)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
