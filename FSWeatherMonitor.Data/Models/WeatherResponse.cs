using System.Text.Json.Serialization;

namespace FSWeatherMonitor.Data.Models;

public class WeatherResponse
{
    [JsonPropertyName("current")]
    public CurrentWeather? CurrentWeather { get; set; }
}
