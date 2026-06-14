namespace WeatherCLI.Models;

// Odpoved z geocoding API se seznamem nalezenych mist.
public class GeoResponse
{
    public List<GeoResult> results { get; set; } = [];
}

// Jedno nalezene misto vcetne souradnic.
public class GeoResult
{
    public string name { get; set; } = "";
    public string country { get; set; } = "";
    public double latitude { get; set; }
    public double longitude { get; set; }
}
