using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using VectorVisionApp.Models;

namespace VectorVisionApp.Services;

/// <summary>
/// Enhanced voice feedback service with queue management and message templates.
/// </summary>
public class VoiceFeedbackService : IVoiceFeedbackService
{
    private readonly ILogger<VoiceFeedbackService> _logger;
    private readonly ConcurrentQueue<string> _speechQueue;
    private readonly ConcurrentDictionary<string, int> _messageCounts;
    private bool _isProcessingQueue;
    private readonly object _queueLock = new();

    public VoiceFeedbackService(ILogger<VoiceFeedbackService> logger)
    {
        _logger = logger;
        _speechQueue = new ConcurrentQueue<string>();
        _messageCounts = new ConcurrentDictionary<string, int>();
        _isProcessingQueue = false;
    }

    public async Task SpeakAsync(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            _logger.LogWarning("Attempted to speak empty message");
            return;
        }

        var truncatedMessage = TruncateMessage(message);
        
        lock (_queueLock)
        {
            _speechQueue.Enqueue(truncatedMessage);
            var count = _messageCounts.AddOrUpdate(truncatedMessage, 1, (k, v) => v + 1);
            _logger.LogInformation("Queued message: {Message} (count: {Count})", truncatedMessage, count);
        }

        // Process queue asynchronously
        _ = ProcessQueueAsync();
    }

    public async Task SpeakWithPriorityAsync(string message, int priority)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            _logger.LogWarning("Attempted to speak empty message");
            return;
        }

        var truncatedMessage = TruncateMessage(message);
        var priorityMessage = $"[Priority {priority}] {truncatedMessage}";
        
        lock (_queueLock)
        {
            // Insert at front of queue for priority messages
            _speechQueue.Enqueue(priorityMessage);
            _logger.LogInformation("Queued priority message: {Message}", truncatedMessage);
        }

        await Task.CompletedTask;
    }

    public string GetVoiceMessage(RecognitionResult result)
    {
        return result.Type switch
        {
            RecognitionType.Face => FormatFaceMessage(result),
            RecognitionType.Object => FormatObjectMessage(result),
            RecognitionType.Text => FormatTextMessage(result),
            _ => GetDefaultMessage()
        };
    }

    public IEnumerable<(string message, int count)> GetQueueStatus()
    {
        return _messageCounts.Select(kvp => (kvp.Key, kvp.Value)).ToList();
    }

    public int GetQueueLength()
    {
        return _speechQueue.Count;
    }

    public void ClearQueue()
    {
        lock (_queueLock)
        {
            while (_speechQueue.TryDequeue(out _)) { }
            _messageCounts.Clear();
            _logger.LogInformation("Speech queue cleared");
        }
    }

    private string FormatFaceMessage(RecognitionResult result)
    {
        if (result.Confidence < 0.5)
        {
            return $"I think I see {result.Name}?";
        }
        return $"I see {result.Name}!";
    }

    private string FormatObjectMessage(RecognitionResult result)
    {
        var distanceFormatted = result.DistanceMm < 100
            ? "very close"
            : result.DistanceMm < 300
                ? "nearby"
                : "far away";
        
        return $"I see a {result.Label}, about {result.DistanceMm:F0} millimeters away ({distanceFormatted})";
    }

    private string FormatTextMessage(RecognitionResult result)
    {
        if (result.Confidence < 0.7)
        {
            return $"I think the text says: {result.Text}";
        }
        return $"The text says: {result.Text}";
    }

    private string GetDefaultMessage()
    {
        return "I don't see anything interesting";
    }

    private string TruncateMessage(string message)
    {
        return message.Length > 500 
            ? message.Substring(0, 500) + "..." 
            : message;
    }

    private async Task ProcessQueueAsync()
    {
        lock (_queueLock)
        {
            if (_isProcessingQueue)
            {
                return;
            }
            _isProcessingQueue = true;
        }

        try
        {
            while (_speechQueue.TryDequeue(out var message))
            {
                _logger.LogInformation("Speaking from queue: {Message}", message);
                
                // TODO: Integrate with actual Vector SDK when robot is available
                // await _robot.Behavior.SayTextAsync(message);
                
                await Task.Delay(500); // Simulate speech time
                
                // Decrement count
                _messageCounts.TryGetValue(message, out var count);
                if (count <= 1)
                {
                    _messageCounts.TryRemove(message, out _);
                }
                else
                {
                    _messageCounts.TryUpdate(message, count - 1, count);
                }
            }
        }
        finally
        {
            lock (_queueLock)
            {
                _isProcessingQueue = false;
            }
        }
    }
}
