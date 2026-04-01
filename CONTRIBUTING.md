# Contributing to Watchdog

Thank you for considering a contribution to Watchdog. Please read these guidelines before submitting any changes.

## Language

**All code, comments, commit messages, documentation, and identifiers must be written in English.**  
Pull requests containing non-English identifiers or comments will be rejected.

## Prerequisites

| Tool | Minimum version |
|------|----------------|
| Visual Studio | 2019 (v16) or later |
| .NET Framework | 4.7.2 SDK / Targeting Pack |
| NuGet | Restored automatically on build |

## Building the Solution

Open `WatchDogServer.sln` in Visual Studio and build with **Build → Build Solution** (`Ctrl+Shift+B`),  
or from the command line:

```
msbuild WatchDogServer.sln /p:Configuration=Release
```

## Project Structure

| Project | Role |
|---------|------|
| `WatchDog` | WinForms host: system tray, UI forms, application entry point |
| `WatchdogLib` | Core library: process monitoring, heartbeat server, named-pipe IPC, reboot support |
| `Utilities` | Shared helpers: async worker, configuration serialiser, logging, file and process utilities |

## Coding Conventions

- Follow the existing code style in each file (indentation, brace placement, naming).
- Public API members must have XML documentation comments.
- Private fields use `_camelCase` prefix.
- Event handler methods use `On<EventSource><EventName>` or `<Subject><Verb>` patterns in English.
- Avoid Spanish (or any other non-English) identifiers, log messages, or comments.

## Branching Strategy

| Branch | Purpose |
|--------|---------|
| `master` | Stable, releasable state |
| `feature/<short-description>` | New features |
| `fix/<short-description>` | Bug fixes |
| `refactor/<short-description>` | Refactors / technical debt |

## Submitting Changes

1. Fork the repository and create a branch from `master`.
2. Keep each pull request focused on a single concern.
3. Ensure the solution builds without warnings before opening a PR.
4. Describe *what* and *why* in the PR description, not just *how*.
5. Reference any related issue numbers with `Fixes #<issue>`.

## Reporting Bugs

Open a GitHub Issue and include:
- Steps to reproduce.
- Expected vs. actual behaviour.
- OS version and .NET Framework version.
- Relevant log output from the `logs\` folder.

## License

By contributing you agree that your work is released under the [MIT License](LICENSE).
