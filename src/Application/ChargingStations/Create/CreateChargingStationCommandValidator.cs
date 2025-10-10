/*
 * -----------------------------------------------------------
 * File:     CreateChargingStationCommandValidator.cs
 * Purpose:  Validates commands for creating new charging stations.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.ChargingStations.Create;

// Validates CreateChargingStationCommand instances to ensure they meet required criteria before processing

internal sealed class CreateChargingStationCommandValidator : AbstractValidator<CreateChargingStationCommand>
{
    public CreateChargingStationCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.TotalSlots)
            .GreaterThan(0)
            .LessThanOrEqualTo(50);

        RuleFor(x => x.PricePerHour)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10000);
    }
}
