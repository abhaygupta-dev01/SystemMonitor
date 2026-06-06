namespace SystemMonitor.Models
{
    public class MonitorSettings
    {
        public int IntervalSeconds { get; set; } = 5;

        public string ApiEndpointUrl { get; set; } = "";

        public string LogFilePath { get; set; } = "system_log.txt";
    }
}
