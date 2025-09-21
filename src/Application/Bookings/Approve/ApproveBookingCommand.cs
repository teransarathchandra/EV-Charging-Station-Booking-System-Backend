using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Approve;

public sealed record ApproveBookingCommand(ObjectId Id) : ICommand;