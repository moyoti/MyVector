using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class FaceRecognitionServiceTests
{
    private readonly Mock<ILogger<FaceRecognitionService>> _loggerMock;

    public FaceRecognitionServiceTests()
    {
        _loggerMock = new Mock<ILogger<FaceRecognitionService>>();
    }

    [Fact]
    public async Task RecognizeFacesAsync_WhenNoFacesVisible_ReturnsEmptyList()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act
        var result = await service.RecognizeFacesAsync();

        // assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task EnrollFaceAsync_WithValidName_AddsToEnrolledList()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);
        var name = "John";

        // act
        await service.EnrollFaceAsync(name);
        var enrolledFaces = service.GetEnrolledFaces().ToList();

        // assert
        enrolledFaces.Should().Contain(name);
    }

    [Fact]
    public async Task EnrollFaceAsync_WithEmptyName_ThrowsArgumentException()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act & assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.EnrollFaceAsync(""));
    }

    [Fact]
    public async Task EnrollFaceAsync_WithWhitespaceName_ThrowsArgumentException()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act & assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.EnrollFaceAsync("   "));
    }

    [Fact]
    public async Task EnrollFaceAsync_WithNullName_ThrowsArgumentException()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act & assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.EnrollFaceAsync(null!));
    }

    [Fact]
    public async Task EnrollFaceAsync_WithDuplicateName_DoesNotAddTwice()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);
        var name = "John";

        // act
        await service.EnrollFaceAsync(name);
        await service.EnrollFaceAsync(name);
        var enrolledFaces = service.GetEnrolledFaces().ToList();

        // assert
        enrolledFaces.Should().HaveCount(1);
        enrolledFaces.Should().Contain(name);
    }

    [Fact]
    public void EnableFaceDetection_WhenEnabled_SetsFlagTrue()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act
        service.EnableFaceDetection(true);

        // assert - flag is internal, but we can verify via log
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
    public void EnableFaceDetection_WhenDisabled_SetsFlagFalse()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act
        service.EnableFaceDetection(false);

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
    public async Task RecognizeFacesAsync_ReturnsRecognitionResultWithFaceType()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);
        await service.EnrollFaceAsync("John");

        // act
        var results = await service.RecognizeFacesAsync();

        // assert
        results.Should().AllSatisfy(r => r.Type.Should().Be(RecognitionType.Face));
    }

    [Fact]
    public async Task GetEnrolledFaces_AfterMultipleEnrollments_ReturnsAllNames()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);
        await service.EnrollFaceAsync("John");
        await service.EnrollFaceAsync("Jane");
        await service.EnrollFaceAsync("Bob");

        // act
        var enrolledFaces = service.GetEnrolledFaces().ToList();

        // assert
        enrolledFaces.Should().HaveCount(3);
        enrolledFaces.Should().Contain("John");
        enrolledFaces.Should().Contain("Jane");
        enrolledFaces.Should().Contain("Bob");
    }

    [Fact]
    public void GetEnrolledFaces_WhenNoFacesEnrolled_ReturnsEmptyList()
    {
        // arrange
        var service = new FaceRecognitionService(_loggerMock.Object);

        // act
        var enrolledFaces = service.GetEnrolledFaces().ToList();

        // assert
        enrolledFaces.Should().BeEmpty();
    }
}

public class FaceRecognitionResultTests
{
    [Fact]
    public void RecognitionResult_DefaultValues_AreCorrect()
    {
        // arrange & act
        var result = new RecognitionResult();

        // assert
        result.Type.Should().Be(default(RecognitionType));
        result.Name.Should().BeEmpty();
        result.Confidence.Should().Be(0);
    }

    [Fact]
    public void RecognitionResult_CanSetFaceProperties()
    {
        // arrange & act
        var result = new RecognitionResult
        {
            Type = RecognitionType.Face,
            Name = "TestUser",
            Confidence = 0.95
        };

        // assert
        result.Type.Should().Be(RecognitionType.Face);
        result.Name.Should().Be("TestUser");
        result.Confidence.Should().Be(0.95);
    }
}
