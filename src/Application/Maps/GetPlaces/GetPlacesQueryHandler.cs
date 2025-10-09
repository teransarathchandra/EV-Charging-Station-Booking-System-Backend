using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using SharedKernel;

namespace Application.Maps.GetPlaces;

internal sealed class GetPlacesQueryHandler(IGooglePlacesService googlePlacesService)
    : IQueryHandler<GetPlacesQuery, string>
{
    public async Task<Result<string>> Handle(GetPlacesQuery query, CancellationToken cancellationToken)
    {
        Result<string> result = await googlePlacesService.GetPlacesAsync(query.Input);
        return result;
    }
}

