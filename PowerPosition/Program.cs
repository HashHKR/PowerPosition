
using PowerPosition;
using PowerPosition.Configuration;
using PowerPosition.Services;
using PowerPosition.Services.Interfaces;

var host = Host.CreateDefaultBuilder()
    .ConfigureServices((context, services) =>
    {
        // Configuration
        services.Configure<PowerPositionSettings>(
            context.Configuration.GetSection("PowerPositionSettings"));

        // Services
        services.AddTransient<IPowerAggregationService, PowerAggregationService>();
        services.AddTransient<ICsvExportService, CsvExportService>();

        // Background worker
        services.AddHostedService<PowerPositionWorker>();
    })
    .Build();

await host.RunAsync();