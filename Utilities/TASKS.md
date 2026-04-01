# Utilities - Task List

## Completed
- [x] ~~Analyse codebase and populate this task list~~
- [x] ~~Create project README.md~~

---

## Bugs

- [ ] **ConfigurationSerializer.Deserialize() throws if file does not exist**: there is no file-existence guard; it will throw FileNotFoundException. Add a check and return a default instance, or document the precondition clearly.
- [ ] **Inconsistent NullValueHandling between constructors**: the two ConfigurationSerializer constructors set NullValueHandling differently, but Serialize() always overrides it to Ignore. Decide on one consistent policy and remove the override in Serialize().
- [ ] **AsyncWorker.Start() SpinWait can spin indefinitely**: SpinWait.SpinUntil(() => _workerTask.Status == TaskStatus.Running) has no timeout. If the task faults immediately it will spin forever. Add a timeout or check the task status.
- [ ] **ProcessUtils.StopAllButOneInstance computes result but never returns it**: the bool variable result is accumulated but the method returns a Process, not a bool. Either remove result or add an out parameter / separate method.
- [ ] **NlogEventTarget duplicated in WatchDog project**: Utilities\NlogEvent.cs and WatchDog\NlogEvent.cs define the same class. The WatchDog copy should be deleted; all consumers should reference the Utilities version.

---

## Technical Debt

- [ ] **AsyncWorker public API lacks XML documentation**: Start(), Stop(), Suspend(), Resume() and the State enum have no summary comments. Add documentation.
- [ ] **EagerTimer.AutoStartCallback silently swallows all exceptions**: the empty catch block hides async invocation errors. At minimum log the exception.
- [ ] **EagerTimer passes null as ElapsedEventArgs** to BeginInvoke and RaiseElapsed, which may cause NullReferenceException in handlers that access the args. Pass ElapsedEventArgs.Empty instead.
- [ ] **NlogEventTarget.Instance is not thread-safe**: the singleton getter has no lock. Use Lazy<NlogEventTarget> or a lock.

---

## Improvements

- [ ] Add unit tests for ConfigurationSerializer round-trip (serialize then deserialize produces equal object).
- [ ] Add unit tests for AsyncWorker state transitions (Start, Suspend, Resume, Stop).
- [ ] Add unit tests for Wildcard / FileUtils pattern matching.
- [ ] Consider making ConfigurationSerializer implement an IConfigurationSerializer interface for easier mocking in tests.
