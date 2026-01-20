namespace WeatherApi.Options;

public class WeatherApiSettings
{
    public const string SectionName = "weatherApiSettings";

    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
