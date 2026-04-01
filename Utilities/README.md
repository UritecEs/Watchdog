# Utilities

**Utilities** is a shared helper library referenced by both `WatchDog` and `WatchdogLib`. It provides reusable infrastructure components that are not domain-specific.

## Contents

### AsyncWorker

A background worker built on `Task.Factory.StartNew` with `TaskCreationOptions.LongRunning`. Supports three states:

| State | Meaning |
|-------|---------|
| `Stopped` | Worker thread is not running |
| `Running` | Worker executes the delegate in a loop |
| `Suspended` | Loop is paused; thread blocks on `EventWaiter` |

Usage pattern:
`csharp
var worker = new AsyncWorker(() => { /* work */ return true; }) { Name = "MyWorker" };
worker.Start();
worker.Suspend();
worker.Resume();
worker.Stop();
`

### ConfigurationSerializer&lt;T&gt;

Generic JSON serialiser/deserialiser backed by Newtonsoft.Json. Creates the file with defaults if it does not exist on first use.

`csharp
var serializer = new ConfigurationSerializer<MyConfig>("settings.json", defaultConfig);
var config = serializer.Deserialize();
serializer.Serialize(config);
`

### NlogEventTarget

A custom NLog `TargetWithLayout` that queues log entries and fires `OnLogEvent` in 100 ms batches, allowing UI controls to subscribe without blocking the logging thread.

### EagerTimer

A `System.Timers.Timer` subclass that optionally fires `Elapsed` immediately when `Start()` is called (`AutoStart = true`), and exposes a `RaiseElapsed()` method for manual triggering.

### EventWaiter

A thin `ManualResetEventSlim`-based helper used by `AsyncWorker` to block/unblock the worker loop.

### ProcessUtils

Static helpers for process management:

| Method | Description |
|--------|-------------|
| `ProcessRunning(name)` | Returns true if at least one process with that name is running |
| `KillProcess(process)` | Kills a process, suppressing exceptions |
| `StopOtherInstances(bool)` | Kills all other instances of the current executable |
| `StopAllButOneInstance(processes[])` | Reduces a set of processes to a single surviving instance |
| `GetProcessName(path)` | Strips path and extension to get the bare process name |

### FileUtils

Static helpers for path and file-system operations, including wildcard matching against file/folder names.

### StringUtils / Wildcard

`Wildcard` wraps a glob pattern (`*`, `?`) as a compiled `Regex` for fast repeated matching.

### Controls

| Control | Description |
|---------|-------------|
| `LoggingView` | A `ListBox`-based control for appending and scrolling log lines |
| `LineInputDialog` | Simple single-line text input dialog |
| `ListInputDialog` | List selection dialog |

## Dependencies

| Package | Purpose |
|---------|---------|
| NLog | Logging infrastructure |
| Newtonsoft.Json | JSON serialisation in `ConfigurationSerializer` |