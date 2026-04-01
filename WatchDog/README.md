# WatchDog

The **WatchDog** project is the executable host of the watchdog system. It runs as a Windows system-tray application (`ApplicationContext`) and provides all user-interface elements.

## Architecture

`
Program.cs  (single-instance guard, STAThread entry point)
  └─ TrayIcon  : ApplicationContext
       ├─ NotifyIcon + ContextMenuStrip
       ├─ MainForm   ◄────── MainFormVm   (ViewModel)
       ├─ LogForm
       ├─ EditForm   ◄────── EditFormVm
       └─ RebootForm ◄────── RebootFormVm
`

### Key Classes

| Class | Responsibility |
|-------|----------------|
| `TrayIcon` | `ApplicationContext` implementation; owns all forms, configuration, and `ApplicationWatcher` lifetime |
| `ExceptionsManager` | Static global exception handler; routes fatal errors to tray balloon or `MessageBox` |
| `MainFormVm` | Binds `MainForm` UI to `ApplicationWatcher` and `Configuration` |
| `EditFormVm` | Validates and writes per-application settings to `ApplicationHandlerConfig` |
| `RebootFormVm` | Maps reboot form fields to `Configuration` reboot properties |
| `NlogEventTarget` | Custom NLog target that batches log entries via a timer and forwards them to `LogForm` |
| `NLogUtils` | Convenience accessor for the named NLog logger |

### Configuration

Settings are persisted to `configuration.json` in the application directory using `ConfigurationSerializer<Configuration>` (Newtonsoft.Json). Defaults are written on first run.

### Logging

NLog is configured via `NLog.config`. The `NlogEventTarget` custom target also forwards all entries live to the in-process `LogForm`.

### Single-instance Guard

`Program.cs` uses `Process.GetProcessesByName` to prevent more than one watchdog instance from running at the same time.

## Dependencies

| Package / Project | Purpose |
|-------------------|---------|
| NLog | Structured logging |
| WatchdogLib | Core monitoring engine |
| Utilities | Shared helpers (serialiser, async worker, logging) |

## Build & Run

1. Open `WatchDogServer.sln`.
2. Set **WatchDog** as the startup project.
3. Press **F5** (Debug) or **Ctrl+F5** (Release).

The application starts minimised to the system tray. Right-click the icon for the context menu.