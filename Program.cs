using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SystemMonitor.Interfaces;
using SystemMonitor.Models;
using SystemMonitor.Monitors;
using SystemMonitor.Plugins;
using SystemMonitor.Services;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var settings = new MonitorSettings();
config.GetSection("MonitorSettings").Bind(settings);

var services = new ServiceCollection();

services.AddSingleton<ISystemMonitor, WindowsSystemMonitor>();

services.AddSingleton<IMonitorPlugin>(new FileLoggerPlugin(settings.LogFilePath));
services.AddSingleton<IMonitorPlugin>(new ApiSenderPlugin(new HttpClient(), settings.ApiEndpointUrl));

services.AddSingleton<MonitorSettings>(settings);
services.AddSingleton<MonitorService>();

var serviceProvider = services.BuildServiceProvider();

var cts = new CancellationTokenSource();

Console.CancelKeyPress += (sender, e) =>
{
    Console.WriteLine("\n[App] Ctrl+C received — stopping gracefully...");
    e.Cancel = true;  
    cts.Cancel();      
};

var monitorService = serviceProvider.GetRequiredService<MonitorService>();
await monitorService.RunAsync(cts.Token);
