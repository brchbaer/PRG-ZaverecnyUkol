namespace WeatherCLI.Models;

// Odpoved z weather API: aktualni pocasi + denni predpoved.
public record WeatherResponse(
    CurrentWeather current,
    DailyWeather daily);

// Aktualni hodnoty pocasi.
public record CurrentWeather(
    double temperature_2m,
    double wind_speed_10m,
    int weather_code);

// Denni hodnoty predpovedi.
public record DailyWeather(
    List<string> time,
    List<double> temperature_2m_max,
    List<double> temperature_2m_min,
    List<double> precipitation_sum);
