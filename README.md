<div align="center">

# 🧹 OneClickCleaner

**A modern Windows system cleaner built with .NET 8, WPF Blazor Hybrid & MudBlazor.**

Reclaim disk space in one click — scan 23 junk categories, visualize storage waste, and clean safely.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![MudBlazor](https://img.shields.io/badge/MudBlazor-9.2.0-7c4dff?logo=blazor&logoColor=white)](https://mudblazor.com/)
[![License](https://img.shields.io/badge/License-MIT-00e5ff.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows-0078D4?logo=windows&logoColor=white)](https://www.microsoft.com/windows)

</div>

---

## ✨ Features

| Feature | Description |
|---|---|
| **One-Click Scan** | Asynchronously scans 23 system paths with real-time progress feedback |
| **One-Click Clean** | Safely deletes selected junk files with per-file error handling |
| **Interactive Charts** | Bar, Donut, and Pie visualizations with color-coded legends |
| **23 Scan Categories** | System temp, browser caches, developer tool caches, crash dumps & more |
| **Category Groups** | Organized into **System**, **Browser**, **Developer**, and **Other** groups |
| **Smart Selection** | Select/deselect individual categories or toggle all at once |
| **Borderless UI** | Custom title bar with drag-to-move, minimize, maximize, and close controls |
| **Dark Cyberpunk Theme** | Gradient backgrounds, cyan/purple accents, Inter + JetBrains Mono fonts |

---

## 📸 Architecture

```
OneClickCleaner/
├── WPFApplication/
│   ├── Models/
│   │   └── StorageCategory.cs        # Data model (Name, Path, Group, Size)
│   ├── Services/
│   │   ├── CleanerService.cs          # Scan & clean engine (async I/O)
│   │   └── WindowService.cs           # Borderless window controls (DragMove, Min/Max/Close)
│   ├── Dashboard.razor                # Main UI — cards, charts, category table
│   ├── Main.razor                     # App shell — theme, custom title bar, layout
│   ├── MainWindow.xaml                # WPF host — WindowChrome, BlazorWebView
│   ├── MainWindow.xaml.cs             # DI container setup
│   └── wwwroot/
│       └── index.html                 # Fonts, dark scrollbar, base styles
└── README.md
```

---

## 🗂️ Scan Categories

<table>
<tr><th>Group</th><th>Categories</th></tr>
<tr>
  <td><strong>🖥️ System</strong></td>
  <td>User Temp Files · System Temp · Windows Prefetch · Delivery Optimization · Windows Update Downloads · Windows Error Reports · Thumbnail Cache · Windows Log Files · Memory Dumps · Downloaded Program Files · Installer Patch Cache</td>
</tr>
<tr>
  <td><strong>🌐 Browser</strong></td>
  <td>Chrome Cache · Chrome Code Cache · Edge Cache · Edge Code Cache · Firefox Cache</td>
</tr>
<tr>
  <td><strong>⚙️ Developer</strong></td>
  <td>VS Code Cache · VS Code Cached Data · VS Code Cached Extensions · Codex Cache · npm Cache · pip Cache</td>
</tr>
<tr>
  <td><strong>📁 Other</strong></td>
  <td>Crash Dumps</td>
</tr>
</table>

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Runtime** | [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) (LTS) |
| **Desktop** | WPF + [Blazor Hybrid](https://learn.microsoft.com/en-us/aspnet/core/blazor/hybrid/) via `WebView2` |
| **UI Framework** | [MudBlazor 9.2.0](https://mudblazor.com/) — Material Design components for Blazor |
| **DI** | `Microsoft.Extensions.DependencyInjection` |
| **Window Chrome** | Borderless `WindowStyle=None` + `WindowChrome` for native resize handles & DWM shadows |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or later
- Windows 10/11 with [WebView2 Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/) (ships with modern Windows)
- Visual Studio 2022 17.8+ (recommended) or `dotnet` CLI

### Build & Run

```bash
# Clone the repository
git clone https://github.com/<your-username>/OneClickCleaner.git
cd OneClickCleaner

# Restore dependencies
dotnet restore

# Build
dotnet build

# Run
dotnet run --project WPFApplication
```

> **Note:** Some scan categories (e.g., Windows Prefetch, System Temp) require **administrator privileges** to read or clean. Right-click → *Run as Administrator* for full access.

---

## 🧩 Design Decisions

### Why Blazor Hybrid instead of pure WPF?

Blazor Hybrid combines the **native performance** of WPF with the **rapid UI development** of Blazor + MudBlazor. This gives us:

- Rich Material Design components (charts, tables, snackbars) out of the box
- CSS-based theming with gradients, rounded corners, and responsive layouts
- Full access to native Windows APIs (DragMove, WindowState) from Blazor via injected services

### Why MudBlazor?

MudBlazor 9.x provides a complete component library with built-in charting — no need for separate JS chart libraries. The `MudChart<T>` component handles Bar, Donut, and Pie views with a single API surface.

### Async-First Scanning

All I/O operations run on `Task.Run` with per-file `try-catch` blocks. This ensures:

- The UI thread is never blocked during scans
- Locked or in-use files are silently skipped (no crash, no hang)
- Real-time progress — each category result renders immediately via `StateHasChanged()`

---

## ⚠️ Safety

OneClickCleaner only targets **known safe-to-delete** locations (temp files, caches, logs, crash dumps). It will **never** touch:

- User documents, downloads, or desktop files
- Application data or configuration files
- System-critical OS files
- Package restore caches (NuGet, etc.)

File deletions use per-file error handling — locked or protected files are silently skipped.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).

---

<div align="center">
  <sub>Built with 💙 using .NET 8, Blazor Hybrid & MudBlazor</sub>
</div>
