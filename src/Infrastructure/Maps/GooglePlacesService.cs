using System.Net;
using Microsoft.Extensions.Options;
using Application.Abstractions.Services;
using System.Text.Json;
using System.Text;
using SharedKernel;

namespace Infrastructure.Maps;

internal sealed class GooglePlacesService(
    HttpClient httpClient, 
    IOptions<GooglePlacesOptions> placesOptions) : IGooglePlacesService
{
    private readonly GooglePlacesOptions _options = placesOptions.Value;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static class FieldMasks
    {
        public const string AutocompleteFields = 
            "suggestions.placePrediction.placeId," +
            "suggestions.placePrediction.text," +
            "suggestions.placePrediction.structuredFormat";
            
        public const string PlaceDetailsFields = 
            "displayName,formattedAddress,location,addressComponents";
    }

    public async Task<Result<PlaceAutocompleteResponse>> GetPlacesAsync(string input)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(input))
        {
            return Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.InvalidInput);
        }

        if (input.Length > 100)
        {
            return Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.InputTooLong);
        }

        // Configuration validation
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.ConfigurationMissing);
        }

        try
        {
            object requestBody = new
            {
                input,
                locationBias = new
                {
                    circle = new
                    {
                        center = new 
                        { 
                            latitude = _options.DefaultLocation.Latitude, 
                            longitude = _options.DefaultLocation.Longitude 
                        },
                        radius = _options.DefaultLocation.Radius
                    }
                },
                // Add country restriction to Sri Lanka using includedRegionCodes
                includedRegionCodes = new[] { "LK" }, // ISO 3166-1 Alpha-2 country code for Sri Lanka
                // Specify language preference
                languageCode = "en"
            };

            string json = JsonSerializer.Serialize(requestBody);
            using StringContent content = new(json, Encoding.UTF8, "application/json");

            using HttpRequestMessage request = new(HttpMethod.Post, _options.BaseUrl);
            request.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            request.Headers.Add("X-Goog-FieldMask", FieldMasks.AutocompleteFields);
            request.Content = content;

            HttpResponseMessage response = await httpClient.SendAsync(request);
            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode == HttpStatusCode.Unauthorized 
                    ? Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.ApiKeyInvalid)
                    : Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.RequestFailed);
            }

            // Parse the JSON response
            GoogleAutocompleteResponse? googleResponse = JsonSerializer.Deserialize<GoogleAutocompleteResponse>(result, JsonOptions);
            
            if (googleResponse?.Suggestions == null)
            {
                return Result.Success(new PlaceAutocompleteResponse { Predictions = [] });
            }

            var predictions = googleResponse.Suggestions
                .Where(s => s.PlacePrediction != null)
                .Select(s => new PlacePrediction
                {
                    PlaceId = s.PlacePrediction!.PlaceId ?? string.Empty,
                    Text = s.PlacePrediction.Text?.Text ?? string.Empty,
                    MainText = s.PlacePrediction.StructuredFormat?.MainText?.Text ?? string.Empty,
                    SecondaryText = s.PlacePrediction.StructuredFormat?.SecondaryText?.Text ?? string.Empty
                })
                .ToList();

            return Result.Success(new PlaceAutocompleteResponse { Predictions = predictions });
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (HttpRequestException)
        {
            return Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (Exception)
        {
            return Result.Failure<PlaceAutocompleteResponse>(GooglePlacesErrors.RequestFailed);
        }
    }

    public async Task<Result<PlaceDetailsResponse>> GetPlaceDetailsByIdAsync(string placeId)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(placeId))
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.InvalidPlaceId);
        }

        // Configuration validation
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ConfigurationMissing);
        }

        try
        {
            string url = $"{_options.BaseUrlDetails}/{placeId}";

            using HttpRequestMessage request = new(HttpMethod.Get, url);
            request.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            request.Headers.Add("X-Goog-FieldMask", FieldMasks.PlaceDetailsFields);

            HttpResponseMessage response = await httpClient.SendAsync(request);
            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode == HttpStatusCode.Unauthorized 
                    ? Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ApiKeyInvalid)
                    : Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.RequestFailed);
            }

            // Parse the JSON response
            GooglePlaceDetailsResponse? googleResponse = JsonSerializer.Deserialize<GooglePlaceDetailsResponse>(result, JsonOptions);
            
            if (googleResponse is null)
            {
                return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.RequestFailed);
            }

            PlaceDetailsResponse placeDetails = new()
            {
                PlaceId = placeId,
                DisplayName = googleResponse.DisplayName?.Text ?? string.Empty,
                FormattedAddress = googleResponse.FormattedAddress ?? string.Empty,
                City = ExtractCityFromAddressComponents(googleResponse.AddressComponents ?? []) 
                       ?? googleResponse.DisplayName?.Text ?? "Unknown City",
                DetectedCity = ExtractCityFromAddressComponents(googleResponse.AddressComponents ?? []) 
                              ?? googleResponse.DisplayName?.Text ?? "Unknown City",
                Location = new PlaceLocation
                {
                    Latitude = googleResponse.Location?.Latitude ?? 0,
                    Longitude = googleResponse.Location?.Longitude ?? 0
                },
                AddressComponents = googleResponse.AddressComponents?.Select(ac => new AddressComponent
                {
                    LongName = ac.LongName ?? string.Empty,
                    ShortName = ac.ShortName ?? string.Empty,
                    Types = ac.Types ?? []
                }).ToList() ?? []
            };

            return Result.Success(placeDetails);
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (HttpRequestException)
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (Exception)
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.RequestFailed);
        }
    }

    public async Task<Result<PlaceDetailsResponse>> GetPlaceDetailsFromCoordinatesAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        // Configuration validation
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ConfigurationMissing);
        }

        try
        {
            // Use Google Geocoding API to get place details from coordinates
            string geocodingUrl = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={latitude},{longitude}&key={_options.ApiKey}";

            using HttpRequestMessage request = new(HttpMethod.Get, geocodingUrl);
            HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
            string result = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode == HttpStatusCode.Unauthorized 
                    ? Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ApiKeyInvalid)
                    : Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.RequestFailed);
            }

            // Parse the geocoding response
            GeocodingResponse? geocodingResponse = JsonSerializer.Deserialize<GeocodingResponse>(result, JsonOptions);
            
            if (geocodingResponse?.Results == null || !geocodingResponse.Results.Any())
            {
                return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.RequestFailed);
            }

            // Get the first result
            GeocodingResult firstResult = geocodingResponse.Results[0];

            PlaceDetailsResponse placeDetails = new()
            {
                PlaceId = firstResult.PlaceId ?? string.Empty,
                DisplayName = ExtractCityFromAddressComponents(firstResult.AddressComponents ?? new List<AddressComponentData>()) ?? "Unknown Location",
                FormattedAddress = firstResult.FormattedAddress ?? string.Empty,
                City = ExtractCityFromAddressComponents(firstResult.AddressComponents ?? new List<AddressComponentData>()) ?? "Unknown City",
                DetectedCity = ExtractCityFromAddressComponents(firstResult.AddressComponents ?? new List<AddressComponentData>()) ?? "Unknown City",
                Location = new PlaceLocation
                {
                    Latitude = latitude,
                    Longitude = longitude
                },
                AddressComponents = firstResult.AddressComponents?.Select(ac => new AddressComponent
                {
                    LongName = ac.LongName ?? string.Empty,
                    ShortName = ac.ShortName ?? string.Empty,
                    Types = ac.Types ?? new List<string>()
                }).ToList() ?? new List<AddressComponent>()
            };

            return Result.Success(placeDetails);
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (HttpRequestException)
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (Exception)
        {
            return Result.Failure<PlaceDetailsResponse>(GooglePlacesErrors.RequestFailed);
        }
    }

    private static readonly string[] LocalityTypes = { "locality" };
    private static readonly string[] AdminLevel2Types = { "administrative_area_level_2" };
    private static readonly string[] SublocalityTypes = { "sublocality", "sublocality_level_1" };
    private static readonly string[] AdminLevel1Types = { "administrative_area_level_1" };

    private static string? ExtractCityFromAddressComponents(List<AddressComponentData> addressComponents)
    {
        // Look for city in address components with proper priority
        // Priority: locality > administrative_area_level_2 > sublocality
        
        Func<string[], AddressComponentData?> findComponent = types =>
            addressComponents.FirstOrDefault(component => 
                component.Types != null && types.Any(type => component.Types.Contains(type)));

        // Try locality first (most accurate for cities)
        AddressComponentData? cityComponent = findComponent(LocalityTypes);
        if (cityComponent != null && !string.IsNullOrWhiteSpace(cityComponent.LongName))
        {
            return cityComponent.LongName;
        }

        // Try administrative_area_level_2 (like county, but sometimes contains city)
        cityComponent = findComponent(AdminLevel2Types);
        if (cityComponent != null && !string.IsNullOrWhiteSpace(cityComponent.LongName))
        {
            return cityComponent.LongName;
        }

        // Try sublocality as fallback
        cityComponent = findComponent(SublocalityTypes);
        if (cityComponent != null && !string.IsNullOrWhiteSpace(cityComponent.LongName))
        {
            return cityComponent.LongName;
        }

        // Last resort: try administrative_area_level_1 (state/province)
        cityComponent = findComponent(AdminLevel1Types);
        if (cityComponent != null && !string.IsNullOrWhiteSpace(cityComponent.LongName))
        {
            return cityComponent.LongName;
        }

        return null; // Return null when no city found
    }
}

