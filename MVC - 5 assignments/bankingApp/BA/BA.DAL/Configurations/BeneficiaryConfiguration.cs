
using BA.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BA.DAL.Configurations;

public class BeneficiaryConfiguration
    : IEntityTypeConfiguration<Beneficiary>
{
    public void Configure(EntityTypeBuilder<Beneficiary> builder)
    {
        builder.ToTable("Beneficiaries");

        builder.Property(b => b.BeneficiaryName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.AccountNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(b => b.IFSCCode)
            .IsRequired()
            .HasMaxLength(11);

        builder.Property(b => b.BankName)
            .HasMaxLength(100);

        builder.Property(b => b.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(b => b.Customer)
            .WithMany(c => c.Beneficiaries)
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
