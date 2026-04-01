# WatchdogLib - Task List

## Completed
- [x] ~~Analyse codebase and populate this task list~~
- [x] ~~Create project README.md~~

---

## Bugs

- [ ] **Active assigned twice** in ApplicationHandler.SetConfiguration(): Active = applicationHandlerConfig.Active appears on two separate lines. Remove the duplicate.
- [ ] **Thread safety - ApplicationHandlers list**: the list is iterated on the AsyncWorker thread and modified on the UI thread (Add/Remove/Update) without any lock. Wrap accesses in a lock or use a ConcurrentList equivalent.
- [ ] **List modified during iteration** in HandleExitedProcesses and HandleNonResponsiveProcesses: ProcessHandlers.Remove() is called while iterating by index, which can skip entries. Collect items to remove and remove them after the loop.
- [ ] **Null reference in ProcessHandler.Responding**: Process.Refresh() is called before the null check on Process. The null guard must precede the call.
- [ ] **HandleProcessNotRunning ignores MinProcesses = 0**: a new process is always started when none is running, even if MinProcesses is 0. Add a MinProcesses guard.
- [ ] **Configuration.ForceMode uses wrong enum type**: declared as RebootModes but semantically represents ForceModes. Change the property type to ForceModes.
- [ ] **HeartbeatServer singleton is not thread-safe**: the Instance getter has no double-check locking. Use Lazy<HeartbeatServer> or lock-based initialisation.
- [ ] **ProcessExited callback sets Running = true when process exits** - the property name is misleading; rename to HasExited or invert the semantics.
- [ ] **OnClientMessage compares uint command to (int)Commands values** - use consistent uint casting: case (uint)Commands.Heartbeat.

---

## Technical Debt

- [ ] **Spanish method names in ApplicationWatcher**: Pausar() and Continuar() must be renamed to Pause() and Resume().
- [ ] **Spanish log message in ProcessHandler.CallExecutable**: 'Error, ejecutable inexistente' must be translated to English.
- [ ] **Wrong log level in ProcessHandler.CallExecutable**: logger.Error('Running command: ...') logs a normal event at Error level. Change to logger.Info or logger.Debug.
- [ ] **Typo in ApplicationWatcher.MonitorJob log**: 'Exceptionn' (double n) should be 'Exception'.
- [ ] **Parameter name ProcessId is PascalCase** in ApplicationWatcher.FindApplication(int ProcessId). Rename to processId.
- [ ] **HeartbeatEvent and HeartbeatServer.HeartbeatEvent missing the event keyword**: they are plain public fields of delegate type. Any external code can invoke them. Add the event keyword.
- [ ] **ProcessHander.cs filename typo**: missing the second 'l'. Rename to ProcessHandler.cs.
- [ ] **Worker.cs appears to be unused**: functionality is covered by AsyncWorker in Utilities. Verify and remove if not needed.
- [ ] **RebootHandler is an empty class**: either implement scheduled reboot logic or remove the placeholder.
- [ ] **Large commented-out constructor and AddMonitoredApplication overloads** in ApplicationHandler and ApplicationWatcher. Remove dead code.

---

## Improvements

- [ ] Add a CancellationToken to the MonitorJob loop so the worker can be stopped cleanly on application exit.
- [ ] Introduce a ProcessName property distinct from ApplicationName to properly support processes whose executable name differs from their display name.
- [ ] Add structured logging (log the application name and process ID as named parameters) across all Handle* methods.
- [ ] Implement RebootHandler: scheduled daily/periodic reboots configured via Configuration.PeriodicReboot.
