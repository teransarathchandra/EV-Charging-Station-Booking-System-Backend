using Application.Abstractions.Messaging;
using Domain.Bookings;
using MongoDB.Bson;

namespace Application.Bookings.GetById;

public sealed record GetBookingByIdQuery(ObjectId Id) : IQuery<Booking>;