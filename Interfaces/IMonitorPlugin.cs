using SystemMonitor.Models;

namespace SystemMonitor.Interfaces
{
    public interface IMonitorPlugin
    {
        Task OnDataCollected(SystemStats stats);
        string PluginName { get; }
    }
}
