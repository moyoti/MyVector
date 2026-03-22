using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using VectorVisionApp.Models;
using VectorVisionApp.Services;

class Program
{
    private static IServiceProvider? _serviceProvider;
    private static IVectorService? _vectorService;
    private static IFaceRecognitionService? _faceService;
    private static IObjectDetectionService? _objectService;
    private static ITextRecognitionService? _textService;
    private static IVoiceFeedbackService? _voiceService;
    private static AppConfig? _appConfig;

    static async Task<int> Main(string[] args)
    {
        Console.WriteLine("Vector Vision App Starting...");
        
        // Parse command line arguments
        var mode = ParseMode(args);
        
        // Setup configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        _appConfig = new AppConfig();
        configuration.Bind(_appConfig);

        Console.WriteLine($"Running in {mode} mode");
        Console.WriteLine($"Vector IP: {_appConfig.Vector.IpAddress}");

        try
        {
            // Setup services
            await SetupServicesAsync();

            // Main loop based on mode
            await RunModeAsync(mode);

            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
            return 1;
        }
        finally
        {
            // Cleanup
            if (_vectorService != null)
            {
                await _vectorService.DisconnectAsync();
            }
        }
    }

    private static async Task SetupServicesAsync()
    {
        Console.WriteLine("Initializing services...");
        
        // Note: In real implementation, these would be injected via DI
        // For now, using placeholder services
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        
        var vectorLogger = loggerFactory.CreateLogger<VectorService>();
        var faceLogger = loggerFactory.CreateLogger<FaceRecognitionService>();
        var objectLogger = loggerFactory.CreateLogger<ObjectDetectionService>();
        var textLogger = loggerFactory.CreateLogger<TextRecognitionService>();
        var voiceLogger = loggerFactory.CreateLogger<VoiceFeedbackService>();

        // Create services (placeholder implementations for now)
        _voiceService = new VoiceFeedbackService(voiceLogger);
        _faceService = new FaceRecognitionService(faceLogger);
        _objectService = new ObjectDetectionService(objectLogger);
        _textService = new TextRecognitionService(textLogger, _appConfig!.Ocr);

        Console.WriteLine("Services initialized.");
    }

    private static async Task RunModeAsync(string mode)
    {
        switch (mode.ToLower())
        {
            case "face":
                await RunFaceModeAsync();
                break;
            case "object":
                await RunObjectModeAsync();
                break;
            case "text":
                await RunTextModeAsync();
                break;
            case "all":
            default:
                await RunAllModeAsync();
                break;
        }
    }

    private static async Task RunFaceModeAsync()
    {
        Console.WriteLine("Face Recognition Mode - Press Ctrl+C to exit");
        Console.WriteLine("Looking for faces...");

        while (true)
        {
            try
            {
                var faces = await _faceService!.RecognizeFacesAsync();
                var faceList = faces.ToList();
                
                if (faceList.Any())
                {
                    foreach (var face in faceList)
                    {
                        Console.WriteLine($"Detected: {face.Name} (confidence: {face.Confidence:P0})");
                        var message = _voiceService!.GetVoiceMessage(face);
                        await _voiceService.SpeakAsync(message);
                    }
                }

                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await Task.Delay(1000);
            }
        }
    }

    private static async Task RunObjectModeAsync()
    {
        Console.WriteLine("Object Detection Mode - Press Ctrl+C to exit");
        Console.WriteLine("Looking for objects...");

        while (true)
        {
            try
            {
                var objects = await _objectService!.DetectObjectsAsync();
                var objectList = objects.ToList();
                
                if (objectList.Any())
                {
                    foreach (var obj in objectList)
                    {
                        Console.WriteLine($"Detected: {obj.Label} at {obj.DistanceMm:F0}mm");
                        var message = _voiceService!.GetVoiceMessage(obj);
                        await _voiceService.SpeakAsync(message);
                    }
                }

                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await Task.Delay(1000);
            }
        }
    }

    private static async Task RunTextModeAsync()
    {
        Console.WriteLine("Text Recognition Mode - Press Ctrl+C to exit");
        Console.WriteLine("Point camera at text...");

        while (true)
        {
            try
            {
                var result = await _textService!.RecognizeTextAsync();
                
                if (!string.IsNullOrEmpty(result.Text))
                {
                    Console.WriteLine($"Recognized text: {result.Text}");
                    var message = _voiceService!.GetVoiceMessage(result);
                    await _voiceService.SpeakAsync(message);
                }

                await Task.Delay(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await Task.Delay(2000);
            }
        }
    }

    private static async Task RunAllModeAsync()
    {
        Console.WriteLine("All Modes - Press Ctrl+C to exit");
        Console.WriteLine("Running all recognition modes...");

        while (true)
        {
            try
            {
                // Run all recognitions concurrently
                var faceTask = _faceService!.RecognizeFacesAsync();
                var objectTask = _objectService!.DetectObjectsAsync();
                var textTask = _textService!.RecognizeTextAsync();

                await Task.WhenAll(faceTask, objectTask, textTask);

                var faces = faceTask.Result.ToList();
                var objects = objectTask.Result.ToList();
                var text = textTask.Result;

                if (faces.Any())
                {
                    foreach (var face in faces)
                    {
                        Console.WriteLine($"Face: {face.Name}");
                        var message = _voiceService!.GetVoiceMessage(face);
                        await _voiceService.SpeakAsync(message);
                    }
                }

                if (objects.Any())
                {
                    foreach (var obj in objects)
                    {
                        Console.WriteLine($"Object: {obj.Label} at {obj.DistanceMm:F0}mm");
                        var message = _voiceService!.GetVoiceMessage(obj);
                        await _voiceService.SpeakAsync(message);
                    }
                }

                if (!string.IsNullOrEmpty(text.Text))
                {
                    Console.WriteLine($"Text: {text.Text}");
                    var message = _voiceService!.GetVoiceMessage(text);
                    await _voiceService.SpeakAsync(message);
                }

                await Task.Delay(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await Task.Delay(2000);
            }
        }
    }

    private static string ParseMode(string[] args)
    {
        foreach (var arg in args)
        {
            if (arg.StartsWith("--mode="))
            {
                return arg.Substring(7);
            }
        }
        return "all";
    }
}
