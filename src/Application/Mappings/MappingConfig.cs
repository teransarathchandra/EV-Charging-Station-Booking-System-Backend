using Application.Bookings.GetAll;
using Application.ChargingStations.GetAll;
using Application.UserRoles.GetAll;
using Application.Todos.Get;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.Todos;
using Domain.UserRoles;
using Mapster;

namespace Application.Mappings;

public static class MappingConfig
{
    public static void Configure()
    {
        ConfigureUserRoleMappings();
        ConfigureChargingStationMappings();
        ConfigureBookingMappings();
        ConfigureTodoMappings();
    }

    private static void ConfigureUserRoleMappings()
    {
        TypeAdapterConfig<UserRole, UserRoleResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id.ToString())
            .Map(dest => dest.Name, src => src.Name);
    }

    private static void ConfigureChargingStationMappings()
    {
        TypeAdapterConfig<ChargingStation, ChargingStationResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id.ToString())
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Location, src => new LocationResponse
            {
                Address = src.Address,
                City = src.Location.City,
                Latitude = src.Location.Latitude,
                Longitude = src.Location.Longitude
            })
            .Map(dest => dest.Type, src => src.StationType.ToString().ToUpperInvariant())
            .Map(dest => dest.TotalSlots, src => src.TotalSlots)
            .Map(dest => dest.AvailableSlots, src => src.AvailableSlots)
            .Map(dest => dest.PricePerHour, src => src.PricePerHour)
            .Map(dest => dest.Status, src => src.IsActive ? "active" : "inactive")
            .Map(dest => dest.OperatorId, src => src.CreatedBy.ToString())
            .Map(dest => dest.CreatedAt, src => src.CreatedDate)
            .Map(dest => dest.UpdatedAt, src => src.CreatedDate)
            .Map(dest => dest.Schedule, src => GenerateDefaultSchedule());
    }

    private static List<DailyScheduleResponse> GenerateDefaultSchedule()
    {
        string[] weekdays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

        return weekdays.Select(day => new DailyScheduleResponse
        {
            DayOfWeek = day,
            TimeSlots =
            [
                new() { StartTime = "09:00", EndTime = "12:00" },
                new() { StartTime = "13:00", EndTime = "17:00" },
                new() { StartTime = "18:00", EndTime = "21:00" }
            ]
        }).ToList();
    }

    private static void ConfigureBookingMappings()
    {
        TypeAdapterConfig<Booking, BookingResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id.ToString())
            .Map(dest => dest.BookingNumber, src => src.EffectiveBookingNumber)
            .Map(dest => dest.EVOwnerNIC, src => src.EVOwnerNIC)
            .Map(dest => dest.ChargingStationId, src => src.ChargingStationId.ToString())
            .Map(dest => dest.BookingDate, src => src.BookingDate)
            .Map(dest => dest.ReservationDateTime, src => src.ReservationDateTime)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.QRCode, src => src.QRCode)
            .Map(dest => dest.CreatedDate, src => src.CreatedDate)
            .Map(dest => dest.UpdatedDate, src => src.UpdatedDate)
            .Map(dest => dest.CancelledDate, src => src.CancelledDate)
            .Map(dest => dest.CancelledBy, src => src.CancelledBy != null ? src.CancelledBy.ToString() : null)
            .Map(dest => dest.CancellationReason, src => src.CancellationReason)
            .Map(dest => dest.CanBeModified, src => src.CanBeModified());
    }

    private static void ConfigureTodoMappings()
    {
        TypeAdapterConfig<TodoItem, TodoResponse>
            .NewConfig()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.UserId, src => src.UserId)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.IsCompleted, src => src.IsCompleted)
            .Map(dest => dest.DueDate, src => src.DueDate)
            .Map(dest => dest.Labels, src => src.Labels)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.CompletedAt, src => src.CompletedAt);
    }
}