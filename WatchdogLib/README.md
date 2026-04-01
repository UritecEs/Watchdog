# WatchdogLib

**WatchdogLib** is the core library of the watchdog system. It is responsible for process monitoring, heartbeat reception, named-pipe IPC, and system reboot support. It is consumed by the `WatchDog` host application.

## Architecture

`
ApplicationWatcher  (orchestrator, runs AsyncWorker loop)
  └─ ApplicationHandler[]  (one per monitored app)
       └─ ProcessHandler[]  (one per running process instance)

HeartbeatServer  (singleton, named-pipe server)
  └─ HeartbeatClient[]  (one per connected client process)

NamedPipeServer / NamedPipeClient  (generic IPC transport layer)

Reboot  (P/Invoke wrapper around ExitWindowsEx)
RebootHandler  (scheduled reboot logic — in progress)
`

### Key Classes

| Class | Responsibility |
|-------|----------------|
| `ApplicationWatcher` | Starts the `AsyncWorker` monitoring loop; owns the list of `ApplicationHandler` instances; routes heartbeat events to the UI |
| `ApplicationHandler` | Monitors one application: checks for exited, non-responsive, or duplicate processes and (re)starts them as needed |
| `ProcessHandler` | Wraps a `System.Diagnostics.Process`; tracks exit state and unresponsive intervals via stopwatches |
| `HeartbeatServer` | Singleton named-pipe server; receives heartbeat, kill-request, and timeout commands from client processes |
| `HeartbeatClient` | Represents one connected client; stores last heartbeat time and kill-request state |
| `Configuration` / `ApplicationHandlerConfig` | Plain data objects serialised to/from JSON by the host |
| `Reboot` | P/Invoke wrapper for `ExitWindowsEx` and uptime utilities |
| `RebootHandler` | Placeholder for scheduled reboot logic |
| `Worker` | Internal task wrapper used by the named-pipe client/server |

### Monitoring Loop

`ApplicationWatcher.MonitorJob()` runs on a dedicated background `Task` (via `AsyncWorker`) and sleeps 1 second between cycles. Each cycle calls `ApplicationHandler.Check()`, which in order:

1. `HandleDuplicateProcesses` — kills surplus instances beyond `MaxProcesses`.
2. `HandleNonResponsiveProcesses` — kills processes that exceed `NonResponsiveInterval` or miss heartbeats.
3. `HandleExitedProcesses` — restarts exited processes when below `MinProcesses`.
4. `HandleUnmonitoredProcesses` — adopts already-running instances not yet tracked.
5. `HandleProcessNotRunning` — starts the application when no instance is detected.

### Heartbeat Protocol

The heartbeat uses a named pipe (`named_pipe_watchdog`). Clients send comma-separated commands:

| Command ID | Meaning | Example message |
|-----------|---------|-----------------|
| 1 | Heartbeat | `1,<processId>` |
| 2 | Request kill (immediate) | `2,<processId>` |
| 2 | Request kill (delayed) | `2,<processId>,<delaySecs>` |

## Dependencies

| Package | Purpose |
|---------|---------|
| NLog | Structured logging |
| Utilities | `AsyncWorker`, `EventWaiter` |

## Notes

- `HeartbeatServer` is a singleton; it starts the named-pipe server on first access.
- `ApplicationWatcher.Pause()` / `Resume()` suspend and resume the monitoring loop without stopping the background thread.
- All P/Invoke declarations are in `Reboot.cs` (shutdown) and `ProcessHandler.cs` (exit-code detection for elevated processes).