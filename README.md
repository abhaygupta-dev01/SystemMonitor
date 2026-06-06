# SystemMonitor — Cross-Platform System Resource Monitor

A C# console application that monitors CPU, RAM, and Disk usage in real time, built with a clean plugin architecture.

---

## How to Build and Run

### Prerequisites
- [.NET 8 SDK or later](https://dotnet.microsoft.com/download) — download and install it first

### Steps

```bash
# 1. Clone or unzip the project folder
cd SystemMonitor

# 2. Restore dependencies (downloads NuGet packages)
dotnet restore

# 3. Build the project
dotnet build

# 4. Run the application
dotnet run
```

Press **Ctrl+C** to stop the monitor.

---

## Configuration (appsettings.json)

You can change settings without touching any code:

```json
{
  "MonitorSettings": {
    "IntervalSeconds": 5,
    "ApiEndpointUrl": "https://httpbin.org/post",
    "LogFilePath": "system_log.txt"
  }
}
```

| Setting | What it does |
|---|---|
| `IntervalSeconds` | How often to check system stats (in seconds) |
| `ApiEndpointUrl` | REST API URL to POST data to. Set to `""` to disable |
| `LogFilePath` | Path to the text log file |

---

## Sample Console Output

```
==============================================
      SYSTEM MONITOR — Starting up...
==============================================
Checking every 5 seconds.
Press Ctrl+C to stop.

----------------------------------------------
  Time : 2024-01-15 10:30:05
  CPU  :  34.20 %
  RAM  :   2048 MB used / 8192 MB total
  Disk : 102400 MB used / 512000 MB total
----------------------------------------------
[FileLogger] Stats written to system_log.txt
[ApiSender] Data sent to API successfully. Status: OK
```

---

## Project Structure

```
SystemMonitor/
├── Program.cs                  ← Entry point, wires everything together
├── appsettings.json            ← Configuration (interval, API URL, log path)
├── Models/
│   ├── SystemStats.cs          ← Data container: holds CPU/RAM/Disk numbers
│   └── MonitorSettings.cs      ← Maps to appsettings.json
├── Interfaces/
│   ├── ISystemMonitor.cs       ← Contract for collecting system stats
│   └── IMonitorPlugin.cs       ← Contract for plugins
├── Monitors/
│   └── WindowsSystemMonitor.cs ← Reads CPU/RAM/Disk from the OS
├── Plugins/
│   ├── FileLoggerPlugin.cs     ← Writes stats to a log file
│   └── ApiSenderPlugin.cs      ← POSTs stats to a REST API
└── Services/
    └── MonitorService.cs       ← Main loop: collects stats, calls plugins
```

---

## Design Decisions & Architecture

### Why Clean Architecture?

I separated the code into layers (Models → Interfaces → Implementations → Service):

- **Models** hold data — they don't do any logic
- **Interfaces** define contracts — they don't have any implementation
- **Monitors/Plugins** are implementations — they do the actual work
- **Service** is the orchestrator — it coordinates everything

This means each layer only depends on the layer below it, never above. This makes the code easy to test and change.

### Why a Plugin Architecture?

The `IMonitorPlugin` interface means we can add new functionality (e.g., a Slack alerter, an email notifier) by just adding a new class that implements `IMonitorPlugin`. We **never need to change** `MonitorService.cs` or `Program.cs` to add a new plugin. This is called the **Open/Closed Principle**.

### Why Dependency Injection?

Instead of every class creating its own dependencies (like `new HttpClient()` inside a plugin), all objects are created once in `Program.cs` and passed in through constructors. This makes it easy to:
- Swap implementations (e.g., switch from Windows to Linux monitor)
- Test classes in isolation by passing in fake/mock objects

### Cross-Platform Strategy

Platform-specific code (Windows `PerformanceCounter` vs Linux `/proc/stat`) is hidden inside `WindowsSystemMonitor.cs` behind the `ISystemMonitor` interface. To add full Linux support, you would create a `LinuxSystemMonitor` class and register it in `Program.cs` — zero changes to any other file.

---

## Challenges & Assumptions

- **CPU measurement on Windows** requires a 500ms delay between two reads because `PerformanceCounter` always returns 0 on the first read. This is a known Windows behavior.
- **RAM on Windows**: Full system RAM would ideally use `GlobalMemoryStatusEx` (Win32 API). For simplicity and cross-platform compatibility, `GC.GetGCMemoryInfo()` is used as an approximation.
- The app is assumed to run with sufficient OS permissions to read system counters.
- The API endpoint defaults to `https://httpbin.org/post` (a free echo API for testing).

---

*Built for the Soroco Software Engineer – Desktop assessment.*
