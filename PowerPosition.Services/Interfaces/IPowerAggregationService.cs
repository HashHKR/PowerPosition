using PowerPosition.Services.Models;

namespace PowerPosition.Services.Interfaces;

public interface IPowerAggregationService
{
    Task<IEnumerable<AggregatedPowerData>> AggregateTradesAsync(DateTime date);
}