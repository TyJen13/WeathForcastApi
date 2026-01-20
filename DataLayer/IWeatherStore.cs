using WeatherApi.Contracts;
using WeatherApi.Contracts.Enums;

namespace WeatherApi.DataLayer;

public interface IWeatherStore
{
    //public Task<IEnumerable<WeatherForecast>> GetWeatherForecastsAsync(int days);
    public Task<ExternalRealtimeWeatherDto> GetTodaysWeatherAsync(
        int zipCode,
        UnitOfMeasure unitOfMeasure
    );
}
