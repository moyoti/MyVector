using System.Collections.Generic;
using VectorVisionApp.Models;

namespace VectorVisionApp.Services;

public interface IFaceRecognitionService
{
    Task<IEnumerable<RecognitionResult>> RecognizeFacesAsync();
    Task EnrollFaceAsync(string name);
}
