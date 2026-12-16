using Agroot.Api.Models;

namespace Agroot.Api.Services;

public class AlertService
{
    private const double FrostLimit = 4.0;

    private const double HeatLimit = 28.0;

    private const int DrySoilLimit = 30;

    public List<string> CheckAlerts(Reading reading)
    {
        var alerts = new List<string>();

        if (reading.AirTemp <= FrostLimit)
            alerts.Add(FormattableString.Invariant($"Frost risk: {reading.AirTemp} °C"));
        if (reading.AirTemp >= HeatLimit)
            alerts.Add(FormattableString.Invariant($"Heat stress: {reading.AirTemp} °C"));
        if (reading.SoilMoisture < DrySoilLimit)
            alerts.Add(FormattableString.Invariant($"Dry soil: {reading.SoilMoisture} %"));

        return alerts;
    }
}
