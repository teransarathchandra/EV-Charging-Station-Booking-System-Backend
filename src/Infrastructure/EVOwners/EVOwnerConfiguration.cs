using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EVOwners;

// Configures the entity type mapping for the EVOwner class in Entity Framework Core

internal sealed class EVOwnerConfiguration : IEntityTypeConfiguration<EVOwner>
{
    public void Configure(EntityTypeBuilder<EVOwner> builder)
    {
        builder.HasKey(e => e.NIC);

        builder.HasIndex(e => e.Email).IsUnique();
    }
}