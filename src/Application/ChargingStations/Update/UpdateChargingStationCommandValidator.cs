/*
 * -----------------------------------------------------------
 * File:     UpdateChargingStationCommandValidator.cs
 * Purpose:  Validates commands for updating charging station information.
 * Author:   Yethmi Gamage
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.ChargingStations.Update;

// Validates the UpdateChargingStationCommand to ensure its data is correct before processing

internal sealed class UpdateChargingStationCommandValidator : AbstractValidator<UpdateChargingStationCommand>
{
    public UpdateChargingStationCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(x => x.TotalSlots)
            .GreaterThan(0)
            .LessThanOrEqualTo(50);
    }
}
