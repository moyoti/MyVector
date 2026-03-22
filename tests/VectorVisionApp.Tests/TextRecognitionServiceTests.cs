using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Models;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class TextRecognitionServiceTests
{
    private readonly Mock<ILogger<TextRecognitionService>> _loggerMock;
    private readonly OcrConfig _config;

    public TextRecognitionServiceTests()
    {
        _loggerMock = new Mock<ILogger<TextRecognitionService>>();
        _config = new OcrConfig
        {
            Provider = "AzureVision",
            AzureVisionKey = "test-key",
            AzureVisionEndpoint = "https://test.cognitiveservices.azure.com/"
        };
    }

    [Fact]
    public async Task RecognizeTextAsync_ReturnsEmptyResult()
    {
        // arrange
        var service = new TextRecognitionService(_loggerMock.Object, _config);

        // act
        var result = await service.RecognizeTextAsync();

        // assert
        result.Should().NotBeNull();
        result.Type.Should().Be(RecognitionType.Text);
        result.Text.Should().BeEmpty();
    }

    [Fact]
    public async Task RecognizeTextAsync_LogsProviderInfo()
    {
        // arrange
        var service = new TextRecognitionService(_loggerMock.Object, _config);

        // act
        await service.RecognizeTextAsync();

        // assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("AzureVision")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task RecognizeTextFromImageAsync_WithValidBytes_ReturnsResult()
    {
        // arrange
        var service = new TextRecognitionService(_loggerMock.Object, _config);
        var imageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47 }; // PNG header

        // act
        var result = await service.RecognizeTextFromImageAsync(imageBytes);

        // assert
        result.Should().NotBeNull();
        result.Type.Should().Be(RecognitionType.Text);
    }

    [Fact]
    public async Task RecognizeTextFromImageAsync_WithNullBytes_ThrowsArgumentException()
    {
        // arrange
        var service = new TextRecognitionService(_loggerMock.Object, _config);

        // act & assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.RecognizeTextFromImageAsync(null!));
    }

    [Fact]
    public async Task RecognizeTextFromImageAsync_WithEmptyBytes_ThrowsArgumentException()
    {
        // arrange
        var service = new TextRecognitionService(_loggerMock.Object, _config);
        var emptyBytes = Array.Empty<byte>();

        // act & assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.RecognizeTextFromImageAsync(emptyBytes));
    }

    [Fact]
    public async Task RecognizeTextFromImageAsync_WithValidBytes_LogsImageSize()
    {
        // arrange
        var service = new TextRecognitionService(_loggerMock.Object, _config);
        var imageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A };

        // act
        await service.RecognizeTextFromImageAsync(imageBytes);

        // assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("6 bytes")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void TextRecognitionService_ImplementsITextRecognitionService()
    {
        // arrange & act
        var service = new TextRecognitionService(_loggerMock.Object, _config);

        // assert
        service.Should().BeAssignableTo<ITextRecognitionService>();
    }

    [Fact]
    public void OcrConfig_HasCorrectDefaults()
    {
        // arrange & act
        var config = new OcrConfig();

        // assert
        config.Provider.Should().Be("AzureVision");
        config.AzureVisionKey.Should().BeEmpty();
        config.AzureVisionEndpoint.Should().BeEmpty();
        config.OpenAIKey.Should().BeEmpty();
    }

    [Fact]
    public void OcrConfig_CanSetCustomValues()
    {
        // arrange & act
        var config = new OcrConfig
        {
            Provider = "OpenAI",
            AzureVisionKey = "azure-key",
            OpenAIKey = "sk-openai"
        };

        // assert
        config.Provider.Should().Be("OpenAI");
        config.AzureVisionKey.Should().Be("azure-key");
        config.OpenAIKey.Should().Be("sk-openai");
    }
}
