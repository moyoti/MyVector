using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class ObjectDetectionServiceTests
{
    private readonly Mock<ILogger<ObjectDetectionService>> _loggerMock;

    public ObjectDetectionServiceTests()
    {
        _loggerMock = new Mock<ILogger<ObjectDetectionService>>();
    }

    [Fact]
    public async Task DetectObjectsAsync_WhenNoObjects_ReturnsEmptyList()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);

        // act
        var result = await service.DetectObjectsAsync();

        // assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task DetectObjectsAsync_WhenCalled_LogsInformation()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);

        // act
        await service.DetectObjectsAsync();

        // assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Detecting objects")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task DetectObjectsAsync_ReturnsRecognitionResultWithObjectType()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);

        // act
        var results = await service.DetectObjectsAsync();

        // assert
        results.Should().AllSatisfy(r => r.Type.Should().Be(VectorVisionApp.Models.RecognitionType.Object));
    }

    [Fact]
    public void EnableObjectDetection_WhenEnabled_SetsFlagTrue()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);

        // act
        service.EnableObjectDetection(true);

        // assert
        service.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void EnableObjectDetection_WhenDisabled_SetsFlagFalse()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);
        service.EnableObjectDetection(true);

        // act
        service.EnableObjectDetection(false);

        // assert
        service.IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void EnableObjectDetection_WhenEnabled_LogsEnabledMessage()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);

        // act
        service.EnableObjectDetection(true);

        // assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("enabled")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void EnableObjectDetection_WhenDisabled_LogsDisabledMessage()
    {
        // arrange
        var service = new ObjectDetectionService(_loggerMock.Object);
        service.EnableObjectDetection(true);

        // act
        service.EnableObjectDetection(false);

        // assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("disabled")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void ObjectDetectionService_ImplementsIObjectDetectionService()
    {
        // arrange & act
        var service = new ObjectDetectionService(_loggerMock.Object);

        // assert
        service.Should().BeAssignableTo<IObjectDetectionService>();
    }
}
