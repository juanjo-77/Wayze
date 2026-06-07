namespace AvanceWayze.DTOs;

public class WeatherResponse
{
    public string? Condition { get; set; }
    public string? Description { get; set; }
    public double? Temperature { get; set; }
    public string? Icon { get; set; }
    public string? City { get; set; }
}
