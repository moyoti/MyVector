using Microsoft.Extensions.Configuration;
using VectorVisionApp.Models;

namespace VectorVisionApp.Tests;

public class TestFixture
{
    public static IConfiguration CreateTestConfiguration()
    {
        var testConfig = new Dictionary<string, string?>
        {
            ["Vector:IpAddress"] = "192.168.1.100",
            ["Vector:SerialNumber"] = "TEST123",
            ["Vector:Name"] = "TestVector",
            ["Vector:EscalatedPermissions"] = "true",
            ["Ocr:Provider"] = "AzureVision",
            ["Voice:Volume"] = "0.8",
            ["Voice:Speed"] = "1.0"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(testConfig)
            .Build();
    }

    public static AppConfig LoadAppConfig()
    {
        var config = new AppConfig();
        CreateTestConfiguration().Bind(config);
        return config;
    }
}
