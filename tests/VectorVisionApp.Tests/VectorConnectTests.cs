using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VectorVisionApp.Services;
using Xunit;

namespace VectorVisionApp.Tests;

public class VectorConnectTests
{
    [Fact]
    public async Task VectorService_WhenNotConnected_IsConnectedIsFalse()
    {
        // arrange
        var loggerMock = new Mock<ILogger<VectorService>>();
        var config = new VectorVisionApp.Models.VectorConfig
        {
            IpAddress = "192.168.1.100",
            SerialNumber = "TEST123",
            Name = "TestVector"
        };
        var service = new VectorService(loggerMock.Object, config);

        // act & assert
        service.IsConnected.Should().BeFalse();
        
        // cleanup
        service.Dispose();
    }

    [Fact]
    public void VectorConfig_HasCorrectDefaults()
    {
        // arrange & act
        var config = new VectorVisionApp.Models.VectorConfig();

        // assert
        config.IpAddress.Should().BeEmpty();
        config.SerialNumber.Should().BeEmpty();
        config.Name.Should().BeEmpty();
        config.EscalatedPermissions.Should().BeTrue();
    }

    [Fact]
    public void VectorConfig_CanSetProperties()
    {
        // arrange & act
        var config = new VectorVisionApp.Models.VectorConfig
        {
            IpAddress = "192.168.1.50",
            SerialNumber = "ABC123",
            Name = "MyVector",
            EscalatedPermissions = false
        };

        // assert
        config.IpAddress.Should().Be("192.168.1.50");
        config.SerialNumber.Should().Be("ABC123");
        config.Name.Should().Be("MyVector");
        config.EscalatedPermissions.Should().BeFalse();
    }

    [Fact]
    public void VectorService_ImplementsIDisposable()
    {
        // arrange
        var loggerMock = new Mock<ILogger<VectorService>>();
        var config = new VectorVisionApp.Models.VectorConfig();

        // act
        var service = new VectorService(loggerMock.Object, config);

        // assert
        service.Should().BeAssignableTo<IDisposable>();
        
        // cleanup
        service.Dispose();
    }
}
