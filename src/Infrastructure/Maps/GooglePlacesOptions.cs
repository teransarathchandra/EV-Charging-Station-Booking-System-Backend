namespace Infrastructure.Maps;

public sealed class GooglePlacesOptions
{
    public const string SectionName = "GooglePlaces";

    public string BaseUrl { get; init; } = string.Empty;
    public string BaseUrlDetails { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;
    public LocationBias DefaultLocation { get; init; } = new();

    public sealed class LocationBias
    {
        public double Latitude { get; init; } = 6.9271; // Default: Colombo, Sri Lanka
        public double Longitude { get; init; } = 79.8612;
        public double Radius { get; init; } = 50000.0; // 50 km
    }
}