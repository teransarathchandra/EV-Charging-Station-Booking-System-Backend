using Application.Abstractions.Messaging;

namespace Application.Maps.GetPlaces;

public sealed record GetPlacesQuery(string Input) : IQuery<string>;
