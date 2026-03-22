using Anki.Vector;
using Microsoft.Extensions.Logging;
using VectorVisionApp.Models;

namespace VectorVisionApp.Services;

public class VectorService : IVectorService, IDisposable
{
    private Robot? _robot;
    private readonly ILogger<VectorService> _logger;
    private readonly VectorConfig _config;
    private bool _isConnected;
    private bool _disposed;

    public bool IsConnected => _isConnected;

    public VectorService(ILogger<VectorService> logger, VectorConfig config)
    {
        _logger = logger;
        _config = config;
    }

    public async Task ConnectAsync()
    {
        if (_isConnected)
        {
            _logger.LogWarning("Already connected to Vector");
            return;
        }

        try
        {
            _logger.LogInformation("Connecting to Vector with serial {SerialNumber}...", _config.SerialNumber);

            // Robot.NewConnection is the correct API per Anki.Vector.SDK documentation
            _robot = await Robot.NewConnection(_config.SerialNumber);
            
            // Request control to enable behaviors
            await _robot.Control.RequestControl();
            
            _isConnected = true;
            _logger.LogInformation("Vector connected successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to Vector");
            throw;
        }
    }

    public async Task DisconnectAsync()
    {
        if (!_isConnected || _robot == null)
        {
            return;
        }

        try
        {
            _logger.LogInformation("Disconnecting from Vector...");
            await _robot.Control.ReleaseControl();
            _robot.Dispose();
            _isConnected = false;
            _logger.LogInformation("Vector disconnected");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disconnecting from Vector");
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        
        if (_isConnected)
        {
            DisconnectAsync().GetAwaiter().GetResult();
        }
        _robot?.Dispose();
        _disposed = true;
    }
}
