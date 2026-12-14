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
  <img src="https://img.shields.io/badge/Language-TR%20%2F%20EN-8B5CF6?style=for-the-badge&labelColor=0D1520" alt="TR / EN">
</p>

<p>
  <a href="#about">What is it?</a>
  &nbsp;·&nbsp;
  <a href="#screenshots">Screenshots</a>
  &nbsp;·&nbsp;
  <a href="#features">Features</a>
  &nbsp;·&nbsp;
  <a href="#whats-new">What's New (v1.5.5)</a>
  &nbsp;·&nbsp;
  <a href="#quick-start">Quick Start</a>
  &nbsp;·&nbsp;
  <a href="CHANGELOG.md">Changelog</a>
  &nbsp;·&nbsp;
  <a href="https://sandl0j.github.io/RobloxDPI-Turbo/">Website</a>
</p>

</div>

---

<a id="about"></a>
## 💡 What is VeloDPI?

**VeloDPI** is a free, open-source Windows DPI bypass hobby project built to overcome ISP Deep Packet Inspection (DPI) filters without using a VPN, without losing internet speed or ping, and without messing with `.cmd` / `.bat` scripts.

- **Not a VPN:** Doesn't slow down your connection or change your IP address.
- **Safe by default:** Banking sites, government portals, and anti-cheat systems (Valorant, EasyAC, BattlEye, Steam, Epic) are automatically bypassed.
- **All-in-one app:** No external `goodbyedpi.exe` setup needed — just extract and click one button.

<div align="center">
  <img src="docs/assets/how-it-works.svg" alt="How VeloDPI Works — Live Traffic Flow" width="100%">
</div>

---

<a id="screenshots"></a>
## 🖥️ Screenshots (`v1.5.5`)

<div align="center">

<img src="docs/assets/hero.png" alt="VeloDPI v1.5.5 Overview" width="100%">

<br><br>

<table>
  <tr>
    <td width="58%" align="center" valign="middle">
      <img src="docs/assets/screen-settings.png" alt="Settings and Lists" width="100%"><br>
      <sub><strong>Settings &amp; Lists</strong> — ISP presets, safe whitelist, and custom domains</sub>
    </td>
    <td width="42%" align="center" valign="middle">
      <img src="docs/assets/screen-compact.png" alt="Compact Mode" width="100%"><br>
      <sub><strong>Compact Mode</strong> — Minimal one-click toggle view</sub>
    </td>
  </tr>
</table>

</div>

---

<a id="features"></a>
## ⚙️ What It Does

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-bolt.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Auto-Finds the Lightest Setting</strong><br><br>
      Tests 6 tiers from lightest to strongest and stops at the first one that works, avoiding unnecessary overhead.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-shield.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Bank &amp; Anti-Cheat Whitelist</strong><br><br>
      Automatically ignores banks, e-Devlet, Valorant (Vanguard), EasyAC, BattlEye, Steam, and Epic traffic.
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-mic.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Fixes Voice (RTC) Connections</strong><br><br>
      Resolves stuck <code>RTC Connecting</code> voice channels without touching game UDP packets.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-lock.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Encrypted DNS (DoH) Failover</strong><br><br>
      Switches smoothly between Cloudflare, AdGuard, Google, and OpenDNS to prevent DNS blocks.
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-isp.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>ISP Presets &amp; EU Region Filter</strong><br><br>
      Quick ISP profiles plus optional European-only game server routing for lower ping.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-gauge.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Silent Game Mode &amp; Auto-Heal</strong><br><br>
      Pauses background checks while playing, remembers your network profile, and recovers on drops.
    </td>
  </tr>
</table>

---

<a id="whats-new"></a>
## 🆕 What's New (`v1.5.5`)

<!-- RELEASE-HIGHLIGHTS:START -->
> [!TIP]
> See [CHANGELOG.md](CHANGELOG.md) for the full release history.

- 🔄 **One-Click Updater:** Check for new releases and update directly inside the app with SHA-256 verification.
- 🌐 **Built-in ISP Presets:** Ready-to-use presets for Superonline Fiber, Türk Telekom, TurkNet, and Kablonet.
- 🇪🇺 **EU Region Filter:** Optionally block non-EU game servers to stay on low-ping European lobbies (Frankfurt, Amsterdam, London, Warsaw, Paris).
- 🌍 **TR / EN Language Switch:** Switch between Turkish and English right from the app.
<!-- RELEASE-HIGHLIGHTS:END -->

---

<a id="quick-start"></a>
## 🚀 Quick Start

1. Download `RobloxDPI-Turbo-v1.5.5-win64.zip` from **[Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest)** and extract it into a new folder.
2. Run **`RobloxDPITurbo.exe`** and accept the Administrator prompt.
3. Click **`Find Lightest`** — the wizard automatically finds the lightest working setting for your connection and starts the engine.

> [!NOTE]
> Closing the window with **`X`** stops the engine and exits completely. Use **`Background`** *(or **`Tray`** in Compact Mode)* to keep it running quietly in the system tray.

**Shortcuts:**
- <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>D</kbd> — Toggle engine on / off globally
- <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>O</kbd> — Show / hide in-game mini ping overlay

---

## 🛠️ Build from Source

<details>
<summary><strong>📦 Compile with Built-in Windows Tools &amp; SHA-256</strong></summary>

<br>

Compiles with the built-in Windows `.NET Framework 4.x x64` compiler (`csc.exe`):

```cmd
C:\Windows\Microsoft.NET\Framework64\v1.5.5\csc.exe ^
  /target:winexe /platform:x64 /optimize+ /unsafe /utf8output ^
  /win32manifest:src\app.manifest /win32icon:src\app.ico ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.ServiceProcess.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /out:RobloxDPITurbo.exe ^
  src\Program.cs src\AppIcon.cs src\AutoUpdater.cs src\IspPresets.cs src\Localization.cs src\RegionBlocker.cs src\NativeWinDivert.cs src\DpiEngine.cs src\NetworkTools.cs src\MainForm.cs
```

<!-- RELEASE-SHA:START -->
- **Version:** `v1.5.5`
- **Binary:** `RobloxDPITurbo.exe` (`748.032` bytes)
- **SHA-256:** `43DE9A578CE7558CEB95ACA7546EA0843BB87B7075387A0AAB183F5E31440A30`
<!-- RELEASE-SHA:END -->

</details>

---

<div align="center">
  <p>This is a free open-source hobby project. If it helped you, feel free to leave a ⭐ or open an <a href="https://github.com/SandL0J/RobloxDPI-Turbo/issues">Issue</a> with feedback!</p>
  <sub>Third-party open-source component licenses are in <a href="licenses"><code>licenses/</code></a> (WinDivert · GoodbyeDPI · getline · uthash).</sub>
</div>
