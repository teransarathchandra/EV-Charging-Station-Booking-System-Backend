using SharedKernel;

namespace Application.Abstractions.Services;

public interface IGooglePlacesService
{
    Task<Result<string>> GetPlacesAsync(string input);
    Task<Result<string>> GetPlaceDetailsByIdAsync(string placeId);
}
