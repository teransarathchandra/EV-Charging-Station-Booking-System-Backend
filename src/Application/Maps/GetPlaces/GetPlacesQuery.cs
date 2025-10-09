using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Maps.GetPlaces;

public sealed record GetPlacesQuery(string Input) : IQuery<PlaceAutocompleteResponse>;
