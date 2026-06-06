using SystemMonitor.Models;

namespace SystemMonitor.Interfaces
{
    public interface ISystemMonitor
    {
        // Collect and return current CPU/RAM/Disk numbers
        Task<SystemStats> GetStats();
    }
}
