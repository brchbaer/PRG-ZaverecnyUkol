using WeatherCLI.Models;
using WeatherCLI.Services;

namespace WeatherCLI.UI;

public class CommandHandler
{
    private static readonly HttpClient HttpClient = new();

    private readonly WeatherService _weatherService = new(HttpClient);
    private readonly GeocodingService _geoService = new(HttpClient);

    private readonly List<string> _history = [];
    private WeatherResponse? _lastWeather;
    private GeoResult? _lastCity;

    public async Task RunAsync()
    {
        Console.WriteLine("WeatherCLI");
        Console.WriteLine("napis help pro seznam prikazu");

        while (true)
        {
            Console.Write("\nWEATHER > ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            string[] parts = input.Split(' ');

            string command = parts[0].ToLower();

            switch (command)
            {
                case "search":
                    await SearchWeather(parts);
                    break;

                case "forecast":
                    ShowForecast(parts);
                    break;

                case "history":
                    ShowHistory();
                    break;

                case "save":
                    SaveLastWeather();
                    break;

                case "help":
                    ShowHelp();
                    break;

                case "exit":
                    return;

                default:
                    Console.WriteLine("neznamy prikaz, napis help");
                    break;
            }
        }
    }

    private async Task SearchWeather(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("pouziti: search <mesto>");
            return;
        }

        string city = string.Join(" ", parts.Skip(1));

        GeoResult? coordinates =
            await _geoService.GetCoordinatesAsync(city);

        if (coordinates == null)
        {
            Console.WriteLine("mesto nebylo nalezeno");
            return;
        }

        WeatherResponse? weather =
            await _weatherService.GetWeatherAsync(
                coordinates.latitude,
                coordinates.longitude);

        if (weather == null)
        {
            Console.WriteLine("nepodarilo se nacist pocasi");
            return;
        }

        _lastWeather = weather;
        _lastCity = coordinates;

        Console.WriteLine($"\nmesto: {coordinates.name}, {coordinates.country}");
        Console.WriteLine($"teplota: {weather.current.temperature_2m} c");
        Console.WriteLine($"vitr: {weather.current.wind_speed_10m} km/h");
        Console.WriteLine($"stav: {GetWeatherText(weather.current.weather_code)}");
        Console.WriteLine("pro predpoved napis forecast 3 nebo forecast 7");

        _history.Add($"{coordinates.name}, {coordinates.country}");
    }

    private void ShowForecast(string[] parts)
    {
        if (_lastWeather == null || _lastCity == null)
        {
            Console.WriteLine("nejdriv pouzij prikaz search <mesto>");
            return;
        }

        int days = 3;

        // tryparse zajisti, ze program nespadne pri spatnem cisle
        if (parts.Length >= 2 && !int.TryParse(parts[1], out days))
        {
            Console.WriteLine("pouziti: forecast <pocet dni>");
            return;
        }

        if (days < 1 || days > 7)
        {
            Console.WriteLine("pocet dni musi byt od 1 do 7");
            return;
        }

        Console.WriteLine($"\npredpoved pro {_lastCity.name}, {_lastCity.country}");

        for (int i = 0; i < days; i++)
        {
            Console.WriteLine(
                $"{_lastWeather.daily.time[i]} | max {_lastWeather.daily.temperature_2m_max[i]} c | min {_lastWeather.daily.temperature_2m_min[i]} c | srazky {_lastWeather.daily.precipitation_sum[i]} mm");
        }
    }

    private void ShowHistory()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("historie je prazdna");
            return;
        }

        Console.WriteLine("\nhistorie hledani:");

        foreach (var city in _history)
            Console.WriteLine(city);
    }

    private void SaveLastWeather()
    {
        if (_lastWeather == null || _lastCity == null)
        {
            Console.WriteLine("neni co ulozit, nejdriv pouzij search <mesto>");
            return;
        }

        try
        {
            string fileName = "last-weather.txt";
            string text =
                $"mesto: {_lastCity.name}, {_lastCity.country}\n" +
                $"teplota: {_lastWeather.current.temperature_2m} c\n" +
                $"vitr: {_lastWeather.current.wind_speed_10m} km/h\n" +
                $"stav: {GetWeatherText(_lastWeather.current.weather_code)}\n";

            File.WriteAllText(fileName, text);
            Console.WriteLine($"ulozeno do souboru {fileName}");
        }
        catch
        {
            Console.WriteLine("soubor se nepodarilo ulozit");
        }
    }

    private void ShowHelp()
    {
        Console.WriteLine("""
        search <mesto>   - najde aktualni pocasi
        forecast <dny>   - ukaze predpoved pro posledni mesto, 1 az 7 dni
        history          - ukaze historii hledani
        save             - ulozi posledni pocasi do souboru
        help             - ukaze prikazy
        exit             - ukonci aplikaci
        """);
    }

    private string GetWeatherText(int weatherCode)
    {
        // jednoduche prelozeni kodu pocasi z open-meteo
        return weatherCode switch
        {
            0 => "jasno",
            1 or 2 or 3 => "polojasno nebo oblacno",
            45 or 48 => "mlha",
            51 or 53 or 55 => "mrholeni",
            56 or 57 => "namrzajici mrholeni",
            61 or 63 or 65 => "dest",
            66 or 67 => "namrzajici dest",
            71 or 73 or 75 => "snezeni",
            77 => "snehove krupky",
            80 or 81 or 82 => "prehanky",
            85 or 86 => "snehove prehanky",
            95 or 96 or 99 => "bourka",
            _ => "neznamy stav"
        };
    }
}
