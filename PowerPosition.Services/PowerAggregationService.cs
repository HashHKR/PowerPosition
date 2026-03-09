using Microsoft.Extensions.Logging;
using PowerPosition.Services.Interfaces;
using PowerPosition.Services.Models;
using Axpo;

namespace PowerPosition.Services;

public class PowerAggregationService : IPowerAggregationService
{
    private readonly ILogger<PowerAggregationService> _logger;
    private readonly IPowerService _powerService;

    public PowerAggregationService(ILogger<PowerAggregationService> logger)
    {
        _logger = logger;
        _powerService = new PowerService();
    }

    public async Task<IEnumerable<AggregatedPowerData>> AggregateTradesAsync(DateTime date)
    {
        _logger.LogInformation("Starting trade aggregation for {Date}", date.Date);

        try
        {
            // Get trades from Axpo.PowerService
            var trades = (await _powerService.GetTradesAsync(date)).ToList();
            _logger.LogInformation("Retrieved {TradeCount} trades for aggregation", trades.Count);

            var periodVolumes = new Dictionary<int, double>();


            #region AggregateTradesPeriod

            for (int period = 1; period <= 24; period++)
            {
                periodVolumes[period] = 0;
            }

            foreach (var trade in trades)
            {
                foreach (var period in trade.Periods)
                {
                    periodVolumes[period.Period] += period.Volume;
                }
            } 
            #endregion

            var result = new List<AggregatedPowerData>();

            for (int period = 1; period <= 24; period++)
            {
                // Period 1 is 23:00 and 2 is 00:00, so we adjust the date accordingly
                var localTime = date.Date.AddDays(-1).AddHours(23).AddHours(period - 1);

                result.Add(new AggregatedPowerData(localTime, periodVolumes[period]));
            }

            _logger.LogInformation("Successfully aggregated {PeriodCount} periods", result.Count);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error aggregating trades for date {Date}", date.Date);
            throw;
        }
    }
}