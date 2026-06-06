

using SystemMonitor.Interfaces;
using SystemMonitor.Models;

namespace SystemMonitor.Services
{
    public class MonitorService
    {
        private readonly ISystemMonitor _monitor;

        private readonly IEnumerable<IMonitorPlugin> _plugins;

        private readonly MonitorSettings _settings;

        public MonitorService(
            ISystemMonitor monitor,
            IEnumerable<IMonitorPlugin> plugins,
            MonitorSettings settings)
        {
            _monitor  = monitor;
            _plugins  = plugins;
            _settings = settings;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("      SYSTEM MONITOR — Starting up...       ");
            Console.WriteLine("==============================================");
            Console.WriteLine($"Checking every {_settings.IntervalSeconds} seconds.");
            Console.WriteLine("Press Ctrl+C to stop.\n");

            // Keep running until cancelled (i.e., user presses Ctrl+C)
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    SystemStats stats = await _monitor.GetStats();

                    PrintStats(stats);

                    foreach (var plugin in _plugins)
                    {
                        try
                        {
                            await plugin.OnDataCollected(stats);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Plugin:{plugin.PluginName}] Error: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[MonitorService] Error collecting stats: {ex.Message}");
                }

                try
                {
                    await Task.Delay(_settings.IntervalSeconds * 1000, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }

            Console.WriteLine("\nMonitor stopped. Goodbye!");
        }

        private void PrintStats(SystemStats stats)
        {
            // Draw a separator line to make each reading easy to see
            Console.WriteLine("\n----------------------------------------------");
            Console.WriteLine($"  Time : {stats.Timestamp:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"  CPU  : {stats.CpuUsagePercent,6:F2} %");
            Console.WriteLine($"  RAM  : {stats.RamUsedMB,10:F0} MB used / {stats.RamTotalMB:F0} MB total");
            Console.WriteLine($"  Disk : {stats.DiskUsedMB,10:F0} MB used / {stats.DiskTotalMB:F0} MB total");
            Console.WriteLine("----------------------------------------------");
        }
    }
}
