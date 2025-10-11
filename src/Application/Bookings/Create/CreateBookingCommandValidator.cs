/*
 * -----------------------------------------------------------
 * File:     CreateBookingCommandValidator.cs
 * Purpose:  Validates commands for creating new charging station booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.Bookings.Create;

// Validates the CreateBookingCommand to ensure it meets all required criteria before processing

internal sealed class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.EVOwnerNIC)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.ChargingStationId)
            .NotEmpty();

        RuleFor(x => x.PhysicalSlot)
            .GreaterThan(0)
            .LessThanOrEqualTo(50);

        RuleFor(x => x.DurationMinutes)
            .GreaterThanOrEqualTo(15)
            .LessThanOrEqualTo(480); // Max 8 hours

        RuleFor(x => x.ReservationDateTime)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow)
            .Must(BeWithinSevenDays)
            .WithMessage("Reservation date must be within 7 days from now");
    // Checks if the reservation date is within seven days from the current date
    }

    private static bool BeWithinSevenDays(DateTime reservationDateTime)
    {
        return reservationDateTime <= DateTime.UtcNow.AddDays(7);
    }
}
