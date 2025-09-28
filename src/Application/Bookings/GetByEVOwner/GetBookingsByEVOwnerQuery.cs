using Application.Abstractions.Messaging;
using Domain.Bookings;

namespace Application.Bookings.GetByEVOwner;

public sealed record GetBookingsByEVOwnerQuery(string EVOwnerNIC) : IQuery<IReadOnlyList<Booking>>;
