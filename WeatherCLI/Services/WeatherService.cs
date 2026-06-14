using System.Text.Json;
using System.Globalization;
using WeatherCLI.Models;

namespace WeatherCLI.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(
        double latitude,
        double longitude)
    {
        try
        {
            // api potrebuje desetinna cisla s teckou
            string latitudeInUrl = latitude.ToString(CultureInfo.InvariantCulture);
            string longitudeInUrl = longitude.ToString(CultureInfo.InvariantCulture);

            // api vrati aktualni pocasi a kratkou predpoved
            string url =
                $"https://api.open-meteo.com/v1/forecast?latitude={latitudeInUrl}&longitude={longitudeInUrl}&current=temperature_2m,wind_speed_10m,weather_code&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&forecast_days=7&timezone=auto";

            string json = await _httpClient.GetStringAsync(url);

            return JsonSerializer.Deserialize<WeatherResponse>(json);
        }
        catch
        {
            // pri chybe internetu nebo spatne odpovedi vratime null
            return null;
        }
    }
}
