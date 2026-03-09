using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using PowerPosition.Services.Interfaces;
using PowerPosition.Services.Models;
using System.Globalization;

namespace PowerPosition.Services;

public class CsvExportService : ICsvExportService
{
    private readonly ILogger<CsvExportService> _logger;

    public CsvExportService(ILogger<CsvExportService> logger)
    {
        _logger = logger;
    }

    public async Task ExportToCsvAsync(IEnumerable<AggregatedPowerData> data, string outputPath, DateTime timestamp)
    {
        var dataList = data.ToList();

        if (!dataList.Any())
        {
            _logger.LogWarning("No data to export");
            return;
        }

        try
        {
            var filename = $"PowerPosition_{timestamp:yyyyMMdd}_{timestamp:HHmm}.csv";
            var fullPath = Path.Combine(outputPath, filename);

            // Ensure output directory exists
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                _logger.LogInformation("Created output directory: {Directory}", directory);
            }

            _logger.LogInformation("Exporting data to {FilePath}", fullPath);

            // Write CSV 
            await using var writer = new StreamWriter(fullPath);
            await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            // Header row
            csv.WriteField("Local Time");
            csv.WriteField("Volume");
            await csv.NextRecordAsync();

            // Write data rows
            foreach (var item in dataList)
            {
                csv.WriteField(item.LocalTime.ToString("HH:mm"));
                csv.WriteField(item.Volume);
                await csv.NextRecordAsync();
            }

            _logger.LogInformation("Successfully exported {RecordCount} records to {FileName}", dataList.Count, filename);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting data to CSV at {Path}", outputPath);
            throw;
        }
    }
}