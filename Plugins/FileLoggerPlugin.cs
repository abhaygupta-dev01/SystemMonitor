using SystemMonitor.Interfaces;
using SystemMonitor.Models;

namespace SystemMonitor.Plugins
{
    public class FileLoggerPlugin : IMonitorPlugin
    {
        public string PluginName => "FileLogger";

        private readonly string _filePath;

        public FileLoggerPlugin(string filePath)
        {
            _filePath = filePath;
        }

        public async Task OnDataCollected(SystemStats stats)
        {
            try
            {
                string logLine = $"[{stats.Timestamp:yyyy-MM-dd HH:mm:ss}] " +
                                 $"CPU: {stats.CpuUsagePercent:F2}% | " +
                                 $"RAM: {stats.RamUsedMB:F2} / {stats.RamTotalMB:F2} MB | " +
                                 $"Disk: {stats.DiskUsedMB:F2} / {stats.DiskTotalMB:F2} MB";

                await File.AppendAllTextAsync(_filePath, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{PluginName}] ERROR writing to file: {ex.Message}");
            }
        }
    }
}
