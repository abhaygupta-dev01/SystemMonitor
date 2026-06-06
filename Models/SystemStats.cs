namespace SystemMonitor.Models
{
    public class SystemStats
    {
        public double CpuUsagePercent { get; set; }
        public double RamUsedMB { get; set; }
        public double RamTotalMB { get; set; }
        public double DiskUsedMB { get; set; }
        public double DiskTotalMB { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
