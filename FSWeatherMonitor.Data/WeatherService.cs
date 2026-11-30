using FSWeatherMonitor.Data.Models;

namespace FSWeatherMonitor.Data;

public class WeatherService
{
    private static readonly HttpClient _http = new();
    private static string BaseUrl => "https://api.open-meteo.com/v1/forecast?";

    public async Task<CurrentWeather?> GetGavleWeatherAsync()
    {
        string queryParams = "latitude=60.6745&longitude=17.1426&current=temperature_2m,relative_humidity_2m&timezone=Europe%2FBerlin";

        var response = await _http.GetFromJsonAsync<WeatherResponse>(BaseUrl + queryParams);
        return response?.CurrentWeather;
    }
}