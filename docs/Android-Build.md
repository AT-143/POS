# Android MAUI POS — device testing and signed APK

## Prerequisites

- .NET 10 SDK with MAUI Android workload: `dotnet workload install maui-android`
- Android SDK (installed with the workload)
- Physical device with **USB debugging** enabled, on the same Wi‑Fi as the branch server
- Branch API reachable at `http://<branch-lan-ip>:5030` (no public internet required for billing)

## Configure branch URLs

Edit `src/RestaurantPOS.Android/appsettings.json` before building, or set URLs on the **Device setup** screen and restart the app.

```json
"BranchApiBaseUrl": "http://192.168.1.10:5030",
"CloudApiBaseUrl": "http://192.168.1.10:5031"
```

Cleartext HTTP is enabled in `AndroidManifest.xml` for LAN APIs.

## Run on a physical device (debug)

```powershell
cd "e:\new Adi proj\POS\src\RestaurantPOS.Android"
dotnet build -f net10.0-android -t:Run -p:AndroidAttachDebugger=true
```

Or deploy from Visual Studio with the device selected.

Demo login (cloud/branch seed): `admin@demo.local` / `Password123!`

## Signed release APK

1. Create a keystore (once):

```powershell
keytool -genkeypair -v -keystore restaurantpos.keystore -alias restaurantpos -keyalg RSA -keysize 2048 -validity 10000
```

Place `restaurantpos.keystore` in `src/RestaurantPOS.Android/`.

2. Build release APK:

```powershell
.\scripts\build-android-release.ps1 -SigningStorePass "your-store-pass" -SigningKeyPass "your-key-pass"
```

Output: `src/RestaurantPOS.Android/bin/Release/net10.0-android/publish/`

## Connection indicators (title bar)

| State | Meaning |
|--------|---------|
| Disconnected from branch server | `/health` on branch API failed |
| Cloud sync pending | SQLite recovery queue has unsynced KOT/bills |
| Fully synchronized | Branch reachable and queue empty |

## Offline behaviour

- Catalog is cached in SQLite when the branch API has been reachable.
- KOT and bill finalize operations are written to the recovery queue first.
- `BackgroundSyncService` uploads pending items when the branch API is online.