using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class InsuranceDbContext : DbContext
{
    public InsuranceDbContext(DbContextOptions<InsuranceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Agent> Agents { get; set; }

    public DbSet<InsuranceType> InsuranceTypes { get; set; }

    public DbSet<InsurancePolicy> InsurancePolicies { get; set; }

    public DbSet<Beneficiary> Beneficiaries { get; set; }

    public DbSet<PremiumPayment> PremiumPayments { get; set; }

    public DbSet<Claim> Claims { get; set; }

    public DbSet<ClaimDocument> ClaimDocuments { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer - InsurancePolicy
        modelBuilder.Entity<InsurancePolicy>()
            .HasOne(p => p.Customer)
            .WithMany()
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);


        // Agent - InsurancePolicy
        modelBuilder.Entity<InsurancePolicy>()
            .HasOne(p => p.Agent)
            .WithMany()
            .HasForeignKey(p => p.AgentId)
            .OnDelete(DeleteBehavior.Restrict);


        // InsuranceType - InsurancePolicy
        modelBuilder.Entity<InsurancePolicy>()
            .HasOne(p => p.InsuranceType)
            .WithMany()
            .HasForeignKey(p => p.InsuranceTypeId)
            .OnDelete(DeleteBehavior.Restrict);


        // InsurancePolicy - Claim
        //modelBuilder.Entity<Claim>()
        //    .HasOne(c => c.InsurancePolicy)
        //    .WithMany()
        //    .HasForeignKey(c => c.InsurancePolicyId)
        //    .OnDelete(DeleteBehavior.Restrict);
    }
}