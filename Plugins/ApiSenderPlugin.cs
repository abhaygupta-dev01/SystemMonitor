using System.Net.Http;
using System.Text;
using System.Text.Json;
using SystemMonitor.Interfaces;
using SystemMonitor.Models;

namespace SystemMonitor.Plugins
{
    public class ApiSenderPlugin : IMonitorPlugin
    {
        public string PluginName => "ApiSender";

        // HttpClient is the tool we use to send HTTP requests
        private readonly HttpClient _httpClient;

        // The URL to send the data to (comes from appsettings.json)
        private readonly string _apiUrl;

        // Constructor: we receive HttpClient and the URL when this plugin is created
        public ApiSenderPlugin(HttpClient httpClient, string apiUrl)
        {
            _httpClient = httpClient;
            _apiUrl = apiUrl;
        }

        public async Task OnDataCollected(SystemStats stats)
        {
            // Skip if no URL is configured
            if (string.IsNullOrEmpty(_apiUrl))
            {
                Console.WriteLine($"[{PluginName}] No API URL configured. Skipping.");
                return;
            }

            try
            {
                // Step 1: Build the JSON payload exactly as the assignment specifies:
                // { "cpu": <cpu_percent>, "ram_used": <ram_in_mb>, "disk_used": <disk_used_in_mb> }
                var payload = new
                {
                    cpu      = stats.CpuUsagePercent,
                    ram_used = stats.RamUsedMB,
                    disk_used = stats.DiskUsedMB
                };

                // Step 2: Convert the payload object to a JSON string
                // JsonSerializer.Serialize() converts C# object → JSON text
                string jsonString = JsonSerializer.Serialize(payload);

                // Step 3: Wrap the JSON string in an HTTP content object
                // "application/json" tells the server what type of data we're sending
                var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                // Step 4: Send the HTTP POST request to the API
                // "await" means: wait for this to finish, but don't freeze the app
                HttpResponseMessage response = await _httpClient.PostAsync(_apiUrl, content);

                // Step 5: Check if it was successful
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[{PluginName}] Data sent to API successfully. Status: {response.StatusCode}");
                }
                else
                {
                    Console.WriteLine($"[{PluginName}] API returned error: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                // Network error (e.g., no internet, server is down)
                Console.WriteLine($"[{PluginName}] Network error: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Any other unexpected error
                Console.WriteLine($"[{PluginName}] ERROR: {ex.Message}");
            }
        }
    }
}
