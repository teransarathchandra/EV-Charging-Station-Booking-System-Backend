using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Reject;

public sealed record RejectBookingCommand(ObjectId BookingId) : ICommand;