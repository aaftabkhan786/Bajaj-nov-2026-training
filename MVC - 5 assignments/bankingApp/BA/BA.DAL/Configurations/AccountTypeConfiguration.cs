
using BA.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BA.DAL.Configurations;

public class AccountTypeConfiguration
    : IEntityTypeConfiguration<AccountType>
{
    public void Configure(EntityTypeBuilder<AccountType> builder)
    {
        builder.ToTable("AccountTypes");

        builder.Property(a => a.TypeName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.MinimumBalance)
            .HasPrecision(18, 2);

        builder.Property(a => a.Description)
            .HasMaxLength(250);

        builder.Property(a => a.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(a => a.TypeName)
            .IsUnique();
    }
}
