using FSWeatherMonitor.Core.Constants;
using System.Text.Json.Serialization;

namespace FSWeatherMonitor.Data.Models;

public class CurrentWeather
{
    [JsonPropertyName("time")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public double Humidity { get; set; }

    public WeatherDataPoint ToWeatherDataPoint(string stationName)
        => new() {
            StationName = stationName,
            Temperature = (decimal)Temperature,
            Humidity = (decimal)Humidity,
            Timestamp = Timestamp,
            DataSource = DataSourceNames.Api
        };
}