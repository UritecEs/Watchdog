# Watchdog
[![License](https://img.shields.io/badge/license-MIT%20License-blue.svg)](http://doge.mit-license.org)

*C# Watchdog application. It monitors applications and restarts them when necessary.*

Watchdog is an application that can monitor as many applications as you want from the system tray. If an application exits it can be restarted. The watchdog is very configurable.

The watchdog also comes with a client library that you can integrate in your own application. It implements a heartbeat system. If the application is not sending a heartbeat anymore, the Watchdog can restart it.

## Projects

| Project | Description |
|---------|-------------|
| `WatchDog` | WinForms system-tray host application |
| `WatchdogLib` | Core monitoring engine and IPC library |
| `Utilities` | Shared helpers (async worker, serialisation, logging, etc.) |

See each project's own `README.md` for technical details.

## Overview

### System tray
The application lives in the system tray, where it can be enabled, disabled and configured.  
![Watchdog in system tray](/Screenshots/TaskbarMenu.png)

### Selecting applications to be watched
The application allows watching as many applications as you need.  
![Watchdog application selection](/Screenshots/ConfigurationForm.png)

### Watchdog settings
![Watchdog application settings](/Screenshots/ApplicationSettingsMenu.png)

Multiple watchdog parameters can be modified per application:

| Parameter | Description |
|-----------|-------------|
| Path | Path of the application executable. The working directory is derived from this path. |
| Process name | Name of the process when running (used to detect how many instances are active). |
| Use Heartbeat | Enables heartbeat monitoring via the client library. |
| Max heartbeat interval | Maximum time between heartbeats before a restart is triggered (set your app to beat at least twice as often). |
| Grant kill request | Allows the monitored application to request its own restart. |
| Max unresponsive interval | Maximum time the application may be unresponsive (5 seconds is always added internally). |
| Startup monitor delay | Time between launching an application and the first monitoring poll. |
| Active / Inactive | Monitoring only runs when set to Active. |

### General settings
![Watchdog general settings](/Screenshots/GeneralSettingsMenu.png)

General watchdog parameters that apply to the entire application.

### Reboot settings
![Watchdog reboot settings](/Screenshots/RebootMenu.png)

Controls the scheduled reboot behaviour of the watchdog host machine.

## Getting Started

1. Open `WatchDogServer.sln` in Visual Studio 2019 or later.
2. Build the solution (`Ctrl+Shift+B`).
3. Run the **WatchDog** project. It starts minimised in the system tray.
4. Left-click the tray icon to open the main form.
5. Add the applications you want to monitor via the **+** button.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## Copyright

Watchdog is provided under the MIT License.  Copyright © 2018 – 2025