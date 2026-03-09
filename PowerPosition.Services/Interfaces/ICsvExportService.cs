using PowerPosition.Services.Models;

namespace PowerPosition.Services.Interfaces;

public interface ICsvExportService
{
    Task ExportToCsvAsync(IEnumerable<AggregatedPowerData> data, string outputPath, DateTime timestamp);
}