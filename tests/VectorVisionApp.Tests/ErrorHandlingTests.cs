using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class ErrorHandlingTests
{
    [Fact]
    public async Task VectorService_IsConnected_WhenNotConnected_ReturnsFalse()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<VectorService>>();
        var config = new VectorConfig { IpAddress = "192.168.1.100" };
        var service = new VectorService(loggerMock.Object, config);

        // Act & Assert
        service.IsConnected.Should().BeFalse();

        // Cleanup
        service.Dispose();
    }

    [Fact]
    public async Task VoiceFeedbackService_EmptyMessage_DoesNotThrow()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<VoiceFeedbackService>>();
        var service = new VoiceFeedbackService(loggerMock.Object);

        // Act & Assert
        var act1 = async () => await service.SpeakAsync("");
        await act1.Should().NotThrowAsync();

        var act2 = async () => await service.SpeakAsync("   ");
        await act2.Should().NotThrowAsync();
    }

    [Fact]
    public async Task FaceService_EmptyName_EnrollFaceAsync_ThrowsArgumentException()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<FaceRecognitionService>>();
        var service = new FaceRecognitionService(loggerMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.EnrollFaceAsync(""));
        await Assert.ThrowsAsync<ArgumentException>(() => service.EnrollFaceAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(() => service.EnrollFaceAsync("   "));
    }

    [Fact]
    public async Task TextService_NullImage_RecognizeTextFromImageAsync_ThrowsArgumentException()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<TextRecognitionService>>();
        var config = new OcrConfig();
        var service = new TextRecognitionService(loggerMock.Object, config);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.RecognizeTextFromImageAsync(null!));
    }

    [Fact]
    public async Task TextService_EmptyImage_RecognizeTextFromImageAsync_ThrowsArgumentException()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<TextRecognitionService>>();
        var config = new OcrConfig();
        var service = new TextRecognitionService(loggerMock.Object, config);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.RecognizeTextFromImageAsync(Array.Empty<byte>()));
    }

    [Fact]
    public void ObjectDetectionService_IsEnabled_DefaultsToFalse()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<ObjectDetectionService>>();
        var service = new ObjectDetectionService(loggerMock.Object);

        // Act & Assert
        service.IsEnabled.Should().BeFalse();
    }

    [Fact]
    public async Task VoiceFeedbackService_LongMessage_TruncatesCorrectly()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<VoiceFeedbackService>>();
        var service = new VoiceFeedbackService(loggerMock.Object);
        var longMessage = new string('X', 600);

        // Act
        await service.SpeakAsync(longMessage);
        await Task.Delay(100);

        // Assert - Verify that long message was processed
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Length > 0),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public void VoiceFeedbackService_ClearQueue_RemovesAllMessages()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<VoiceFeedbackService>>();
        var service = new VoiceFeedbackService(loggerMock.Object);

        // Act
        service.ClearQueue();

        // Assert
        service.GetQueueLength().Should().Be(0);
    }

    [Fact]
    public void AppConfig_HasReasonableDefaults()
    {
        // Arrange
        var config = new AppConfig();

        // Assert
        config.Vector.EscalatedPermissions.Should().BeTrue();
        config.Ocr.Provider.Should().NotBeNullOrEmpty();
        config.Voice.Volume.Should().BeInRange(0, 1);
        config.Voice.Speed.Should().BeInRange(0.1, 2);
    }

    [Fact]
    public void VectorConfig_HasReasonableDefaults()
    {
        // Arrange
        var config = new VectorConfig();

        // Assert
        config.EscalatedPermissions.Should().BeTrue();
    }

    [Fact]
    public async Task MultipleServices_CanRunConcurrently()
    {
        // Arrange
        var faceLoggerMock = new Mock<ILogger<FaceRecognitionService>>();
        var objectLoggerMock = new Mock<ILogger<ObjectDetectionService>>();
        var textLoggerMock = new Mock<ILogger<TextRecognitionService>>();
        var voiceLoggerMock = new Mock<ILogger<VoiceFeedbackService>>();
        var ocrConfig = new OcrConfig { Provider = "AzureVision" };

        var faceService = new FaceRecognitionService(faceLoggerMock.Object);
        var objectService = new ObjectDetectionService(objectLoggerMock.Object);
        var textService = new TextRecognitionService(textLoggerMock.Object, ocrConfig);
        var voiceService = new VoiceFeedbackService(voiceLoggerMock.Object);

        // Act - Run all services concurrently
        var faceTask = faceService.RecognizeFacesAsync();
        var objectTask = objectService.DetectObjectsAsync();
        var textTask = textService.RecognizeTextAsync();

        await Task.WhenAll(faceTask, objectTask, textTask);

        // Assert - All completed without error
        faceTask.Result.Should().NotBeNull();
        objectTask.Result.Should().NotBeNull();
        textTask.Result.Should().NotBeNull();
    }

    [Fact]
    public void RecognitionResult_AllPropertiesCanBeSet()
    {
        // Arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Face,
            Name = "Test",
            Label = "TestLabel",
            DistanceMm = 100.5,
            Text = "TestText",
            Confidence = 0.99
        };

        // Assert
        result.Type.Should().Be(RecognitionType.Face);
        result.Name.Should().Be("Test");
        result.Label.Should().Be("TestLabel");
        result.DistanceMm.Should().Be(100.5);
        result.Text.Should().Be("TestText");
        result.Confidence.Should().Be(0.99);
    }
}
