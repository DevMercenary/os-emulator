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

Кроссплатформенное desktop-приложение, эмулирующее «OS shell»: обои, taskbar,
внутренние «окна» и три игрушечных приложения — Notepad, Terminal и File Explorer —
поверх общей in-memory виртуальной файловой системы. Проект сознательно выстроен
как портфолио-витрина **MVVM**, **dependency injection** и идиоматичного **ООП**
в .NET.

## Концепция

```
┌────────────────────────────────────────────────────────────────────────────┐
│ ┌──────────┐ ┌──────────┐ ┌──────────┐                                     │
│ │ 📝       │ │ 🖥        │ │ 📁       │   иконки рабочего стола            │
│ │ Notepad  │ │ Terminal │ │ Files    │                                    │
│ └──────────┘ └──────────┘ └──────────┘                                     │
│                                                                            │
│   ┌─────────────────────┐  ┌──────────────────────┐                        │
│   │ Notepad             │  │ Terminal             │   in-app окна          │
│   │ /docs/welcome.txt   │  │ /$ ls                │   (DI-resolved VM)     │
│   │ ...                 │  │ docs/  scripts/      │                        │
│   └─────────────────────┘  └──────────────────────┘                        │
│                                                                            │
│  [📝 Notepad] [🖥 Terminal] [📁 Files]              ☀ /🌙 тема             │  taskbar
└────────────────────────────────────────────────────────────────────────────┘
```

Каждое игрушечное приложение — это ViewModel, зарегистрированная в DI-контейнере.
Открытие приложения вызывает `IWindowManager.Open<T>()`, который добавляет
resolved-VM в observable-коллекцию `Windows` рабочего стола. Avalonia-овский
`ItemsControl` шаблонизирует каждый VM в `WindowChrome`, чей `DataTemplate`
матчит конкретный тип VM. Файлы хранятся в общем `IVirtualFileSystem`, поэтому
File Explorer видит, что только что сохранил Notepad, и автоматически
перерисовывается по событию изменения.

## Какие паттерны показаны

| Паттерн / приём                      | Где живёт в коде                                                                |
|--------------------------------------|---------------------------------------------------------------------------------|
| **MVVM**                             | `OsEmulator.ViewModels/*` с `[ObservableProperty]` и `[RelayCommand]`           |
| **Dependency Injection**             | `App.OnFrameworkInitializationCompleted` собирает `IServiceProvider`            |
| **Composition root**                 | Одна extension `AddOsEmulator()` регистрирует все сервисы                       |
| **Strategy / Command**               | Команды Terminal — `ICommandHandler`-ы в `CommandRegistry`                      |
| **Factory / отказ от Service Locator** | `IWindowManager.Open<TApp>()` берёт VM из DI, без статики                      |
| **Observer / Reactive**              | `IVirtualFileSystem.Changed` событие — Explorer обновляется сам                 |
| **Discriminated union**              | `VfsChange.{Created, Updated, Deleted}` records                                 |
| **OOP base class**                   | `AppViewModelBase` даёт `Title`/`Icon`/`OnClosed` каждому приложению            |
| **Value-object record**              | `FsItem`, `TerminalLine`, `DesktopIcon` — immutable + equatable                 |
| **Sealed records**                   | Wire / view shapes для безопасности                                             |
| **Привязка темы**                    | Toggle `IsDarkTheme` → `Application.RequestedThemeVariant`                      |

## Структура solution

```
os-emulator/
├── src/
│   ├── OsEmulator.Core/        Абстракции (без зависимостей)
│   │   ├── Apps/IAppViewModel.cs
│   │   ├── Windows/IWindowManager.cs
│   │   ├── Vfs/IVirtualFileSystem.cs + VfsNode + VfsChange
│   │   └── Terminal/ICommandHandler.cs + TerminalContext
│   ├── OsEmulator.Apps/        Конкретные сервисы
│   │   ├── Vfs/InMemoryVfs.cs                    дерево + события
│   │   ├── Windows/WindowManager.cs              z-order + Open<T>() через DI
│   │   ├── Terminal/CommandRegistry.cs + BuiltInCommands.cs  (ls cd cat echo mkdir rm pwd help)
│   │   └── ServiceCollectionExtensions.cs        AddOsEmulator() регистрации
│   ├── OsEmulator.ViewModels/  CommunityToolkit.Mvvm ViewModels
│   │   ├── AppViewModelBase.cs
│   │   ├── DesktopViewModel.cs       иконки + окна + переключатель темы
│   │   ├── NotepadViewModel.cs
│   │   ├── TerminalViewModel.cs
│   │   └── FileExplorerViewModel.cs
│   └── OsEmulator.Desktop/     Avalonia 11 приложение (Views + composition root)
│       ├── App.axaml + App.axaml.cs   здесь собирается IServiceProvider
│       ├── Program.cs
│       └── Views/                MainWindow, WindowChrome, {Notepad,Terminal,FileExplorer}View
└── tests/
    └── OsEmulator.Tests/        xUnit + FluentAssertions
```

## Быстрый старт

```bash
dotnet restore
dotnet run --project src/OsEmulator.Desktop
```

Откроется окно с тремя иконками (📝 Notepad, 🖥 Terminal, 📁 Files) и taskbar.
Клик по иконке открывает приложение — несколько экземпляров допускаются.
Toggle ☀/🌙 в taskbar переключает тему.

### Команды Terminal

```
ls [path]      содержимое каталога
cd [path]      смена каталога (`..` и `/` работают)
cat <path>     вывести содержимое файла
echo <args>    вывести аргументы
mkdir <path>   создать каталог
rm <path>      удалить файл / пустой каталог
pwd            текущий каталог
help           список команд
```

## Разработка

```bash
dotnet format --verify-no-changes        # проверка стиля
dotnet build --configuration Release     # сборка
dotnet test                              # 20 xUnit-тестов
```

## Технологический стек

| Слой          | Библиотека                                                                                     |
|---------------|------------------------------------------------------------------------------------------------|
| UI            | [Avalonia 11](https://avaloniaui.net/) (Windows / macOS / Linux)                               |
| MVVM-хелперы  | [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)             |
| DI            | [Microsoft.Extensions.DependencyInjection](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection) |
| Тесты         | [xUnit](https://xunit.net/) + [FluentAssertions](https://fluentassertions.com/)                |

## Лицензия

[MIT](LICENSE).
