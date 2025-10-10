using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Create;

public sealed record CreateBookingCommand(
    string EVOwnerNIC,
    ObjectId ChargingStationId,
    DateTime ReservationDateTime,
    int PhysicalSlot,
    int DurationMinutes)
    : ICommand<ObjectId>;