using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EVOwners;

internal sealed class EVOwnerConfiguration : IEntityTypeConfiguration<EVOwner>
{
    public void Configure(EntityTypeBuilder<EVOwner> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasIndex(e => e.NIC).IsUnique();
        
        builder.HasIndex(e => e.Email).IsUnique();
    }
}