
using BA.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BA.DAL.Configurations;

public class BranchConfiguration
    : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");

        builder.Property(b => b.BranchName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.IFSCCode)
            .IsRequired()
            .HasMaxLength(11);

        builder.Property(b => b.Address)
            .HasMaxLength(250);

        builder.Property(b => b.Phone)
            .HasMaxLength(15);

        builder.Property(b => b.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        // Unique IFSC code
        builder.HasIndex(b => b.IFSCCode)
            .IsUnique();
    }
}
