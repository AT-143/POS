# Windows installer (single Setup.exe)

Use this to ship **one installer** that any Windows 10/11 PC (64-bit) can run. After install, **Chittibabu POS** appears in the **Start menu** (and optionally on the desktop).

## One-time on your build PC

1. [.NET SDK](https://dotnet.microsoft.com/download) (same major version as the repo).
2. [Inno Setup 6](https://jrsoftware.org/isinfo.php) (free).

## Build the installer

From the `POS` folder in PowerShell:

```powershell
.\scripts\build-windows-installer.ps1
```

This will:

1. Publish the desktop app + embedded APIs as a **self-contained** bundle (no separate .NET install on counters).
2. Compile `installer\RestaurantPOS.iss` into a single setup executable.

Output (typical path):

`publish\ChittibabuPOS-Setup-1.0.0-win-x64.exe`

Copy **only that `.exe`** to USB, WhatsApp, or download link — counters double-click it and follow the wizard.

## On each counter PC

1. Run `ChittibabuPOS-Setup-…-win-x64.exe`.
2. Choose install location (default is fine).
3. Optional: tick **Create a desktop shortcut**.
4. Finish — launch from **Start → Chittibabu POS** or the desktop icon.

Uninstall: **Settings → Apps → Chittibabu POS → Uninstall**.

## Smaller installer (needs .NET on the PC)

If counters already have **.NET Desktop Runtime** installed:

```powershell
.\scripts\build-windows-installer.ps1 -SkipSelfContained
```

## Production notes

- `publish-desktop-bundle.ps1` copies `POS\.env.local` into the bundle when present. For shop-wide installers, use a production `.env.local` (Neon URLs + admin seed) **before** building, or configure env vars on each PC after install.
- Bump `AppVersion` in `installer\RestaurantPOS.iss` for each release so Windows shows the correct version in Apps.
- Installer targets **64-bit Windows** (`win-x64`). ARM Windows tablets need a separate `win-arm64` publish (not included in the default script).