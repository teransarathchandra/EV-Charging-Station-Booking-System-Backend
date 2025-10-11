/*
 * -----------------------------------------------------------
 * File:     CancelBookingCommand.cs
 * Purpose:  Command for cancelling booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Cancel;

public sealed record CancelBookingCommand(ObjectId Id, ObjectId? CancelledBy, string CancellationReason) : ICommand;
