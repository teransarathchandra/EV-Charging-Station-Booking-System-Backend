using System.Net;
using Microsoft.Extensions.Options;
using Application.Abstractions.Services;
using System.Text.Json;
using System.Text;
using SharedKernel;

namespace Infrastructure.Maps;

internal sealed class GooglePlacesService(
    HttpClient httpClient, 
    IOptions<GooglePlacesOptions> options) : IGooglePlacesService
{
    private readonly GooglePlacesOptions _options = options.Value;

    private static class FieldMasks
    {
        public const string AutocompleteFields = 
            "suggestions.placePrediction.placeId," +
            "suggestions.placePrediction.text," +
            "suggestions.placePrediction.structuredFormat";
            
        public const string PlaceDetailsFields = 
            "displayName,formattedAddress,location";
    }

    public async Task<Result<string>> GetPlacesAsync(string input)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(input))
        {
            return Result.Failure<string>(GooglePlacesErrors.InvalidInput);
        }

        if (input.Length > 100)
        {
            return Result.Failure<string>(GooglePlacesErrors.InputTooLong);
        }

        // Configuration validation
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result.Failure<string>(GooglePlacesErrors.ConfigurationMissing);
        }

        try
        {
            var requestBody = new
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
                }
            };

            string json = JsonSerializer.Serialize(requestBody);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, _options.BaseUrl);
            request.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            request.Headers.Add("X-Goog-FieldMask", FieldMasks.AutocompleteFields);
            request.Content = content;

            HttpResponseMessage response = await httpClient.SendAsync(request);
            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode == HttpStatusCode.Unauthorized 
                    ? Result.Failure<string>(GooglePlacesErrors.ApiKeyInvalid)
                    : Result.Failure<string>(GooglePlacesErrors.RequestFailed);
            }

            return Result.Success(result);
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<string>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (HttpRequestException)
        {
            return Result.Failure<string>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (Exception)
        {
            return Result.Failure<string>(GooglePlacesErrors.RequestFailed);
        }
    }

    public async Task<Result<string>> GetPlaceDetailsByIdAsync(string placeId)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(placeId))
        {
            return Result.Failure<string>(GooglePlacesErrors.InvalidPlaceId);
        }

        // Configuration validation
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result.Failure<string>(GooglePlacesErrors.ConfigurationMissing);
        }

        try
        {
            string url = $"{_options.BaseUrlDetails}/{placeId}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            request.Headers.Add("X-Goog-FieldMask", FieldMasks.PlaceDetailsFields);

            HttpResponseMessage response = await httpClient.SendAsync(request);
            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode == HttpStatusCode.Unauthorized 
                    ? Result.Failure<string>(GooglePlacesErrors.ApiKeyInvalid)
                    : Result.Failure<string>(GooglePlacesErrors.RequestFailed);
            }

            return Result.Success(result);
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<string>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (HttpRequestException)
        {
            return Result.Failure<string>(GooglePlacesErrors.ServiceUnavailable);
        }
        catch (Exception)
        {
            return Result.Failure<string>(GooglePlacesErrors.RequestFailed);
        }
    }
}
