namespace VectorVisionApp.Services;

public interface IVectorService
{
    Task ConnectAsync();
    Task DisconnectAsync();
    bool IsConnected { get; }
}
