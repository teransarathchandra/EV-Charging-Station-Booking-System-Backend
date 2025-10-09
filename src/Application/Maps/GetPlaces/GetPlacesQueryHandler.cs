using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using SharedKernel;

namespace Application.Maps.GetPlaces;

internal sealed class GetPlacesQueryHandler(IGooglePlacesService googlePlacesService)
    : IQueryHandler<GetPlacesQuery, PlaceAutocompleteResponse>
{
    public async Task<Result<PlaceAutocompleteResponse>> Handle(GetPlacesQuery query, CancellationToken cancellationToken)
    {
        Result<PlaceAutocompleteResponse> result = await googlePlacesService.GetPlacesAsync(query.Input);
        return result;
    }
}

