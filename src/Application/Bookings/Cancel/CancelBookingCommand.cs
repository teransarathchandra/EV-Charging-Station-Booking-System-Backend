using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Cancel;

public sealed record CancelBookingCommand(ObjectId Id, ObjectId? CancelledBy, string CancellationReason) : ICommand;