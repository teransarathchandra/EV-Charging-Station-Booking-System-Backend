using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using SharedKernel;

namespace Application.Maps.GetPlaceDetails;

internal sealed class GetPlaceDetailsQueryHandler(IGooglePlacesService googlePlacesService)
    : IQueryHandler<GetPlaceDetailsQuery, string>
{
    public async Task<Result<string>> Handle(GetPlaceDetailsQuery query, CancellationToken cancellationToken)
    {
        string? response = await googlePlacesService.GetPlaceDetailsByIdAsync(query.PlaceId);
        return Result.Success(response);
    }
}
