using WeatherApi.Contracts;
using WeatherApi.Contracts.Enums;
using WeatherApi.DataLayer;

namespace WeatherApi.Services;

public class WeatherService : IWeatherService
{
    private readonly IWeatherStore _weatherStore;

    public WeatherService(IWeatherStore weatherStore)
    {
        _weatherStore = weatherStore;
    }

    //     public async Task<WeatherRealTimeResponseDTO> FetchTodaysWeatherAsync(
    //         int zipCode,
    //         UnitOfMeasure unitOfMeasure
    //     )
    //     {
    //         var weatherResponse = await _weatherStore.GetTodaysWeatherAsync(zipCode, unitOfMeasure);
    //         if (weatherResponse.Data == null || weatherResponse.Data.Values == null)
    //         {
    //             throw new Exception("Invalid weather data received from the store.");
    //         }

    //         if (unitOfMeasure == UnitOfMeasure.imperial)
    //         {
    //             var fahrenheitResponse = new WeatherRealTimeResponse<TempatureF>
    //             {
    //                 Temperature = new TempatureF
    //                 {
    //                     TemperatureFahrenheit = weatherResponse.Data.Values.Temperature,
    //                     FeelsLikeFahrenheit = weatherResponse.Data.Values.TemperatureApparent,
    //                 },
    //                 Summary = WeatherCodeLookup.GetDescription(weatherResponse.Data.Values.WeatherCode),
    //             };

    //             return new WeatherRealTimeResponseDTO
    //             {
    //                 Fahrenheit = fahrenheitResponse,
    //                 Celcius = null,
    //             };
    //         }
    //         else
    //         {
    //             var celsiusResponse = new WeatherRealTimeResponse<TempatureC>
    //             {
    //                 Temperature = new TempatureC
    //                 {
    //                     TemperatureCelcius = weatherResponse.Data.Values.Temperature,
    //                     FeelsLikeCelcius = weatherResponse.Data.Values.TemperatureApparent,
    //                 },
    //                 Summary = WeatherCodeLookup.GetDescription(weatherResponse.Data.Values.WeatherCode),
    //             };

    //             return new WeatherRealTimeResponseDTO { Fahrenheit = null, Celcius = celsiusResponse };
    //         }
    //     }
    // }

    public async Task<WeatherFarenheit> FetchTodaysWeatherImperialAsync(int zipCode)
    {
        ExternalRealtimeWeatherDto? weatherResponse = await _weatherStore.GetTodaysWeatherAsync(
            zipCode,
            UnitOfMeasure.imperial
        );
        if (weatherResponse.Data == null || weatherResponse.Data.Values == null)
        {
            throw new Exception("Invalid weather data received from the store.");
        }
        var fahrenheitResponse = new WeatherFarenheit
        {
            TemperatureFahrenheit = weatherResponse.Data.Values.Temperature,
            FeelsLikeFahrenheit = weatherResponse.Data.Values.TemperatureApparent,
        };

        fahrenheitResponse.Summary = fahrenheitResponse.GetDescription(
            weatherResponse.Data.Values.WeatherCode
        );
        return fahrenheitResponse;
    }

    public async Task<WeatherCelcius> FetchTodaysWeatherMetricAsync(int zipCode)
    {
        ExternalRealtimeWeatherDto? weatherResponse = await _weatherStore.GetTodaysWeatherAsync(
            zipCode,
            UnitOfMeasure.metric
        );
        if (weatherResponse.Data == null || weatherResponse.Data.Values == null)
        {
            throw new Exception("Invalid weather data received from the store.");
        }

        var celsiusResponse = new WeatherCelcius
        {
            TemperatureCelcius = weatherResponse.Data.Values.Temperature,
            FeelsLikeCelcius = weatherResponse.Data.Values.TemperatureApparent,
        };

        celsiusResponse.Summary = celsiusResponse.GetDescription(
            weatherResponse.Data.Values.WeatherCode
        );
        return celsiusResponse;
    }
}
