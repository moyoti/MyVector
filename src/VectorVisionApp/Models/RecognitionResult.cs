namespace VectorVisionApp.Models;

public enum RecognitionType
{
    Face,
    Object,
    Text
}

public class RecognitionResult
{
    public RecognitionType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public double DistanceMm { get; set; }
    public string Text { get; set; } = string.Empty;
    public double Confidence { get; set; }
}
