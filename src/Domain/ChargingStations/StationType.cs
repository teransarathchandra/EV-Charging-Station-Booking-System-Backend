namespace Domain.ChargingStations;

/// <summary>
/// Represents the different types of charging stations available
/// </summary>
public enum StationType
{
    /// <summary>
    /// Alternating Current charging station (slower charging)
    /// </summary>
    AC = 0,
    
    /// <summary>
    /// Direct Current charging station (faster charging)
    /// </summary>
    DC = 1
}
