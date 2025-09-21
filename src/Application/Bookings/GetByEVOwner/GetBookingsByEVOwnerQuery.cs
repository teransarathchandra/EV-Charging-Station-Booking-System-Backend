using Application.Abstractions.Messaging;
using Domain.Bookings;
using MongoDB.Bson;

namespace Application.Bookings.GetByEVOwner;

public sealed record GetBookingsByEVOwnerQuery(ObjectId EVOwnerId) : IQuery<IReadOnlyList<Booking>>;