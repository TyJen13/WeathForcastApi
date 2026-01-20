using System.Text.Json.Serialization;

namespace WeatherApi.Contracts;

public class ExternalRealtimeWeatherDto
{
    [JsonPropertyName("data")]
    public WeatherData? Data { get; set; }

    [JsonPropertyName("location")]
    public Location? Location { get; set; }
}

public class WeatherData
{
    [JsonPropertyName("time")]
    public DateTime? Time { get; set; }

    [JsonPropertyName("values")]
    public WeatherValues? Values { get; set; }
}

public class WeatherValues
{
    [JsonPropertyName("dewPoint")]
    public decimal DewPoint { get; set; }

    [JsonPropertyName("freezingRainIntensity")]
    public int? FreezingRainIntensity { get; set; }

    [JsonPropertyName("humidity")]
    public decimal Humidity { get; set; }

    [JsonPropertyName("precipitationProbability")]
    public decimal? PrecipitationProbability { get; set; }

    [JsonPropertyName("pressureSurfaceLevel")]
    public decimal? PressureSurfaceLevel { get; set; }

    [JsonPropertyName("rainIntensity")]
    public int? RainIntensity { get; set; }

    [JsonPropertyName("sleetIntensity")]
    public decimal? SleetIntensity { get; set; }

    [JsonPropertyName("snowIntensity")]
    public decimal? SnowIntensity { get; set; }

    [JsonPropertyName("temperature")]
    public decimal Temperature { get; set; }

    [JsonPropertyName("temperatureApparent")]
    public decimal TemperatureApparent { get; set; }

    [JsonPropertyName("uvHealthConcern")]
    public int? UvHealthConcern { get; set; }

    [JsonPropertyName("uvIndex")]
    public int? UvIndex { get; set; }

    [JsonPropertyName("visibility")]
    public decimal? Visibility { get; set; }

    [JsonPropertyName("weatherCode")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("windDirection")]
    public int? WindDirection { get; set; }

    [JsonPropertyName("windGust")]
    public decimal? WindGust { get; set; }

    [JsonPropertyName("windSpeed")]
    public decimal? WindSpeed { get; set; }
}

public class Location
{
    [JsonPropertyName("lat")]
    public decimal? Latitude { get; set; }

    [JsonPropertyName("lon")]
    public decimal? Longitude { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }
}
