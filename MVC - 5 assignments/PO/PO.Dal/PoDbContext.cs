using Microsoft.EntityFrameworkCore;
using PO.Entities;

namespace PO.Dal;

public class PoDbContext : DbContext
{
    public PoDbContext()
    {

    }

    public PoDbContext(DbContextOptions<PoDbContext> options) : base(options)
    {

    }

    public DbSet<Customer> Customers { get; set; } // Name always be Plural as it create a table and entity name must be singular
    public DbSet<Order> Orders { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=EfCorePoDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }
    }
}
