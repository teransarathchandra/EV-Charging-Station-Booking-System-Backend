using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

// Configures the entity type for ChargingStation in the Entity Framework model

internal sealed class ChargingStationConfiguration : IEntityTypeConfiguration<ChargingStation>
{
    public void Configure(EntityTypeBuilder<ChargingStation> builder)
    {
        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.StationCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(cs => cs.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cs => cs.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(cs => cs.StationType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(cs => cs.TotalSlots)
            .IsRequired();

        builder.Property(cs => cs.AvailableSlots)
            .IsRequired();

        builder.Property(cs => cs.PricePerHour)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(cs => cs.IsActive)
            .IsRequired();

        builder.Property(cs => cs.CreatedDate)
            .IsRequired();

        builder.Property(cs => cs.CreatedBy)
            .IsRequired();

        // Configure Location as owned entity
        builder.OwnsOne(cs => cs.Location, location =>
        {
            location.Property(l => l.Latitude)
                .IsRequired()
                .HasPrecision(10, 8);

            location.Property(l => l.Longitude)
                .IsRequired()
                .HasPrecision(11, 8);
        });

        // Configure OperatingHours as owned collection
        builder.OwnsMany(cs => cs.OperatingHours, operatingHours =>
        {
            operatingHours.Property(oh => oh.DayOfWeek)
                .IsRequired();

            operatingHours.Property(oh => oh.StartTime)
                .IsRequired();

            operatingHours.Property(oh => oh.EndTime)
                .IsRequired();

            operatingHours.Property(oh => oh.IsOpen)
                .IsRequired();
        });
    }
}