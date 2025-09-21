using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.GetAll;

internal sealed class GetAllChargingStationsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllChargingStationsQuery, IReadOnlyList<ChargingStation>>
{
    public async Task<Result<IReadOnlyList<ChargingStation>>> Handle(GetAllChargingStationsQuery query, CancellationToken cancellationToken)
    {
        List<ChargingStation> chargingStations = await context.ChargingStations
            .Where(cs => cs.IsActive)
            .OrderBy(cs => cs.Name)
            .ToListAsync(cancellationToken);

        return chargingStations.AsReadOnly();
    }
}