using WeatherApi.Contracts;
using WeatherApi.Contracts.Enums;
using WeatherApi.DataLayer;
using WeatherApi.Services;

namespace WeatherApi.WebApiEndpoints;

public static class WeatherEndpoints
{
    public static void MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "/weatherforecast/{zipCode:int}/imperial",
                async (IWeatherService weatherService, int zipCode) =>
                {
                    var forecast = await weatherService.FetchTodaysWeatherImperialAsync(zipCode);
                    return forecast;
                }
            )
            .Produces<WeatherFarenheit>(StatusCodes.Status200OK)
            .WithName("GetWeatherForecastImperial")
            .WithOpenApi();

        app.MapGet(
                "/weatherforecast/{zipCode:int}/metric",
                async (IWeatherService weatherService, int zipCode) =>
                {
                    var forecast = await weatherService.FetchTodaysWeatherMetricAsync(zipCode);
                    return forecast;
                }
            )
            .Produces<WeatherCelcius>(StatusCodes.Status200OK)
            .WithName("GetWeatherForecastMetric")
            .WithOpenApi();
    }
}
