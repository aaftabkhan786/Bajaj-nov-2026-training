using Microsoft.EntityFrameworkCore;
using eCommerce.Domain;
namespace eCommerce.Dal;

public class ECommerceDbContext : DbContext
{

    public ECommerceDbContext()
    {

    }

    public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options)
    {

    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<PaymentOrder> PaymentOrders { get; set; }
    public DbSet<PaymentOrderItem> PaymentOrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=eCommerceDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category - Product Relationship
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PaymentOrder>()
            .HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(item => item.PaymentOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<PaymentOrder>().Property(order => order.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<PaymentOrderItem>().Property(item => item.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<PaymentOrderItem>().Property(item => item.LineTotal).HasPrecision(18, 2);
        modelBuilder.Entity<PaymentOrder>().HasIndex(order => order.ProviderOrderId).IsUnique();
        modelBuilder.Entity<PaymentOrder>().HasIndex(order => order.ProviderPaymentId).IsUnique();
    }

}