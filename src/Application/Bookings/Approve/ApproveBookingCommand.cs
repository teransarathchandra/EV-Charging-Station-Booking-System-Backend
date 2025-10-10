/*
 * -----------------------------------------------------------
 * File:     ApproveBookingCommand.cs
 * Purpose:  Command for approving booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     22-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Bookings.Approve;

public sealed record ApproveBookingCommand(ObjectId Id) : ICommand;
