using Domain.UserRoles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

internal sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(ur => ur.Id);

        builder.Property(ur => ur.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ur => ur.Description)
            .HasMaxLength(255);

        builder.Property(ur => ur.IsActive)
            .IsRequired();

        builder.Property(ur => ur.CreatedDate)
            .IsRequired();

        // Create unique index on Name
        builder.HasIndex(ur => ur.Name)
            .IsUnique();
    }
}