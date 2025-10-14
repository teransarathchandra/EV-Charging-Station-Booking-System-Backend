using Application.Abstractions.Messaging;

namespace Application.EVOwners.GetMyBookings;

public sealed record GetMyBookingsQuery(string NIC) : IQuery<IReadOnlyList<MyBookingResponse>>;
