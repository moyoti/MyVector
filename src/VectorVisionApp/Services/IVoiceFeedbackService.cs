using VectorVisionApp.Models;

namespace VectorVisionApp.Services;

public interface IVoiceFeedbackService
{
    Task SpeakAsync(string message);
    string GetVoiceMessage(RecognitionResult result);
}
