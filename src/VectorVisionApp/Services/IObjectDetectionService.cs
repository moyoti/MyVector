using System.Collections.Generic;
using VectorVisionApp.Models;

namespace VectorVisionApp.Services;

public interface IObjectDetectionService
{
    Task<IEnumerable<RecognitionResult>> DetectObjectsAsync();
}
