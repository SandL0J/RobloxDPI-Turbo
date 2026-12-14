<div align="center">

<p align="right">
  <a href="README.md">🇹🇷 Türkçe</a> &nbsp;|&nbsp; <strong>🇬🇧 English</strong>
</p>

<a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest">
  <img src="docs/assets/banner.svg" alt="VeloDPI" width="100%">
</a>

<br><br>

<p>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest">
    <img src="https://img.shields.io/github/v/release/SandL0J/RobloxDPI-Turbo?style=for-the-badge&logo=github&label=Release&color=10B981&labelColor=0D1520" alt="Latest Release">
  </a>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases">
    <img src="https://img.shields.io/github/downloads/SandL0J/RobloxDPI-Turbo/total?style=for-the-badge&logo=windows&label=Downloads&color=3B82F6&labelColor=0D1520" alt="Total Downloads">
  </a>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/actions/workflows/release.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/SandL0J/RobloxDPI-Turbo/release.yml?style=for-the-badge&logo=githubactions&label=Build&labelColor=0D1520" alt="Build Status">
  </a>
  <img src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-0EA5E9?style=for-the-badge&logo=windows11&labelColor=0D1520" alt="Windows 10/11 x64">
  <img src="https://img.shields.io/badge/Lang-TR%20%2F%20EN-8B5CF6?style=for-the-badge&labelColor=0D1520" alt="TR / EN">
</p>

<p>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest"><strong>⬇️ Download Latest Release</strong></a>
  &nbsp;·&nbsp;
  <a href="#about">About</a>
  &nbsp;·&nbsp;
  <a href="#usage">Quick Start</a>
  &nbsp;·&nbsp;
  <a href="#build">Build from Source</a>
</p>

</div>

---

<a id="about"></a>
## 💡 What is VeloDPI?

**VeloDPI** is a free, open-source native Windows DPI bypass and gaming network optimizer built on in-process WinDivert 2.2 — designed to bypass ISP Deep Packet Inspection **without a VPN**, **without speed/ping loss**, and without external `.cmd` / `.bat` scripts.

- **Not a VPN:** Does not route traffic through remote servers, does not change your IP, and preserves full download/gaming speeds.
- **Independent Profile + Scope + DNS controls:** Mix and match bypass strength (*Light & Fast, Balanced, Classic, Full Power, or an 18-technique Custom Profile*), target scope (*Roblox Only, Discord Only, Roblox + Discord, Country Packs, Custom List, or All Traffic*), and DNS / encrypted DoH.
- **Banking, Government & Anti-Cheat exemptions:** `lists/exclude_whitelist.txt` keeps banking, government, and anti-cheat/launcher traffic completely untouched.
- **Lightest-first wizard & in-app updater:** Automatically finds the lightest working bypass for your ISP, supports Europe-only Roblox region locking, and updates itself in one click from GitHub Releases.
- **Extensible Country Packs:** Drop any country `.txt` list into `lists/countries/` and it appears automatically in the UI with zero code changes.

<div align="center">
  <img src="docs/assets/how-it-works.svg" alt="How VeloDPI Works" width="100%">
</div>

---

<a id="usage"></a>
## 🚀 Quick Start

1. Download the latest `win64.zip` package from **[Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest)** and extract it to a folder.
2. Run **`RobloxDPITurbo.exe`** and accept the UAC prompt.
3. Choose your Profile, Scope, and DNS, then click **`START ENGINE`** *(or click **`Find Lightest`** to auto-configure)*.

**Shortcuts:** `Ctrl + Shift + D` toggles the engine globally · `Ctrl + Shift + O` toggles the in-game mini overlay.

---

<a id="build"></a>
## 🛠️ Build from Source

This repository contains pure source code only (no `.exe`, `.dll`, or `.sys` binaries). You can compile it using the `.NET Framework 4.x x64` compiler built into Windows 10/11:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /target:winexe /platform:x64 /optimize+ /unsafe /utf8output ^
  /win32manifest:src\app.manifest /win32icon:src\app.ico ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.ServiceProcess.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /out:RobloxDPITurbo.exe ^
  src\Program.cs src\AppIcon.cs src\AutoUpdater.cs src\CountryPacks.cs src\IspPresets.cs src\Localization.cs src\RegionBlocker.cs src\NativeWinDivert.cs src\DpiEngine.cs src\NetworkTools.cs src\MainForm.cs
```

To run your self-compiled `RobloxDPITurbo.exe`, place `x64\WinDivert.dll` and `x64\WinDivert64.sys` from the official open-source [WinDivert 2.2.2](https://github.com/basil00/WinDivert/releases/tag/v2.2.2) release next to it. SHA-256 checksums for every release are published in `SHA256SUMS.txt` on the [Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest) page.

---

<div align="center">
  <sub>Licensed under <a href="LICENSE">GPL-3.0</a>. Third-party component licenses are in <a href="licenses"><code>licenses/</code></a> (WinDivert · GoodbyeDPI · getline · uthash).</sub>
</div>
