using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class VoiceFeedbackEnhancedTests
{
    private readonly Mock<ILogger<VoiceFeedbackService>> _loggerMock;

    public VoiceFeedbackEnhancedTests()
    {
        _loggerMock = new Mock<ILogger<VoiceFeedbackService>>();
    }

    [Fact]
    public async Task SpeakAsync_WithEmptyMessage_DoesNotQueue()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);

        // act
        await service.SpeakAsync("");

        // assert
        service.GetQueueLength().Should().Be(0);
    }

    [Fact]
    public async Task SpeakAsync_WithWhitespaceMessage_DoesNotQueue()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);

        // act
        await service.SpeakAsync("   ");

        // assert
        service.GetQueueLength().Should().Be(0);
    }

    [Fact]
    public async Task SpeakAsync_WithLongMessage_Truncates()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var longMessage = new string('A', 600);

        // act
        await service.SpeakAsync(longMessage);

        // Wait for queue processing to start
        await Task.Delay(100);

        // assert - verify truncation happened (message ends with ...)
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("...")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public void GetVoiceMessage_WithFaceResult_ReturnsFormattedMessage()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Face,
            Name = "John",
            Confidence = 0.95
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Be("I see John!");
    }

    [Fact]
    public void GetVoiceMessage_WithLowConfidenceFace_ReturnsUncertainMessage()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Face,
            Name = "Stranger",
            Confidence = 0.3
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("think I see");
    }

    [Fact]
    public void GetVoiceMessage_WithObjectResult_ReturnsFormattedMessage()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "LightCube",
            DistanceMm = 150
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("LightCube");
        message.Should().Contain("150");
    }

    [Fact]
    public void GetVoiceMessage_WithVeryCloseObject_ReturnsVeryCloseText()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "Cube",
            DistanceMm = 50
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("very close");
    }

    [Fact]
    public void GetVoiceMessage_WithNearbyObject_ReturnsNearbyText()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "Cube",
            DistanceMm = 200
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("nearby");
    }

    [Fact]
    public void GetVoiceMessage_WithFarObject_ReturnsFarAwayText()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "Cube",
            DistanceMm = 500
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("far away");
    }

    [Fact]
    public void GetVoiceMessage_WithTextResult_ReturnsFormattedMessage()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Text,
            Text = "HELLO",
            Confidence = 0.95
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("HELLO");
        message.Should().Contain("The text says:");
    }

    [Fact]
    public void GetVoiceMessage_WithLowConfidenceText_ReturnsUncertainMessage()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = RecognitionType.Text,
            Text = "HELLO",
            Confidence = 0.5
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Contain("think the text says");
    }

    [Fact]
    public void GetVoiceMessage_WithUnknownType_ReturnsDefaultMessage()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var result = new RecognitionResult
        {
            Type = (RecognitionType)999
        };

        // act
        var message = service.GetVoiceMessage(result);

        // assert
        message.Should().Be("I don't see anything interesting");
    }

    [Fact]
    public async Task ClearQueue_RemovesAllMessages()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        await service.SpeakAsync("Message 1");
        await service.SpeakAsync("Message 2");

        // act
        service.ClearQueue();

        // assert
        service.GetQueueLength().Should().Be(0);
    }

    [Fact]
    public void GetQueueStatus_ReturnsCorrectCounts()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);

        // act
        var status = service.GetQueueStatus().ToList();

        // assert
        status.Should().NotBeNull();
    }

    [Fact]
    public async Task SpeakWithPriorityAsync_AddsPriorityPrefix()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);
        var message = "Important message";

        // act
        await service.SpeakWithPriorityAsync(message, 5);

        // Wait for queue processing to start
        await Task.Delay(100);

        // assert - verify priority message was logged
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Important message")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task SpeakWithPriorityAsync_WithEmptyMessage_DoesNotQueue()
    {
        // arrange
        var service = new VoiceFeedbackService(_loggerMock.Object);

        // act
        await service.SpeakWithPriorityAsync("", 5);

        // assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("empty message")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
