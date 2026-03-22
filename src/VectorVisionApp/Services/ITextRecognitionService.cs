using VectorVisionApp.Models;

namespace VectorVisionApp.Services;

public interface ITextRecognitionService
{
    Task<RecognitionResult> RecognizeTextAsync();
}
