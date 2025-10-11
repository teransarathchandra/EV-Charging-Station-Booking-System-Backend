using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

// Configures the entity type for Booking in the Entity Framework model

internal sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.BookingNumber)
            .HasMaxLength(10)
            .IsRequired(false);

        builder.Property(b => b.EVOwnerNIC)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(b => b.ChargingStationId)
            .IsRequired();

        builder.Property(b => b.BookingDate)
            .IsRequired();

        builder.Property(b => b.ReservationDateTime)
            .IsRequired();

        builder.Property(b => b.PhysicalSlot)
            .IsRequired(false); // Allow null for backwards compatibility with existing documents

        builder.Property(b => b.EndDateTime)
            .IsRequired(false); // Allow null for backwards compatibility with existing documents

        builder.Property(b => b.DurationMinutes)
            .IsRequired(false); // Allow null for backwards compatibility with existing documents

        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion(
                v => v.ToString(),
                v => ParseBookingStatus(v)
            );

        builder.Property(b => b.QRCode)
            .HasMaxLength(500);

        builder.Property(b => b.CreatedDate)
            .IsRequired();

        builder.Property(b => b.UpdatedDate);

        builder.Property(b => b.CancelledDate);

        builder.Property(b => b.CancelledBy);

        // Indexes for better query performance
        builder.HasIndex(b => b.EVOwnerNIC);
        builder.HasIndex(b => b.ChargingStationId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.ReservationDateTime);
    // Parses a string to its corresponding BookingStatus enumeration value
    }

    private static BookingStatus ParseBookingStatus(string value)
    {
        return value switch
        {
            "Pending" => BookingStatus.Pending,
            "Approved" => BookingStatus.Approved,
            "Cancelled" => BookingStatus.Cancelled, 
            "Completed" => BookingStatus.Completed,
            "InProgress" => BookingStatus.Approved,
            _ => BookingStatus.Pending
        };
    }
}