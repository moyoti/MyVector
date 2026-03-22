using FluentAssertions;
using Microsoft.Extensions.Configuration;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class VectorServiceTests
{
    [Fact]
    public void AppConfig_LoadsCorrectly()
    {
        // arrange & act
        var config = TestFixture.LoadAppConfig();

        // assert
        config.Vector.IpAddress.Should().Be("192.168.1.100");
        config.Vector.SerialNumber.Should().Be("TEST123");
        config.Vector.Name.Should().Be("TestVector");
        config.Vector.EscalatedPermissions.Should().BeTrue();
    }

    [Fact]
    public void AppConfig_VoiceSettings_HaveDefaults()
    {
        // arrange & act
        var config = TestFixture.LoadAppConfig();

        // assert
        config.Voice.Volume.Should().Be(0.8);
        config.Voice.Speed.Should().Be(1.0);
    }

    [Fact]
    public void AppConfig_OcrSettings_DefaultProvider()
    {
        // arrange & act
        var config = TestFixture.LoadAppConfig();

        // assert
        config.Ocr.Provider.Should().Be("AzureVision");
    }
}

public class RecognitionResultTests
{
    [Fact]
    public void RecognitionResult_FaceType_HasCorrectProperties()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Face,
            Name = "John",
            Confidence = 0.95
        };

        // assert
        result.Type.Should().Be(RecognitionType.Face);
        result.Name.Should().Be("John");
        result.Confidence.Should().Be(0.95);
    }

    [Fact]
    public void RecognitionResult_ObjectType_HasCorrectProperties()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Object,
            Label = "LightCube",
            DistanceMm = 150.5
        };

        // assert
        result.Type.Should().Be(RecognitionType.Object);
        result.Label.Should().Be("LightCube");
        result.DistanceMm.Should().Be(150.5);
    }

    [Fact]
    public void RecognitionResult_TextType_HasCorrectProperties()
    {
        // arrange
        var result = new RecognitionResult
        {
            Type = RecognitionType.Text,
            Text = "HELLO",
            Confidence = 0.99
        };

        // assert
        result.Type.Should().Be(RecognitionType.Text);
        result.Text.Should().Be("HELLO");
        result.Confidence.Should().Be(0.99);
    }
}
