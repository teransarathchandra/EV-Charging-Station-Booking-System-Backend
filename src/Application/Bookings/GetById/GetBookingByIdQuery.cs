/*
 * -----------------------------------------------------------
 * File:     GetBookingByIdQuery.cs
 * Purpose:  Query for retrieving a booking by ID.
 * Author:   Teran Sarathchandra
 * Date:     24-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.GetAll;
using MongoDB.Bson;

namespace Application.Bookings.GetById;

public sealed record GetBookingByIdQuery(ObjectId Id) : IQuery<BookingResponse>;
