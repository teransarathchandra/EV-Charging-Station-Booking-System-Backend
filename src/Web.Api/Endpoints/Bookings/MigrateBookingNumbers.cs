/*
 * -----------------------------------------------------------
 * File:     MigrateBookingNumbers.cs
 * Purpose:  One-time migration endpoint to generate booking numbers for existing bookings.
 * Author:   Teran Sarathchandra
 * Date:     18-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Domain.Bookings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.Api.Endpoints.Bookings;

/// <summary>
/// Migration endpoint to generate booking numbers for existing bookings that have null BookingNumber.
/// This is a one-time operation to fix existing data after the booking number generation was added to the constructor.
/// </summary>
internal sealed class MigrateBookingNumbers : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("bookings/migrate-booking-numbers", async (
            [FromServices] IApplicationDbContext context,
            CancellationToken cancellationToken) =>
        {
            // Find all bookings with null or empty booking numbers
            List<Booking> bookingsToUpdate = await context.Bookings
                .Where(b => b.BookingNumber == null || b.BookingNumber == string.Empty)
                .ToListAsync(cancellationToken);

            if (bookingsToUpdate.Count == 0)
            {
                return Results.Ok(new
                {
                    Message = "No bookings found with missing booking numbers.",
                    UpdatedCount = 0
                });
            }

            // Generate booking numbers for each booking
            foreach (Booking booking in bookingsToUpdate)
            {
                // Use the EffectiveBookingNumber which triggers GenerateBookingNumber() and sets BookingNumber
                _ = booking.EffectiveBookingNumber;
            }

            // Save changes
            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(new
            {
                Message = "Successfully generated booking numbers for existing bookings.",
                UpdatedCount = bookingsToUpdate.Count,
                BookingNumbers = bookingsToUpdate.Select(b => new
                {
                    BookingId = b.Id.ToString(),
                    b.BookingNumber,
                    b.EVOwnerNIC,
                    b.ReservationDateTime
                }).ToList()
            });
        })
        .WithTags(Tags.Bookings)
        .WithName("MigrateBookingNumbers")
        .WithDescription("One-time migration to generate booking numbers for existing bookings with null BookingNumber")
        .Produces(200)
        .Produces(500);
    }
}
