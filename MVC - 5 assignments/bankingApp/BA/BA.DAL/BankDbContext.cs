using BA.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace BA.DAL;

public class BankDbContext : DbContext
{
    // Parameterless constructor
    public BankDbContext()
    {
    }

    // Constructor for Dependency Injection
    public BankDbContext(
        DbContextOptions<BankDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<AccountType> AccountTypes { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<TransactionType> TransactionTypes { get; set; }
    public DbSet<Beneficiary> Beneficiaries { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<LoanPayment> LoanPayments { get; set; }
    public DbSet<Card> Cards { get; set; }
    public DbSet<Nominee> Nominees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TPC inheritance
        modelBuilder.Entity<BaseEntity>()
            .UseTpcMappingStrategy();

        // Common primary key
        modelBuilder.Entity<BaseEntity>()
            .HasKey(e => e.Id);

        // Apply Fluent API configurations
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BankDbContext).Assembly);
    }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=BankManagementDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        }
    }
}
