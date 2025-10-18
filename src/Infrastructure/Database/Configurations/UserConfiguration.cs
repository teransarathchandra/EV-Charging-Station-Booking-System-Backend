using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

// Configures the entity type for the User class in Entity Framework Core.

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.PasswordHash)
            .IsRequired();

        builder.Property(u => u.UserRoleId)
            .IsRequired();

        builder.Property(u => u.CreatedDate)
            .IsRequired();

        builder.Property(u => u.IsActive)
            .IsRequired();

        builder.Property(u => u.AssignedStationIds);

        builder.OwnsMany(u => u.ExternalLogins, externalLogin =>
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

        builder.HasIndex(u => u.Email)
            .IsUnique();

        // Configures a one-to-many relationship between the current entity and UserRole with a specified foreign key

        builder.HasOne<Domain.UserRoles.UserRole>()
            .WithMany()
            .HasForeignKey(u => u.UserRoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
