using WeatherApi.Contracts;
using WeatherApi.Contracts.Enums;

namespace WeatherApi.Services;

public interface IWeatherService
{
    Task<WeatherFarenheit> FetchTodaysWeatherImperialAsync(int zipCode);
    Task<WeatherCelcius> FetchTodaysWeatherMetricAsync(int zipCode);
}
