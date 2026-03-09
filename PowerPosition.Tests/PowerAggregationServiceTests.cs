using Microsoft.Extensions.Logging;
using Moq;
using PowerPosition.Services;
using Xunit;

namespace PowerPosition.Tests;

public class PowerAggregationServiceTests
{
    private readonly Mock<ILogger<PowerAggregationService>> _mockLogger;
    private readonly PowerAggregationService _service;

    public PowerAggregationServiceTests()
    {
        _mockLogger = new Mock<ILogger<PowerAggregationService>>();
        _service = new PowerAggregationService(_mockLogger.Object);
    }

    [Fact]
    public async Task AggregateTradesAsync_Returns24Periods()
    {
        // Arrange
        var testDate = new DateTime(2015, 4, 1);

        // Act
        var result = await _service.AggregateTradesAsync(testDate);
        var resultList = result.ToList();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(24, resultList.Count);
    }

    [Fact]
    public async Task AggregateTradesAsync_FirstPeriodStartsAt23_00()
    {
        // Arrange
        var testDate = new DateTime(2015, 4, 1);

        // Act
        var result = await _service.AggregateTradesAsync(testDate);
        var firstPeriod = result.First();

        // Assert - First period should be 23:00 on previous day
        Assert.Equal(23, firstPeriod.LocalTime.Hour);
        Assert.Equal(0, firstPeriod.LocalTime.Minute);
    }

    [Fact]
    public async Task AggregateTradesAsync_ReturnsDataWithVolumes()
    {
        // Arrange
        var testDate = new DateTime(2015, 4, 1);

        // Act
        var result = await _service.AggregateTradesAsync(testDate);

        // Assert Should have volumes (not all zero)
        Assert.Contains(result, item => item.Volume != 0);
    }
}