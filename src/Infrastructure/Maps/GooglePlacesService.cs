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
        // Build request body as per new API spec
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

        // Serialize request body
        string json = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Prepare the HTTP request
        using var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl);
        request.Headers.Add("X-Goog-Api-Key", _apiKey);
        request.Headers.Add("X-Goog-FieldMask", 
            "suggestions.placePrediction.placeId," +
            "suggestions.placePrediction.text," +
            "suggestions.placePrediction.structuredFormat");        
        request.Content = content;

        // Send the request
        HttpResponseMessage response = await _httpClient.SendAsync(request);
        string result = await response.Content.ReadAsStringAsync();

        // Handle error
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Google Places API error ({response.StatusCode}): {result}");
        }

        return result;
    }



    public async Task<string> GetPlaceDetailsByIdAsync(string placeId)
    {
        string url = $"{_detailsUrl}?place_id={WebUtility.UrlEncode(placeId)}&key={_apiKey}";

        HttpResponseMessage response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Google Place Details API error ({response.StatusCode}): {errorContent}");
        }

        string content = await response.Content.ReadAsStringAsync();
        return content;
    }
}
