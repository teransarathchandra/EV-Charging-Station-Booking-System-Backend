/*
 * -----------------------------------------------------------
 * File:     CreateBookingCommand.cs
 * Purpose:  Command for creating new charging station booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.Bookings;
using MongoDB.Bson;

namespace Application.Bookings.Create;

public sealed record CreateBookingCommand(
    string EVOwnerNIC,
    ObjectId ChargingStationId,
    DateTime ReservationDateTime,
    int PhysicalSlot,
    int DurationMinutes)
    : ICommand<Booking>;
