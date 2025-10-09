using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using SharedKernel;

namespace Application.Maps.GetPlaceDetails;

internal sealed class GetPlaceDetailsQueryHandler(IGooglePlacesService googlePlacesService)
    : IQueryHandler<GetPlaceDetailsQuery, PlaceDetailsResponse>
{
    public async Task<Result<PlaceDetailsResponse>> Handle(GetPlaceDetailsQuery query, CancellationToken cancellationToken)
    {
        Result<PlaceDetailsResponse> result = await googlePlacesService.GetPlaceDetailsByIdAsync(query.PlaceId);
        return result;
    }
}
