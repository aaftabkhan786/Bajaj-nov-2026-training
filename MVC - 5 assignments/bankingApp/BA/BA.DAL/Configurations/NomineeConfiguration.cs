
using BA.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BA.DAL.Configurations;

public class NomineeConfiguration
    : IEntityTypeConfiguration<Nominee>
{
    public void Configure(EntityTypeBuilder<Nominee> builder)
    {
        builder.ToTable("Nominees");

        builder.Property(n => n.NomineeName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(n => n.Relationship)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(n => n.Phone)
            .HasMaxLength(15);

        builder.Property(n => n.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(n => n.Account)
            .WithMany(a => a.Nominees)
            .HasForeignKey(n => n.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
