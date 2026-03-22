using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class IntegrationTests
{
    [Fact]
    public void AllServices_CanBeInstantiated()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<VectorService>>();
        var faceLoggerMock = new Mock<ILogger<FaceRecognitionService>>();
        var objectLoggerMock = new Mock<ILogger<ObjectDetectionService>>();
        var textLoggerMock = new Mock<ILogger<TextRecognitionService>>();
        var voiceLoggerMock = new Mock<ILogger<VoiceFeedbackService>>();
        var config = new VectorConfig { IpAddress = "192.168.1.100" };
        var ocrConfig = new OcrConfig { Provider = "AzureVision" };

        // Act
        var vectorService = new VectorService(loggerMock.Object, config);
        var faceService = new FaceRecognitionService(faceLoggerMock.Object);
        var objectService = new ObjectDetectionService(objectLoggerMock.Object);
        var textService = new TextRecognitionService(textLoggerMock.Object, ocrConfig);
        var voiceService = new VoiceFeedbackService(voiceLoggerMock.Object);

        // Assert
        vectorService.Should().NotBeNull();
        faceService.Should().NotBeNull();
        objectService.Should().NotBeNull();
        textService.Should().NotBeNull();
        voiceService.Should().NotBeNull();
        
        // Cleanup
        vectorService.Dispose();
    }

    [Fact]
    public async Task VoiceService_CanFormatRecognitionResults()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<VoiceFeedbackService>>();
        var voiceService = new VoiceFeedbackService(loggerMock.Object);

        // Act & Assert - Face (with high confidence)
        var faceResult = new RecognitionResult { Type = RecognitionType.Face, Name = "John", Confidence = 0.95 };
        var faceMessage = voiceService.GetVoiceMessage(faceResult);
        faceMessage.Should().Be("I see John!");

        // Act & Assert - Object
        var objectResult = new RecognitionResult { Type = RecognitionType.Object, Label = "Cube", DistanceMm = 150 };
        var objectMessage = voiceService.GetVoiceMessage(objectResult);
        objectMessage.Should().Contain("Cube");
        objectMessage.Should().Contain("150");

        // Act & Assert - Text
        var textResult = new RecognitionResult { Type = RecognitionType.Text, Text = "HELLO" };
        var textMessage = voiceService.GetVoiceMessage(textResult);
        textMessage.Should().Contain("HELLO");
    }

    [Fact]
    public async Task AllServices_CanRunInSequence()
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

        // Act - Run all services in sequence (simulating multi-mode operation)
        var faces = await faceService.RecognizeFacesAsync();
        var objects = await objectService.DetectObjectsAsync();
        var text = await textService.RecognizeTextAsync();

        // Assert - All return results without errors
        faces.Should().NotBeNull();
        objects.Should().NotBeNull();
        text.Should().NotBeNull();
        text.Type.Should().Be(RecognitionType.Text);
    }

    [Fact]
    public void AppConfig_BindsCorrectly()
    {
        // Arrange
        var config = new AppConfig
        {
            Vector = new VectorConfig
            {
                IpAddress = "192.168.1.100",
                SerialNumber = "TEST123",
                Name = "TestVector"
            },
            Ocr = new OcrConfig
            {
                Provider = "AzureVision",
                AzureVisionKey = "key123"
            },
            Voice = new VoiceConfig
            {
                Volume = 0.8,
                Speed = 1.0
            }
        };

        // Assert
        config.Vector.IpAddress.Should().Be("192.168.1.100");
        config.Vector.SerialNumber.Should().Be("TEST123");
        config.Ocr.Provider.Should().Be("AzureVision");
        config.Voice.Volume.Should().Be(0.8);
    }

    [Fact]
    public void RecognitionType_HasAllExpectedValues()
    {
        // Arrange & Act
        var types = Enum.GetValues<RecognitionType>();

        // Assert
        types.Should().Contain(RecognitionType.Face);
        types.Should().Contain(RecognitionType.Object);
        types.Should().Contain(RecognitionType.Text);
    }

    [Fact]
    public async Task FaceService_EnrollAndRecognize_WorkTogether()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<FaceRecognitionService>>();
        var service = new FaceRecognitionService(loggerMock.Object);

        // Act
        await service.EnrollFaceAsync("John");
        await service.EnrollFaceAsync("Jane");
        
        var enrolled = service.GetEnrolledFaces().ToList();
        var faces = await service.RecognizeFacesAsync();

        // Assert
        enrolled.Should().HaveCount(2);
        enrolled.Should().Contain("John");
        enrolled.Should().Contain("Jane");
        faces.Should().BeEmpty(); // No actual faces detected in mock
    }
}
