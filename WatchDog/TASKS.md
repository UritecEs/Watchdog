# WatchDog - Task List

## Completed
- [x] ~~Analyse codebase and populate this task list~~
- [x] ~~Create project README.md~~
- [x] ~~Add CONTRIBUTING.md at solution level~~

---

## Bugs

- [ ] **TrayIcon finalizer is unsafe** (~TrayIcon()): accessing _trayIcon.Visible from the GC finaliser thread can throw a COMException. Remove the finaliser; disposal is already handled in Dispose(bool).
- [ ] **_trayIcon.Text assigned twice** in TrayIcon.InitializeComponent(). Remove the redundant assignment.
- [ ] **_logForm.Visible set twice** in the TrayIcon constructor (= false then = _configuration.ShowLogForm). Remove the first assignment.
- [ ] **Assembly.GetExecutingAssembly().CodeBase is deprecated** in TrayIcon.InitializeApplication(). Replace with Assembly.GetExecutingAssembly().Location.
- [ ] **RebootFormVm.GetForm() maps ForceMode to wrong enum**: _configuration.ForceMode is declared as RebootModes but should be ForceModes. Fix the enum type in Configuration and the cast in RebootFormVm.
- [ ] **RebootFormVm.GetForm() uses int.Parse without error handling**: wrap in int.TryParse or add a try/catch to avoid FormatException on invalid input.
- [ ] **MainFormVm.AcceptChanges() can throw NullReferenceException** if _selectedItem is null when called before any list selection.
- [ ] **NlogEventTarget is duplicated**: the class exists in both WatchDog\NlogEvent.cs and Utilities\NlogEvent.cs. Remove WatchDog\NlogEvent.cs and use the one from Utilities throughout.

---

## Technical Debt

- [ ] **Spanish method names in MainFormVm**: ButtonFinalizarClick, ButtonPararClick, ButtonContinuarClick must be renamed to English equivalents (ButtonExitClick, ButtonPauseClick, ButtonContinueClick).
- [ ] **Spanish XML comments in MainFormVm**: translate all non-English summary/remarks comments to English.
- [ ] **Unused local variable editFormVm** in ButtonAddProcessClick and ButtonEditProcessClick. Remove the local variable assignment.
- [ ] **_selectedItemNo field is set but never read** in MainFormVm. Remove or use it.
- [ ] **UpdateHandler() method is empty** in MainFormVm. Implement or remove it.
- [ ] **ButtonAcceptClick is defined but never wired** to a control event. Wire it up or remove the method.
- [ ] **WatchdogDelay in MainForm** is a plain int field that never changes. Make it a private const.
- [ ] **Large commented-out code blocks** in MainForm.cs, MainFormVm.cs, and EditFormVm.cs. Remove dead code.
- [ ] **NLogUtils class** appears to be a redundant wrapper over LogManager.GetLogger. Review whether it can be removed.
- [ ] **ExceptionsManager uses mutable static state** (TrayIcon, Logger). Consider passing these via constructor to improve testability and thread safety.

---

## Improvements

- [ ] Add input validation in EditFormVm.FillHandlerConfig() for numeric fields using int.TryParse / uint.TryParse instead of bare Parse.
- [ ] Show a confirmation dialog before deleting a monitored application in ButtonDeleteProcessOnClick.
- [ ] SettingsSame() in MainFormVm only compares two fields; extend to cover all editable settings.
- [ ] MainForm.OnTimedEvent catches Exception silently as a fallback - log the exception.
- [ ] Replace the countdown timer in MainForm with a more explicit state machine to improve readability.
