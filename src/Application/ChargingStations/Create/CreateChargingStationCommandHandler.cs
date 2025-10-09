using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;

namespace Application.ChargingStations.Create;

internal sealed class CreateChargingStationCommandHandler(
    IApplicationDbContext context,
    IGooglePlacesService googlePlacesService)
    : ICommandHandler<CreateChargingStationCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(CreateChargingStationCommand command, CancellationToken cancellationToken)
    {
        // Detect city from coordinates using Google Places API
        string city = "Unknown City";
        try
        {
            Result<PlaceDetailsResponse> placeDetailsResult = await googlePlacesService.GetPlaceDetailsFromCoordinatesAsync(
                command.Latitude, 
                command.Longitude, 
                cancellationToken);
            
            if (placeDetailsResult.IsSuccess && !string.IsNullOrEmpty(placeDetailsResult.Value.City))
            {
                city = placeDetailsResult.Value.City;
            }
        }
        catch
        {
            // If geocoding fails, we'll use "Unknown City" as fallback
            // This ensures the station creation doesn't fail due to geocoding issues
        }

        Location location = new(command.Latitude, command.Longitude, city);
        
        ChargingStation chargingStation = new(
            command.Name,
            location,
            command.StationType,
            command.TotalSlots,
            command.CreatedBy);

        context.ChargingStations.Add(chargingStation);

        await context.SaveChangesAsync(cancellationToken);

        return chargingStation.Id;
    }
}