<div align="center">

# OS Emulator

**A miniature "desktop OS" written in Avalonia — a hands-on tour of MVVM, OOP and DI**

[![CI](https://github.com/DevMercenary/os-emulator/actions/workflows/ci.yml/badge.svg)](https://github.com/DevMercenary/os-emulator/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-11-blue)](https://avaloniaui.net/)

[Русская версия](README.ru.md)

</div>

---

A cross-platform desktop application that emulates a small operating-system shell:
a wallpaper, a taskbar, draggable in-app "windows" and a handful of toy programs
(Notepad, Terminal, File Explorer) running on top of a shared in-memory virtual file
system. The project is deliberately structured to demonstrate **MVVM**, **dependency
injection** and **object-oriented design** in their idiomatic .NET shapes.

> **Status:** scaffolding & docs are landed. Application code lands in upcoming commits — see [Roadmap](#roadmap).

## Concept

```
┌────────────────────────────────────────────────────────────────────────────┐
│                                                                            │
│   ┌──────────┐ ┌──────────┐ ┌──────────┐    «desktop» icons                │
│   │ Notepad  │ │ Terminal │ │ Explorer │                                   │
│   └──────────┘ └──────────┘ └──────────┘                                   │
│                                                                            │
│   ┌─────────────────────────────────────────────────┐                      │
│   │  ┌─────────────┐  ┌──────────────────────┐      │   in-app windows     │
│   │  │ Notepad     │  │ Terminal             │      │   (draggable,        │
│   │  │ Hello.txt   │  │ $ ls /docs           │      │    resizable)        │
│   │  │ ...         │  │ Hello.txt            │      │                      │
│   │  └─────────────┘  └──────────────────────┘      │                      │
│   └─────────────────────────────────────────────────┘                      │
│                                                                            │
│  [Notepad] [Terminal] [Explorer]                          ☀ /🌙      14:32 │   ← taskbar
└────────────────────────────────────────────────────────────────────────────┘
```

Each toy app is just a ViewModel registered in the DI container; opening one asks the
`IWindowManager` to add it to the desktop's `Windows` collection, which the view binds
to a templated `ItemsControl`. Files are stored in a shared `IVirtualFileSystem` so the
File Explorer can see what Notepad just saved.

## Patterns showcased

| Pattern / concept                | How it appears in the codebase                                              |
|----------------------------------|------------------------------------------------------------------------------|
| **MVVM**                         | Views in `OsEmulator.Desktop`, VMs in `OsEmulator.ViewModels`. `[ObservableProperty]` + `[RelayCommand]` from CommunityToolkit. |
| **Dependency Injection**         | `Microsoft.Extensions.Hosting` builds an `IHost` in `App.OnFrameworkInitializationCompleted`. All VMs are ctor-injected. |
| **Composition root**             | All registrations live in a single `AddOsEmulator` extension method.        |
| **Mediator**                     | Cross-VM messages via `WeakReferenceMessenger` (e.g. File Explorer asks Notepad to open a file). |
| **Command pattern**              | Terminal commands are `ICommandHandler` registered into a `CommandRegistry`. |
| **Observer / Reactive**          | VFS exposes change notifications; Explorer rebinds automatically.            |
| **Factory**                      | `IWindowFactory` builds a `WindowVm` for any `IAppViewModel` type.           |
| **OOP base class**               | `AppViewModelBase` provides Title / Icon / lifecycle for every "app".        |

## Tech stack

| Layer         | Library                                                                                     |
|---------------|---------------------------------------------------------------------------------------------|
| UI            | [Avalonia 11](https://avaloniaui.net/) (Win / macOS / Linux desktop, X11 + Wayland + Win32) |
| MVVM helpers  | [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)          |
| Hosting / DI  | [Microsoft.Extensions.Hosting](https://learn.microsoft.com/dotnet/core/extensions/generic-host) |
| Logging       | [Serilog](https://serilog.net/) (Console + File)                                            |
| Testing       | [xUnit](https://xunit.net/) + [Avalonia.Headless](https://docs.avaloniaui.net/docs/concepts/headless/) |

## Planned solution layout

```
os-emulator/
├── src/
│   ├── OsEmulator.Desktop/        Avalonia application (Views, Styles, App)
│   ├── OsEmulator.Core/           Abstractions (IWindowManager, IVirtualFileSystem, …)
│   ├── OsEmulator.ViewModels/     ViewModels (Desktop, Window, Notepad, Terminal, Explorer)
│   └── OsEmulator.Apps/           Concrete in-shell "apps"
├── tests/
│   └── OsEmulator.Tests/          xUnit + Avalonia.Headless
├── Directory.Build.props
├── .github/workflows/ci.yml
├── .editorconfig, .gitattributes, .gitignore
├── LICENSE, README.md, README.ru.md
└── os-emulator.sln
```

## Quick start

```bash
# once code is committed (see Roadmap)
dotnet restore
dotnet run --project src/OsEmulator.Desktop
```

## Development

```bash
dotnet build --configuration Release
dotnet test
```

## Roadmap

The scaffolding (license, CI, editor settings) is in place. Application code lands in
follow-up commits:

- [ ] Avalonia 11 application skeleton + Generic Host wire-up.
- [ ] `IWindowManager` + draggable `WindowChrome` with z-order, minimize / maximize / close.
- [ ] `IVirtualFileSystem` (in-memory tree, observable changes).
- [ ] **Notepad** — open / edit / save text files into the VFS.
- [ ] **Terminal** — mini-shell (`ls`, `cd`, `cat`, `echo`, `mkdir`, `rm`, `open`) via Command pattern.
- [ ] **File Explorer** — TreeView over VFS, double-click opens Notepad.
- [ ] Light / Dark theme toggle.
- [ ] xUnit tests for VFS, terminal parser, window manager.

## License

[MIT](LICENSE).
