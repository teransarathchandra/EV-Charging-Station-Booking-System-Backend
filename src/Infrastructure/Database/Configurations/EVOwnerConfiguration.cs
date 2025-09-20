using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

internal sealed class EVOwnerConfiguration : IEntityTypeConfiguration<EVOwner>
{
    public void Configure(EntityTypeBuilder<EVOwner> builder)
    {
        builder.HasKey(evo => evo.Id);

        builder.Property(evo => evo.NIC)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(evo => evo.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(evo => evo.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(evo => evo.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(evo => evo.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(evo => evo.PasswordHash)
            .IsRequired();

        builder.Property(evo => evo.UserRoleId)
            .IsRequired();

        builder.Property(evo => evo.IsActive)
            .IsRequired();

        builder.Property(evo => evo.CreatedDate)
            .IsRequired();

        // Create unique indexes
        builder.HasIndex(evo => evo.NIC)
            .IsUnique();

        builder.HasIndex(evo => evo.Email)
            .IsUnique();

        // Configure relationship with UserRole
        builder.HasOne<Domain.UserRoles.UserRole>()
            .WithMany()
            .HasForeignKey(evo => evo.UserRoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}