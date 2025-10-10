using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

// Configures the entity type settings for the EVOwner class in Entity Framework Core.

internal sealed class EVOwnerConfiguration : IEntityTypeConfiguration<EVOwner>
{
    public void Configure(EntityTypeBuilder<EVOwner> builder)
    {
        builder.HasKey(evo => evo.NIC);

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
            .HasMaxLength(20);

        builder.Property(evo => evo.PasswordHash);

        builder.Property(evo => evo.IsActive)
            .IsRequired();

        builder.Property(evo => evo.CreatedDate)
            .IsRequired();

        // Configure ExternalLogins as a document collection in MongoDB
        builder.OwnsMany(evo => evo.ExternalLogins, externalLogin =>
        {
            externalLogin.Property(el => el.Provider)
                .IsRequired()
                .HasMaxLength(50);

            externalLogin.Property(el => el.ProviderUserId)
                .IsRequired()
                .HasMaxLength(255);

            externalLogin.Property(el => el.Email)
                .IsRequired()
                .HasMaxLength(255);

            externalLogin.Property(el => el.PictureUrl)
                .HasMaxLength(500);

            externalLogin.Property(el => el.GivenName)
                .HasMaxLength(100);

            externalLogin.Property(el => el.FamilyName)
                .HasMaxLength(100);

            externalLogin.Property(el => el.IsEmailVerified)
                .IsRequired();

            externalLogin.Property(el => el.LinkedAtUtc)
                .IsRequired();
        });

        // Create indexes for efficient queries
        builder.HasIndex(evo => evo.Email)
            .IsUnique();

        // Note: For MongoDB, external login indexes should be created manually or via migration scripts
        // Example indexes to create in MongoDB:
        // db.EVOwners.createIndex({"ExternalLogins.Provider": 1, "ExternalLogins.ProviderUserId": 1}, {unique: true})
    }
}