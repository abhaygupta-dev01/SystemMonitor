using System.Diagnostics;
using System.Runtime.InteropServices;
using SystemMonitor.Interfaces;
using SystemMonitor.Models;

namespace SystemMonitor.Monitors
{
    public class WindowsSystemMonitor : ISystemMonitor
    {
        public Task<SystemStats> GetStats()
        {
            return Task.Run(() =>
            {
                double cpu = GetCpuUsage();

                (double ramUsed, double ramTotal) = GetRamInfo();

                (double diskUsed, double diskTotal) = GetDiskInfo();

                return new SystemStats
                {
                    CpuUsagePercent = Math.Round(cpu, 2),
                    RamUsedMB       = Math.Round(ramUsed, 2),
                    RamTotalMB      = Math.Round(ramTotal, 2),
                    DiskUsedMB      = Math.Round(diskUsed, 2),
                    DiskTotalMB     = Math.Round(diskTotal, 2),
                    Timestamp       = DateTime.Now
                };
            });
        }

        // ---- CPU ----
        private double GetCpuUsage()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    using var counter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                    counter.NextValue();    // first call always returns 0 — discard it (Windows behavior)
                    Thread.Sleep(500);      // wait 500ms for an accurate second reading
                    return counter.NextValue();
                }
                else
                {
                    // Linux: read CPU stats from /proc/stat (a special OS file)
                    return GetCpuUsageLinux();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Could not read CPU: {ex.Message}");
                return 0;
            }
        }

        private double GetCpuUsageLinux()
        {
            try
            {
                var line1 = File.ReadLines("/proc/stat").First();
                Thread.Sleep(1000);
                var line2 = File.ReadLines("/proc/stat").First();

                var parts1 = line1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var parts2 = line2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                long total1 = parts1.Skip(1).Sum(x => long.Parse(x));
                long total2 = parts2.Skip(1).Sum(x => long.Parse(x));
                long idle1  = long.Parse(parts1[4]);
                long idle2  = long.Parse(parts2[4]);

                long totalDiff = total2 - total1;
                long idleDiff  = idle2 - idle1;

                return totalDiff == 0 ? 0 : (1.0 - (double)idleDiff / totalDiff) * 100.0;
            }
            catch
            {
                return 0;
            }
        }

        // ---- RAM ----
        private (double used, double total) GetRamInfo()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    return GetRamInfoLinux();
                }

                var gcInfo  = GC.GetGCMemoryInfo();
                double totalMB = gcInfo.TotalAvailableMemoryBytes / 1024.0 / 1024.0;

                double usedMB = Environment.WorkingSet / 1024.0 / 1024.0;

                return (usedMB, totalMB > 0 ? totalMB : 8192);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Could not read RAM: {ex.Message}");
                return (0, 0);
            }
        }

        private (double used, double total) GetRamInfoLinux()
        {
            try
            {
                var lines = File.ReadAllLines("/proc/meminfo");
                double totalKB = 0, availableKB = 0;

                foreach (var line in lines)
                {
                    if (line.StartsWith("MemTotal:"))
                        totalKB = double.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
                    else if (line.StartsWith("MemAvailable:"))
                        availableKB = double.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
                }

                return ((totalKB - availableKB) / 1024.0, totalKB / 1024.0);
            }
            catch
            {
                return (0, 0);
            }
        }

        // ---- DISK ----
        private (double used, double total) GetDiskInfo()
        {
            try
            {
                DriveInfo? drive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady);
                if (drive == null) return (0, 0);

                double totalMB = drive.TotalSize / 1024.0 / 1024.0;
                double freeMB  = drive.AvailableFreeSpace / 1024.0 / 1024.0;
                double usedMB  = totalMB - freeMB;

                return (usedMB, totalMB);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Could not read Disk: {ex.Message}");
                return (0, 0);
            }
        }
    }
}
