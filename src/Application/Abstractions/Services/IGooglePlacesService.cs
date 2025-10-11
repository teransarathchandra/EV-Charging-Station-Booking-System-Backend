using SharedKernel;

namespace Application.Abstractions.Services;

public interface IGooglePlacesService
{
    Task<Result<PlaceAutocompleteResponse>> GetPlacesAsync(string input);
    Task<Result<PlaceDetailsResponse>> GetPlaceDetailsByIdAsync(string placeId);
    Task<Result<PlaceDetailsResponse>> GetPlaceDetailsFromCoordinatesAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}

public sealed record PlaceAutocompleteResponse
{
    public IReadOnlyList<PlacePrediction> Predictions { get; init; } = [];
}

public sealed record PlacePrediction
{
    public string PlaceId { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
    public string MainText { get; init; } = string.Empty;
    public string SecondaryText { get; init; } = string.Empty;
}

public sealed record PlaceDetailsResponse
{
    public string PlaceId { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string FormattedAddress { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string DetectedCity { get; init; } = string.Empty;
    public PlaceLocation Location { get; init; } = new();
    public List<AddressComponent> AddressComponents { get; init; } = [];
}

public sealed record AddressComponent
{
    public string LongName { get; init; } = string.Empty;
    public string ShortName { get; init; } = string.Empty;
    public List<string> Types { get; init; } = [];
}

public sealed record PlaceLocation
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
