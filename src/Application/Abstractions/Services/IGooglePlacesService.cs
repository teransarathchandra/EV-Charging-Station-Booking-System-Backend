namespace Application.Abstractions.Services;

public interface IGooglePlacesService
{
    Task<string> GetPlacesAsync(string input);
    Task<string> GetPlaceDetailsByIdAsync(string placeId);
}
