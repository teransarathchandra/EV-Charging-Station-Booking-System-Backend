using Application.Abstractions.Messaging;

namespace Application.Maps.GetPlaceDetails;

public sealed record GetPlaceDetailsQuery(string PlaceId) : IQuery<string>;

