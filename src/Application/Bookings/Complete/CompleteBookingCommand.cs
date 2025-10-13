/*
 * -----------------------------------------------------------
 * File:     CompleteBookingCommand.cs
 * Purpose:  Command for completing booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Complete;

public sealed record CompleteBookingCommand(ObjectId Id) : ICommand;
