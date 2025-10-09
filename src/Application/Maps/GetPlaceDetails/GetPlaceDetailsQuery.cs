using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Maps.GetPlaceDetails;

public sealed record GetPlaceDetailsQuery(string PlaceId) : IQuery<PlaceDetailsResponse>;

