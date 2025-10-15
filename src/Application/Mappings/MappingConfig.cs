using Application.Bookings.GetAll;
using Application.ChargingStations.GetAll;
using Application.UserRoles.GetAll;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.UserRoles;
using Mapster;
using System.Globalization;

namespace Application.Mappings;

// Configures the application's object-to-object mapping settings.

public static class MappingConfig
{
    public static void Configure()
    {
        ConfigureUserRoleMappings();
        ConfigureChargingStationMappings();
        ConfigureBookingMappings();
    // Configures the mappings between users and roles in the application
    }

    private static void ConfigureUserRoleMappings()
    {
        // Configures mapping from UserRole to UserRoleResponse using TypeAdapterConfig.
        TypeAdapterConfig<UserRole, UserRoleResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id.ToString())
            .Map(dest => dest.Name, src => src.Name);
    // Configures the mappings for charging station entities in the application
    }

    private static void ConfigureChargingStationMappings()
    {
        // Configures a mapping from ChargingStation to ChargingStationResponse using TypeAdapterConfig.
        TypeAdapterConfig<ChargingStation, ChargingStationResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id.ToString())
            // Maps the Name property from source to destination object.
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Location, src => new LocationResponse
            // Maps source properties to a destination object, including location details and station type in uppercase.
            {
                Address = src.Address,
                City = string.IsNullOrWhiteSpace(src.Location.City) ? src.Address : src.Location.City,
                Latitude = src.Location.Latitude,
                Longitude = src.Location.Longitude
            })
            .Map(dest => dest.Type, src => src.StationType.ToString().ToUpperInvariant())
            .Map(dest => dest.TotalSlots, src => src.TotalSlots)
            // Maps the AvailableSlots property from the source object to the destination object.
            .Map(dest => dest.AvailableSlots, src => src.AvailableSlots)
            .Map(dest => dest.PricePerHour, src => src.PricePerHour)
            // Maps the source's IsActive boolean to a corresponding status string in the destination.
            .Map(dest => dest.Status, src => src.IsActive ? "active" : "inactive")
            .Map(dest => dest.OperatorId, src => src.CreatedBy.ToString())
            // Maps the source's CreatedDate property to the destination's CreatedAt property.
            .Map(dest => dest.CreatedAt, src => src.CreatedDate)
            .Map(dest => dest.UpdatedAt, src => src.CreatedDate)
            .Map(dest => dest.OperatingHours, src => src.OperatingHours
                .GroupBy(oh => oh.DayOfWeek)
                .Select(g => g.Last())
                .OrderBy(oh => oh.DayOfWeek)
                .Select(oh => new OperatingHoursResponse
                {
                    DayOfWeek = oh.DayOfWeek.ToString(),
                    StartTime = oh.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    EndTime = oh.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    IsOpen = oh.IsOpen
                })
                .ToList());
    // Configures the mappings related to booking entities and DTOs
    }

    private static void ConfigureBookingMappings()
    {
        // Configures a mapping from Booking to BookingResponse using TypeAdapterConfig.
        TypeAdapterConfig<Booking, BookingResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id.ToString())
            // Maps the EffectiveBookingNumber from the source object to the BookingNumber property of the destination object
            .Map(dest => dest.BookingNumber, src => src.EffectiveBookingNumber)
            .Map(dest => dest.EVOwnerNIC, src => src.EVOwnerNIC)
            // Maps the ChargingStationId from source to destination as a string.
            .Map(dest => dest.ChargingStationId, src => src.ChargingStationId.ToString())
            .Map(dest => dest.BookingDate, src => src.BookingDate)
            // Maps the ReservationDateTime property from source to destination object
            .Map(dest => dest.ReservationDateTime, src => src.ReservationDateTime)
            .Map(dest => dest.Status, src => src.Status)
            // Maps the QRCode property from the source object to the destination object during object transformation.
            .Map(dest => dest.QRCode, src => src.QRCode)
            .Map(dest => dest.CreatedDate, src => src.CreatedDate)
            // Maps the source's UpdatedDate property to the destination's UpdatedDate property during object transformation
            .Map(dest => dest.UpdatedDate, src => src.UpdatedDate)
            .Map(dest => dest.CancelledDate, src => src.CancelledDate)
            // Maps the CancelledBy property to its string representation if not null, otherwise null
            .Map(dest => dest.CancelledBy, src => src.CancelledBy != null ? src.CancelledBy.ToString() : null)
            .Map(dest => dest.CancellationReason, src => src.CancellationReason)
            .Map(dest => dest.CanBeModified, src => src.CanBeModified());
    }
}
