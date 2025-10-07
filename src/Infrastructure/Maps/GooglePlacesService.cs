using System.Net;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Maps;

using System.Net.Http;
using System.Threading.Tasks;
using Application.Abstractions.Services;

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
        string url = $"{_baseUrl}?input={WebUtility.UrlEncode(input)}&types=address&components=country:lk&key={_apiKey}";

        HttpResponseMessage response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Google Places API error ({response.StatusCode}): {errorContent}");
        }

        string content = await response.Content.ReadAsStringAsync();
        return content;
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
