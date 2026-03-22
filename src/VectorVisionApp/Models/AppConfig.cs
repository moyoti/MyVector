namespace VectorVisionApp.Models;

public class AppConfig
{
    public VectorConfig Vector { get; set; } = new();
    public OcrConfig Ocr { get; set; } = new();
    public VoiceConfig Voice { get; set; } = new();
}

public class VectorConfig
{
    public string IpAddress { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool EscalatedPermissions { get; set; } = true;
}

public class OcrConfig
{
    public string Provider { get; set; } = "AzureVision";
    public string AzureVisionKey { get; set; } = string.Empty;
    public string AzureVisionEndpoint { get; set; } = string.Empty;
    public string OpenAIKey { get; set; } = string.Empty;
}

public class VoiceConfig
{
    public double Volume { get; set; } = 1.0;
    public double Speed { get; set; } = 1.0;
}