// Internal classes for JSON deserialization
internal sealed class GoogleAutocompleteResponse
{
    public List<Suggestion>? Suggestions { get; set; }
}

internal sealed class Suggestion
{
    public PlacePredictionData? PlacePrediction { get; set; }
}

internal sealed class PlacePredictionData
{
    public string? PlaceId { get; set; }
    public TextData? Text { get; set; }
    public StructuredFormatData? StructuredFormat { get; set; }
}

internal sealed class TextData
{
    public string? Text { get; set; }
}

internal sealed class StructuredFormatData
{
    public TextData? MainText { get; set; }
    public TextData? SecondaryText { get; set; }
}

internal sealed class GooglePlaceDetailsResponse
{
    public TextData? DisplayName { get; set; }
    public string? FormattedAddress { get; set; }
    public LocationData? Location { get; set; }
    public List<AddressComponentData>? AddressComponents { get; set; }
}

internal sealed class AddressComponentData
{
    public string? LongName { get; set; }
    public string? ShortName { get; set; }
    public List<string>? Types { get; set; }
}

internal sealed class LocationData
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

// Geocoding API response classes
internal sealed class GeocodingResponse
{
    public List<GeocodingResult>? Results { get; set; }
}

internal sealed class GeocodingResult
{
    public string? PlaceId { get; set; }
    public string? FormattedAddress { get; set; }
    public List<AddressComponentData>? AddressComponents { get; set; }
}
