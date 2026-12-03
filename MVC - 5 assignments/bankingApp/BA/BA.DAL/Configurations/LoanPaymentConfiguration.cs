
using BA.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BA.DAL.Configurations;

public class LoanPaymentConfiguration
    : IEntityTypeConfiguration<LoanPayment>
{
    public void Configure(EntityTypeBuilder<LoanPayment> builder)
    {
        builder.ToTable("LoanPayments");

        builder.Property(lp => lp.AmountPaid)
            .HasPrecision(18, 2);

        builder.Property(lp => lp.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(lp => lp.Loan)
            .WithMany(l => l.LoanPayments)
            .HasForeignKey(lp => lp.LoanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
