/*
 * -----------------------------------------------------------
 * File:     GetNearbyChargingStationsQueryHandler.cs
 * Purpose:  Handles queries for retrieving nearby charging stations based on location.
 * Author:   Yethmi Gamage
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.GetNearby;

// Handles queries to retrieve nearby charging stations from the database.

internal sealed class GetNearbyChargingStationsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetNearbyChargingStationsQuery, IReadOnlyList<ChargingStation>>
{
    // Handles the query to retrieve a list of nearby charging stations asynchronously
    public async Task<Result<IReadOnlyList<ChargingStation>>> Handle(GetNearbyChargingStationsQuery query, CancellationToken cancellationToken)
    {
        // Simple distance calculation (for production, use proper geospatial queries)
        List<ChargingStation> allStations = await context.ChargingStations
            .Where(cs => cs.IsActive)
            .ToListAsync(cancellationToken);

        var nearbyStations = allStations
            .Where(station => CalculateDistance(
                query.Latitude, query.Longitude,
                station.Location.Latitude, station.Location.Longitude) <= query.RadiusKm)
            .OrderBy(station => CalculateDistance(
                query.Latitude, query.Longitude,
                station.Location.Latitude, station.Location.Longitude))
            .ToList();

        return nearbyStations.AsReadOnly();
    // Calculates the distance between two geographic coordinates using latitude and longitude.
    }

    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Haversine formula for calculating distance between two coordinates
        const double earthRadius = 6371; // Earth's radius in kilometers

        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadius * c;
    // Converts an angle from degrees to radians
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
