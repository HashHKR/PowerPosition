using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PowerPosition.Configuration;
using PowerPosition.Services.Interfaces;

public class PowerPositionWorker : BackgroundService
{
    private readonly ILogger<PowerPositionWorker> _logger;
    private readonly PowerPositionSettings _settings;
    private readonly IPowerAggregationService _aggregationService;
    private readonly ICsvExportService _csvService;

    public PowerPositionWorker(
        ILogger<PowerPositionWorker> logger,
        IOptions<PowerPositionSettings> settings,
        IPowerAggregationService aggregationService,
        ICsvExportService csvService)
    {
        _logger = logger;
        _settings = settings.Value;
        _aggregationService = aggregationService;
        _csvService = csvService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PowerPosition Worker starting...");

        while (!stoppingToken.IsCancellationRequested)
        {
            await RunExtractAsync();

            // Wait for the configured interval before next run
            await Task.Delay(TimeSpan.FromMinutes(_settings.ExtractIntervalMinutes), stoppingToken);
        }
    }

    private async Task RunExtractAsync()
    {
        try
        {
            _logger.LogInformation("Starting extract at {Time}", DateTime.Now);

            // Get London time for the date
            var londonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time");
            var londonNow = TimeZoneInfo.ConvertTime(DateTime.UtcNow, londonTimeZone);

            // Aggregate trades
            var aggregatedData = await _aggregationService.AggregateTradesAsync(londonNow.Date);

            // Export to CSV
            await _csvService.ExportToCsvAsync(aggregatedData, _settings.CsvOutputPath, londonNow);

            _logger.LogInformation("Extract completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Extract failed at {Time}", DateTime.Now);
        }
    }
}