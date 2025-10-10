/*
 * -----------------------------------------------------------
 * File:     GetBookingsByEVOwnerQuery.cs
 * Purpose:  Query for retrieving bookings by EV owner.
 * Author:   Teran Sarathchandra
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.Bookings;

namespace Application.Bookings.GetByEVOwner;

public sealed record GetBookingsByEVOwnerQuery(string EVOwnerNIC) : IQuery<IReadOnlyList<Booking>>;
