using System.Text.Json;
using WeatherCLI.Models;

namespace WeatherCLI.Services;

public class GeocodingService
{
    // Slouzi pro volani externiho API.
    private readonly HttpClient _httpClient;

    public GeocodingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Z nazvu mesta ziska souradnice, nebo vrati null.
    public async Task<GeoResult?> GetCoordinatesAsync(string city)
    {
        try
        {
            // Uprava textu, aby sel bezpecne vlozit do URL.
            string cityInUrl = Uri.EscapeDataString(city);

            // API vrati prvni nalezene mesto ve formatu JSON.
            string url =
                $"https://geocoding-api.open-meteo.com/v1/search?name={cityInUrl}&count=1&language=en&format=json";

            // Stahnuti JSON odpovedi z API.
            string json = await _httpClient.GetStringAsync(url);

            // Prevod JSONu na C# objekt.
            GeoResponse? response =
                JsonSerializer.Deserialize<GeoResponse>(json);

            // Kdyz neni zadny vysledek, mesto se nenaslo.
            if (response?.results == null || response.results.Count == 0)
                return null;

            // Bereme prvni nalezene mesto.
            return response.results[0];
        }
        catch
        {
            // Pri chybe internetu nebo API vratime null.
            return null;
        }
    }
}
