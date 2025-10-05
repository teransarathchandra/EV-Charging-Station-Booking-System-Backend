using Application.Abstractions.Messaging;
using Application.Bookings.GetAll;
using MongoDB.Bson;

namespace Application.Bookings.GetById;

public sealed record GetBookingByIdQuery(ObjectId Id) : IQuery<BookingResponse>;