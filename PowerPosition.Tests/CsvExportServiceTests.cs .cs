using Microsoft.Extensions.Logging;
using Moq;
using PowerPosition.Services;
using PowerPosition.Services.Models;
using Xunit;

namespace PowerPosition.Tests;

public class CsvExportServiceTests
{
    private readonly Mock<ILogger<CsvExportService>> _mockLogger;
    private readonly CsvExportService _service;
    private readonly string _testOutputPath;

    public CsvExportServiceTests()
    {
        _mockLogger = new Mock<ILogger<CsvExportService>>();
        _service = new CsvExportService(_mockLogger.Object);
        _testOutputPath = Path.Combine(Path.GetTempPath(), "PowerPositionTests");
    }

    [Fact]
    public async Task ExportToCsvAsync_CreatesFileWithCorrectFormat()
    {
        // Arrange
        var testData = CreateTestData();
        var testTimestamp = new DateTime(2015, 4, 1, 14, 30, 0);
        var uniquePath = Path.Combine(_testOutputPath, Guid.NewGuid().ToString());

        try
        {
            // Act
            await _service.ExportToCsvAsync(testData, uniquePath, testTimestamp);

            // Assert
            var files = Directory.GetFiles(uniquePath, "PowerPosition_*.csv");
            Assert.Single(files);

            var content = await File.ReadAllTextAsync(files[0]);
            var lines = content.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            // Check header and data rows exist
            Assert.True(lines.Length >= 2);
            Assert.Contains("Local Time", lines[0]);
            Assert.Contains("Volume", lines[0]);
        }
        finally
        {
            // Cleanup
            if (Directory.Exists(uniquePath))
                Directory.Delete(uniquePath, true);
        }
    }

    [Fact]
    public async Task ExportToCsvAsync_CreatesCorrectFilename()
    {
        // Arrange
        var testData = CreateTestData();
        var testTimestamp = new DateTime(2015, 4, 1, 14, 30, 0);
        var uniquePath = Path.Combine(_testOutputPath, Guid.NewGuid().ToString());

        try
        {
            // Act
            await _service.ExportToCsvAsync(testData, uniquePath, testTimestamp);

            // Assert
            var expectedFilename = "PowerPosition_20150401_1430.csv";
            var fullPath = Path.Combine(uniquePath, expectedFilename);
            Assert.True(File.Exists(fullPath));
        }
        finally
        {
            // Cleanup
            if (Directory.Exists(uniquePath))
                Directory.Delete(uniquePath, true);
        }
    }

    [Fact]
    public async Task ExportToCsvAsync_HandlesEmptyData()
    {
        // Arrange
        var emptyData = new List<AggregatedPowerData>();
        var testTimestamp = DateTime.Now;
        var uniquePath = Path.Combine(_testOutputPath, Guid.NewGuid().ToString());

        // Act
        await _service.ExportToCsvAsync(emptyData, uniquePath, testTimestamp);

        // Assert - should not create file
        if (Directory.Exists(uniquePath))
        {
            var files = Directory.GetFiles(uniquePath, "PowerPosition_*.csv");
            Assert.Empty(files);
            Directory.Delete(uniquePath, true);
        }
    }

    private List<AggregatedPowerData> CreateTestData()
    {
        var result = new List<AggregatedPowerData>();
        var startTime = new DateTime(2015, 3, 31, 23, 0, 0);

        for (int i = 0; i < 24; i++)
        {
            result.Add(new AggregatedPowerData(startTime.AddHours(i), 100 + i));
        }

        return result;
    }
}