namespace PowerPosition.Services.Models;

public class AggregatedPowerData
{
    public DateTime LocalTime { get; set; }
    public double Volume { get; set; }

    public AggregatedPowerData(DateTime localTime, double volume)
    {
        LocalTime = localTime;
        Volume = volume;
    }
}
