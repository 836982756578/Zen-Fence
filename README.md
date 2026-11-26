<div align="center">

# ☯️ Zen Fence

### Ultra-Lightweight Acrylic Desktop Icon Organizer & Live Folder Portals for Windows 10/11

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/836982756578/Zen-Fence)
[![Languages](https://img.shields.io/badge/Languages-English%20%7C%20T%C3%BCrk%C3%A7e-6366F1?style=for-the-badge)](https://github.com/836982756578/Zen-Fence)
[![License](https://img.shields.io/badge/License-MIT-22C55E?style=for-the-badge)](LICENSE)
[![Latest Release](https://img.shields.io/github/v/release/836982756578/Zen-Fence?style=for-the-badge&label=Download%20Latest&color=0EA5E9)](https://github.com/836982756578/Zen-Fence/releases/latest)

<br />

<img src="docs/screenshots/showcase.png" width="100%" alt="Zen Fence Desktop Organizer Showcase" />

</div>

---

## ✨ Overview

**Zen Fence** is a 100% standalone, zero-install portable desktop organizer for Windows 10 and Windows 11. Built in native C# WPF with hardware-accelerated Windows Acrylic blur and an ultra-low memory footprint (~3–5 MB RAM), it lets you group desktop shortcuts, pin live-synced Folder Portals, roll fences up to screen edges, and double-click the desktop to hide icons instantly.

---

## 🚀 Key Features

| Feature | Description |
| :--- | :--- |
| 🌐 **English & Turkish (`EN / TR`) Support** | Built-in bilingual UI with instant `EN / TR` switching from the system tray, fence context menu, or About dialog. Persists your choice automatically in `%APPDATA%\ZenFence\lang.txt`. |
| 🧊 **Real Windows Acrylic Blur** | Hardware-accelerated frosted glass shading behind each fence with customizable color themes and opacity sliders. |
| 📑 **Tabbed Fence Groups** | Combine multiple categories (e.g., `🚀 Productivity`, `🎮 Games`, `🛠️ Dev Tools`) inside a single fence with one-click tab switching. |
| 📂 **Live Folder Portals** | Mirror any folder on your PC directly onto the desktop with real-time `FileSystemWatcher` synchronization. |
| 🔍 **Instant In-Fence Search (`Ctrl+F`)** | Filter shortcuts and files inside any fence in real time with a sleek inline search bar. |
| 🖱️ **Desktop Double-Click Quick-Hide** | Double-click empty desktop wallpaper to instantly hide or restore desktop icons, Zen fences, or both. |
| 🔼 **Smart Edge Roll-Up (Zen Roll-Up)** | Dock a fence to any screen edge to automatically collapse it into a slim title bar; hover to smoothly expand. |
| ⚡ **Auto-Organize Desktop Files** | Automatically routes newly dropped images, documents, and installers into dedicated Zen fences. |
| 👁️ **3 View Modes & Smart Sorting** | Switch between Large Icons (`48×48`), Compact Icons (`32×32`), and Details List view; sort by Name, Date, or Type. |
| 💾 **Layout Snapshots & Position Lock** | Lock fence positions/sizes against accidental drags and save/restore full desktop layout snapshots anytime. |
| 🪶 **Zero-Install Portable (~5 MB RAM)** | Runs directly from a single `.exe` with built-in working-set trimming and zero background CPU bloat. |

---

## 📥 Installation & Usage

1. Download the latest portable executable (`ZenFence.exe`) from the [Latest Release](https://github.com/836982756578/Zen-Fence/releases/latest) page.
2. Run `ZenFence.exe` directly — no installer or administrator privileges required.
3. Right-click any fence header or the **☯️ System Tray icon** to:
   - Switch language between **English (`EN`)** and **Türkçe (`TR`)**.
   - Create new fences, add tabs, or link a **Live Folder Portal**.
   - Customize Acrylic glass colors, opacity, auto-organize rules, and layout snapshots.

---

## 🛠️ Build from Source

Zen Fence compiles directly using the built-in Windows .NET Framework 4.0 C# compiler (`csc.exe`) with zero external SDK dependencies:

```powershell
git clone https://github.com/836982756578/Zen-Fence.git
cd Zen-Fence
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Build outputs:
- `ZenFence.exe`
- `Zen.exe` (compatibility copy)

---

## 📄 License

Developed by **[Serkan ŞENTÜRK](https://github.com/836982756578)**.  
Released under the [MIT License](LICENSE).
