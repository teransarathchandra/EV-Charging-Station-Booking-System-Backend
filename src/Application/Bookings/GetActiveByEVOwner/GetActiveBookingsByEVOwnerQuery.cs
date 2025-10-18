/*
 * -----------------------------------------------------------
 * File:     GetActiveBookingsByEVOwnerQuery.cs
 * Purpose:  Query for retrieving active bookings by EV owner.
 * Author:   Teran Sarathchandra
 * Date:     18-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.Bookings;

namespace Application.Bookings.GetActiveByEVOwner;

// Query to retrieve active bookings for a specific EV owner by NIC
public sealed record GetActiveBookingsByEVOwnerQuery(string EVOwnerNIC) : IQuery<IReadOnlyList<Booking>>;
