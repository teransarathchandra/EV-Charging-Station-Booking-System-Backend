using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.GetById;

internal sealed class GetChargingStationByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetChargingStationByIdQuery, ChargingStation>
{
    public async Task<Result<ChargingStation>> Handle(GetChargingStationByIdQuery query, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == query.Id, cancellationToken);

        if (chargingStation is null)
        {
            return Result.Failure<ChargingStation>(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        return chargingStation;
    }
}