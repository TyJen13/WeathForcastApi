using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using WeatherApi.Contracts;
using WeatherApi.Contracts.Enums;
using WeatherApi.Options;

namespace WeatherApi.DataLayer;

public class WeatherStore : IWeatherStore
{
    private readonly WeatherApiSettings _settings;

    public WeatherStore(IOptions<WeatherApiSettings> options)
    {
        _settings = options.Value;
    }

    public async Task<ExternalRealtimeWeatherDto> GetTodaysWeatherAsyncSimulated()
    {
        // Simulate fetching weather data
        await Task.Delay(500); // Simulating async operation

        var data = JsonSerializer.Deserialize<ExternalRealtimeWeatherDto>(
            "{\"data\":{\"time\":\"2026-01-18T01:53:00Z\",\"values\":{\"altimeterSetting\":30.38,\"cloudBase\":9.9,\"cloudCeiling\":null,\"cloudCover\":0,\"dewPoint\":10.7,\"freezingRainIntensity\":0,\"humidity\":32.77,\"precipitationProbability\":0,\"pressureSeaLevel\":30.43,\"pressureSurfaceLevel\":29.67,\"rainIntensity\":0,\"sleetIntensity\":0,\"snowIntensity\":0,\"temperature\":37.33,\"temperatureApparent\":30.3,\"uvHealthConcern\":0,\"uvIndex\":0,\"visibility\":9.9,\"weatherCode\":1000,\"windDirection\":264,\"windGust\":12.1,\"windSpeed\":9.9}},\"location\":{\"lat\":32.86577606201172,\"lon\":-97.33934020996094,\"name\":\"Fort Worth, Tarrant County, Texas, 76131, United States\",\"type\":\"postcode\"}}"
        );
        return data;
    }

    public async Task<ExternalRealtimeWeatherDto> GetTodaysWeatherAsync(
        int zipCode,
        UnitOfMeasure unitOfMeasure
    )
    {
        HttpClient? client = new HttpClient();
        client.DefaultRequestHeaders.Add("apikey", _settings.ApiKey);
        client.DefaultRequestHeaders.Add("accept", "application/json");

        var url = $"{_settings.BaseUrl}?location={zipCode} US&units=imperial";

        using (HttpResponseMessage weatherResponse = await client.GetAsync(url))
        {
            weatherResponse.EnsureSuccessStatusCode();
            ExternalRealtimeWeatherDto? weatherResponseDto =
                await weatherResponse.Content.ReadFromJsonAsync<ExternalRealtimeWeatherDto>();
            return weatherResponseDto
                ?? throw new InvalidOperationException("Weather response was null");
        }
    }
}
