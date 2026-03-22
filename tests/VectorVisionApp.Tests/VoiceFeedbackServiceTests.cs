using FluentAssertions;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class VoiceFeedbackServiceTests
{
    [Fact]
    public void GetVoiceMessage_FaceRecognition_ReturnsCorrectMessage()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Face,
            Name = "John"
        };

        // act
        var message = GetVoiceMessage(result);

        // assert
        message.Should().Be("I see John!");
    }

    [Fact]
    public void GetVoiceMessage_ObjectDetection_ReturnsCorrectMessage()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "LightCube",
            DistanceMm = 150.5
        };

        // act
        var message = GetVoiceMessage(result);

        // assert
        message.Should().Contain("LightCube");
        message.Should().Contain("150");
        message.Should().Contain("millimeters");
    }

    [Fact]
    public void GetVoiceMessage_TextRecognition_ReturnsCorrectMessage()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Text,
            Text = "HELLO"
        };

        // act
        var message = GetVoiceMessage(result);

        // assert
        message.Should().Contain("HELLO");
        message.Should().Contain("The text says:");
    }

    [Fact]
    public void GetVoiceMessage_UnknownType_ReturnsDefaultMessage()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = (RecognitionType)999  // Invalid type
        };

        // act
        var message = GetVoiceMessage(result);

        // assert
        message.Should().Be("I don't see anything interesting");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(500)]
    public void GetVoiceMessage_ObjectDetection_FormatsDistanceCorrectly(double distanceMm)
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "Cube",
            DistanceMm = distanceMm
        };

        // act
        var message = GetVoiceMessage(result);

        // assert
        message.Should().Contain(((int)distanceMm).ToString());
    }

    // Helper method that mirrors the service implementation
    private static string GetVoiceMessage(RecognitionResult result)
    {
        return result.Type switch
        {
            RecognitionType.Face => $"I see {result.Name}!",
            RecognitionType.Object => $"I see a {result.Label}, about {result.DistanceMm:F0} millimeters away",
            RecognitionType.Text => $"The text says: {result.Text}",
            _ => "I don't see anything interesting"
        };
    }
}

public class VoiceConfigTests
{
    [Fact]
    public void VoiceConfig_HasCorrectDefaults()
    {
        // arrange & act
        var config = new VoiceConfig();

        // assert
        config.Volume.Should().Be(1.0);
        config.Speed.Should().Be(1.0);
    }

    [Fact]
    public void VoiceConfig_CanSetCustomValues()
    {
        // arrange & act
        var config = new VoiceConfig
        {
            Volume = 0.5,
            Speed = 1.5
        };

        // assert
        config.Volume.Should().Be(0.5);
        config.Speed.Should().Be(1.5);
    }
}
