/*
 * -----------------------------------------------------------
 * File:     ChargingStationResponse.cs
 * Purpose:  Response DTO for charging station with string-based ObjectIds.
 * Author:   Yethmi Gamage
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Domain.ChargingStations;

namespace Web.Api.Endpoints.ChargingStations;

public sealed class ChargingStationResponse
{
    public string Id { get; set; } = string.Empty;
    public string StationCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Location Location { get; set; } = new();
    public string Address { get; set; } = string.Empty;
    public StationType StationType { get; set; }
    public int TotalSlots { get; set; }
    public int AvailableSlots { get; set; }
    public int PricePerHour { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public List<OperatingHours> OperatingHours { get; set; } = new();

    public static ChargingStationResponse FromDomain(ChargingStation chargingStation)
    {
        return new ChargingStationResponse
        {
            Id = chargingStation.Id.ToString(),
            StationCode = chargingStation.StationCode,
            Name = chargingStation.Name,
            Location = chargingStation.Location,
            Address = chargingStation.Address,
            StationType = chargingStation.StationType,
            TotalSlots = chargingStation.TotalSlots,
            AvailableSlots = chargingStation.AvailableSlots,
            PricePerHour = chargingStation.PricePerHour,
            IsActive = chargingStation.IsActive,
            CreatedDate = chargingStation.CreatedDate,
            CreatedBy = chargingStation.CreatedBy.ToString(),
            OperatingHours = chargingStation.OperatingHours
        };
    }
}

