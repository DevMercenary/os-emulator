<div align="center">

# OS Emulator

**Миниатюрная «desktop OS» на Avalonia — практический тур по MVVM, ООП и DI**

[![CI](https://github.com/DevMercenary/os-emulator/actions/workflows/ci.yml/badge.svg)](https://github.com/DevMercenary/os-emulator/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-11-blue)](https://avaloniaui.net/)

[English version](README.md)

</div>

---

Кроссплатформенное desktop-приложение, эмулирующее небольшой «OS shell»: обои, taskbar,
перетаскиваемые внутренние «окна» и набор игрушечных программ (Notepad, Terminal,
File Explorer) поверх общей in-memory виртуальной файловой системы. Структура проекта
осознанно подобрана так, чтобы показать **MVVM**, **dependency injection** и
**объектно-ориентированный дизайн** в их идиоматичной .NET-форме.

> **Статус:** установлены каркас и документация. Код приложения появится в ближайших коммитах — см. [Roadmap](#roadmap).

## Концепция

```
┌────────────────────────────────────────────────────────────────────────────┐
│                                                                            │
│   ┌──────────┐ ┌──────────┐ ┌──────────┐    иконки на «рабочем столе»      │
│   │ Notepad  │ │ Terminal │ │ Explorer │                                   │
│   └──────────┘ └──────────┘ └──────────┘                                   │
│                                                                            │
│   ┌─────────────────────────────────────────────────┐                      │
│   │  ┌─────────────┐  ┌──────────────────────┐      │   внутренние окна    │
│   │  │ Notepad     │  │ Terminal             │      │   (перетаскиваемые,  │
│   │  │ Hello.txt   │  │ $ ls /docs           │      │    меняют размер)    │
│   │  │ ...         │  │ Hello.txt            │      │                      │
│   │  └─────────────┘  └──────────────────────┘      │                      │
│   └─────────────────────────────────────────────────┘                      │
│                                                                            │
│  [Notepad] [Terminal] [Explorer]                          ☀ /🌙      14:32 │  ← taskbar
└────────────────────────────────────────────────────────────────────────────┘
```

Каждое «приложение» — это просто ViewModel, зарегистрированная в DI-контейнере. Открытие
приложения говорит `IWindowManager` добавить его в коллекцию `Windows`, которую view
биндит на шаблонизированный `ItemsControl`. Файлы хранятся в общей `IVirtualFileSystem`,
поэтому File Explorer видит, что только что сохранил Notepad.

## Какие паттерны показаны

| Паттерн / приём                  | Где в коде                                                                  |
|----------------------------------|------------------------------------------------------------------------------|
| **MVVM**                         | Views в `OsEmulator.Desktop`, VM в `OsEmulator.ViewModels`. `[ObservableProperty]` + `[RelayCommand]` из CommunityToolkit. |
| **Dependency Injection**         | `Microsoft.Extensions.Hosting` собирает `IHost` в `App.OnFrameworkInitializationCompleted`. Все VM — ctor-injected. |
| **Composition root**             | Все регистрации в одном extension-методе `AddOsEmulator`.                   |
| **Mediator**                     | Cross-VM сообщения через `WeakReferenceMessenger` (Explorer просит Notepad открыть файл). |
| **Command pattern**              | Команды Terminal — это `ICommandHandler`, регистрируемые в `CommandRegistry`. |
| **Observer / Reactive**          | VFS выдаёт уведомления об изменениях; Explorer перебинживается сам.         |
| **Factory**                      | `IWindowFactory` собирает `WindowVm` для любого `IAppViewModel`.            |
| **OOP base class**               | `AppViewModelBase` даёт Title / Icon / lifecycle каждому «приложению».      |

## Технологический стек

| Слой          | Библиотека                                                                                   |
|---------------|----------------------------------------------------------------------------------------------|
| UI            | [Avalonia 11](https://avaloniaui.net/) (Windows / macOS / Linux: X11 + Wayland + Win32)      |
| MVVM-хелперы  | [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)           |
| Hosting / DI  | [Microsoft.Extensions.Hosting](https://learn.microsoft.com/dotnet/core/extensions/generic-host) |
| Логирование   | [Serilog](https://serilog.net/) (Console + File)                                             |
| Тесты         | [xUnit](https://xunit.net/) + [Avalonia.Headless](https://docs.avaloniaui.net/docs/concepts/headless/) |

## Планируемая структура solution

```
os-emulator/
├── src/
│   ├── OsEmulator.Desktop/        Avalonia-приложение (Views, Styles, App)
│   ├── OsEmulator.Core/           Абстракции (IWindowManager, IVirtualFileSystem, …)
│   ├── OsEmulator.ViewModels/     VM (Desktop, Window, Notepad, Terminal, Explorer)
│   └── OsEmulator.Apps/           Конкретные «приложения»
├── tests/
│   └── OsEmulator.Tests/          xUnit + Avalonia.Headless
├── Directory.Build.props
├── .github/workflows/ci.yml
├── .editorconfig, .gitattributes, .gitignore
├── LICENSE, README.md, README.ru.md
└── os-emulator.sln
```

## Быстрый старт

```bash
# после того как код будет закоммичен (см. Roadmap)
dotnet restore
dotnet run --project src/OsEmulator.Desktop
```

## Разработка

```bash
dotnet build --configuration Release
dotnet test
```

## Roadmap

Каркас (лицензия, CI, настройки редактора) заложен. Код приложения появляется в
следующих коммитах:

- [ ] Скелет приложения Avalonia 11 + подключение Generic Host.
- [ ] `IWindowManager` + перетаскиваемый `WindowChrome` (z-order, minimize / maximize / close).
- [ ] `IVirtualFileSystem` (in-memory дерево, observable changes).
- [ ] **Notepad** — открытие / редактирование / сохранение текстов в VFS.
- [ ] **Terminal** — мини-shell (`ls`, `cd`, `cat`, `echo`, `mkdir`, `rm`, `open`) через Command pattern.
- [ ] **File Explorer** — TreeView над VFS, double-click открывает Notepad.
- [ ] Переключение Light / Dark темы.
- [ ] xUnit-тесты на VFS, парсер Terminal и window manager.

## Лицензия

[MIT](LICENSE).
