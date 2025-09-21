using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;

namespace Application.ChargingStations.Create;

internal sealed class CreateChargingStationCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CreateChargingStationCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(CreateChargingStationCommand command, CancellationToken cancellationToken)
    {
        Location location = new(command.Latitude, command.Longitude);
        
        ChargingStation chargingStation = new(
            command.Name,
            location,
            command.Address,
            command.StationType,
            command.TotalSlots,
            command.CreatedBy);

        context.ChargingStations.Add(chargingStation);

        await context.SaveChangesAsync(cancellationToken);

        return chargingStation.Id;
    }
}