using System.ComponentModel;

namespace WeatherApi.Contracts.Enums;

public enum UnitOfMeasure
{
    [Description("Metric")]
    metric,

    [Description("Imperial")]
    imperial,
}
