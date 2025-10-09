using SharedKernel;

namespace Infrastructure.Maps;

public static class GooglePlacesErrors
{
    public static readonly Error InvalidInput = new(
        "GooglePlaces.InvalidInput",
        "Input cannot be null or empty",
        ErrorType.Validation);

    public static readonly Error InputTooLong = new(
        "GooglePlaces.InputTooLong",
        "Input exceeds maximum length of 100 characters",
        ErrorType.Validation);

    public static readonly Error InvalidPlaceId = new(
        "GooglePlaces.InvalidPlaceId",
        "Place ID cannot be null or empty",
        ErrorType.Validation);

    public static readonly Error ServiceUnavailable = Error.Failure(
        "GooglePlaces.ServiceUnavailable", 
        "Google Places service is currently unavailable");

    public static readonly Error ApiKeyInvalid = Error.Failure(
        "GooglePlaces.ApiKeyInvalid",
        "Google Places API key is invalid or expired");

    public static readonly Error ConfigurationMissing = Error.Failure(
        "GooglePlaces.ConfigurationMissing",
        "Google Places configuration is missing or invalid");

    public static readonly Error RequestFailed = Error.Failure(
        "GooglePlaces.RequestFailed",
        "Google Places API request failed");
}