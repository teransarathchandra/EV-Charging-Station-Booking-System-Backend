using System.Net;
using Microsoft.Extensions.Configuration;
using Application.Abstractions.Services;
using System.Text.Json;
using System.Text;

namespace Infrastructure.Maps;

public class GooglePlacesService : IGooglePlacesService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _detailsUrl;
    private readonly string _apiKey;

    public GooglePlacesService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["GooglePlaces:BaseUrl"]!;
        _detailsUrl = configuration["GooglePlaces:BaseUrlDetails"]!;
        _apiKey = configuration["GooglePlaces:ApiKey"]!;
    }

    public async Task<string> GetPlacesAsync(string input)
    {
        var requestBody = new
        {
            input,
            locationBias = new
            {
                circle = new
                {
                    center = new { latitude = 6.9271, longitude = 79.8612 }, // Default: Colombo, Sri Lanka
                    radius = 50000.0 // 50 km
                }
            }
        };

        string json = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl);
        request.Headers.Add("X-Goog-Api-Key", _apiKey);
        request.Headers.Add("X-Goog-FieldMask", 
            "suggestions.placePrediction.placeId," +
            "suggestions.placePrediction.text," +
            "suggestions.placePrediction.structuredFormat");        
        request.Content = content;

        HttpResponseMessage response = await _httpClient.SendAsync(request);
        string result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Google Places API error ({response.StatusCode}): {result}");
        }

        return result;
    }



    public async Task<string> GetPlaceDetailsByIdAsync(string placeId)
    {
        string url = $"{_detailsUrl}/{placeId}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("X-Goog-Api-Key", _apiKey);

        request.Headers.Add("X-Goog-FieldMask", "displayName,formattedAddress,location");

        HttpResponseMessage response = await _httpClient.SendAsync(request);
        string result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Google Place Details API error ({response.StatusCode}): {result}");
        }

        return result;
    }

}
