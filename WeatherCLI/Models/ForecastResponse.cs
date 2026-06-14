namespace WeatherCLI.Models;

// Jednodussi predpoved pro jeden den.
public class ForecastResponse
{
    public string Day { get; set; } = "";
    public double MaxTemperature { get; set; }
    public double MinTemperature { get; set; }
    public double Rain { get; set; }
}
