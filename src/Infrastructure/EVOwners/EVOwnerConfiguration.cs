using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EVOwners;

internal sealed class EVOwnerConfiguration : IEntityTypeConfiguration<EVOwner>
{
    public void Configure(EntityTypeBuilder<EVOwner> builder)
    {
        builder.HasKey(e => e.NIC);

        builder.HasIndex(e => e.Email).IsUnique();
    }
}