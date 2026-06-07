using AvanceWayze.DTOs;

namespace AvanceWayze.Helpers;

public class WeatherHelper
{
    private readonly HttpClient _http;
    private readonly string? _apiKey;

    public WeatherHelper(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["WeatherApi:Key"];
    }

    public async Task<WeatherResponse?> GetWeatherAsync(double lat, double lon)
    {
        if (string.IsNullOrEmpty(_apiKey)) return null;

        try
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={_apiKey}&units=metric&lang=es";
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadFromJsonAsync<OpenWeatherResponse>();
            if (json == null) return null;

            return new WeatherResponse
            {
                Condition = json.Weather?.FirstOrDefault()?.Main,
                Description = json.Weather?.FirstOrDefault()?.Description,
                Temperature = json.Main?.Temp,
                Icon = json.Weather?.FirstOrDefault()?.Icon,
                City = json.Name
            };
        }
        catch
        {
            return null;
        }
    }

    private class OpenWeatherResponse
    {
        public WeatherInfo[]? Weather { get; set; }
        public MainInfo? Main { get; set; }
        public string? Name { get; set; }
    }

    private class WeatherInfo
    {
        public string? Main { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
    }

    private class MainInfo
    {
        public double Temp { get; set; }
    }
}
