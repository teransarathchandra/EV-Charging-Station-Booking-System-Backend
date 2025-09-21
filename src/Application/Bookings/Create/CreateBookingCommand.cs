using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Create;

public sealed record CreateBookingCommand(
    ObjectId EVOwnerId,
    ObjectId ChargingStationId,
    DateTime ReservationDateTime)
    : ICommand<ObjectId>;