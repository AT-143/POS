# RestaurantPOS

Commercial-grade restaurant POS and management system (.NET 10): Windows WPF, Android (MAUI scaffold), cloud API, branch server, workers, and admin portal.

**Repository path:** `e:\new Adi proj\POS`

## Solution

Open `RestaurantPOS.sln` in Visual Studio 2022+ or JetBrains Rider.

```powershell
cd "e:\new Adi proj\POS"
dotnet restore RestaurantPOS.sln
dotnet build RestaurantPOS.sln
dotnet test RestaurantPOS.sln
```

## Projects

| Project | Role |
|---------|------|
| `RestaurantPOS.Domain` | Entities, enums, domain abstractions |
| `RestaurantPOS.Application` | Use cases, options, DI, shared hosting helpers |
| `RestaurantPOS.Contracts` | DTOs and shared API contracts |
| `RestaurantPOS.Infrastructure` | EF Core contexts, persistence, external services |
| `RestaurantPOS.CloudApi` | Central cloud REST API |
| `RestaurantPOS.BranchApi` | Branch LAN server API |
| `RestaurantPOS.SyncWorker` | Branch ↔ cloud synchronization worker |
| `RestaurantPOS.PrintWorker` | Durable print queue worker |
| `RestaurantPOS.Desktop` | WPF Windows POS client |
| `RestaurantPOS.Android` | .NET MAUI Android POS (branch LAN, offline SQLite, Bluetooth/LAN print) |
| `RestaurantPOS.Client` | Shared mobile HTTP/SQLite/sync client layer (Contracts, Domain, Gst) |
| `RestaurantPOS.Analytics` | Date-range engine, sales metrics, chart series composition |
| `RestaurantPOS.AdminPortal` | Blazor admin portal |

## Neon (cloud database)

This repo is linked to Neon project **cold-lake-54082596** (`neon init` writes credentials to `.env.local`, gitignored). **RestaurantPOS.CloudApi** loads that file automatically and uses `DATABASE_URL_UNPOOLED` (or `DATABASE_URL`) as `ConnectionStrings:CloudDatabase`.

With **`Desktop:UseCloudMenuAndBills": true`** (default), the POS uses the **Cloud API** for:

- **Menu** (categories/products, dine-in & takeaway prices) — stored in Neon via the shared operational schema (`BranchDbContext` on the cloud connection).
- **Finalized bills** — `POST /api/v1/bills/finalize` and **Session orders** — `GET /api/v1/bills` (survives app restarts).

The embedded **cloud** child process reads `.env.local` from the install tree (walks up to `RestaurantPOS.sln`); the embedded **branch** API still uses local SQLite for KOT/printers.

- Console: [open project in Neon](https://console.neon.tech/app/projects/cold-lake-54082596)
- Refresh env after branch changes: `neon env pull`
- First cloud start runs EF **cloud + branch** migrations against Neon and seeds demo org/menu if empty.

## Local development (safe — no live Neon data)

**Do not point dev at production:** In `Development`, POS **does not** load `.env.local` (Neon) unless you set `RESTAURANTPOS_ALLOW_NEON_IN_DEV=1`. Use Docker Postgres + local Cloud API instead.

For local Postgres only:

```powershell
cd "e:\new Adi proj\POS"
.\scripts\start-dev-local.ps1
```

That sets `RESTAURANTPOS_LOCAL_DATABASE_ONLY=1`, starts Docker Postgres, Cloud API (5031), Branch API (5030, SQLite), and the WPF POS. Fresh empty DB: login `admin@demo.local` / `Password123!`.

**Clone Neon into local Postgres** (read-only on Neon; app still uses local DB only):

```powershell
.\scripts\clone-neon-to-local-postgres.ps1 -Force
.\scripts\start-dev-local.ps1
```

After a clone, sign in with the same cloud admin user as Neon (not the demo seed). Live Neon is not used while `RESTAURANTPOS_LOCAL_DATABASE_ONLY=1`.

## Local infrastructure

Start PostgreSQL for development:

```powershell
docker compose up -d
```

- Cloud DB: `localhost:5432` → `restaurantpos_cloud`
- Branch DB: `localhost:5433` → `restaurantpos_branch`

Default dev credentials are in `docker-compose.yml` (development only).

## Configuration

All hosts share the `RestaurantPOS` configuration section (see `appsettings.json` per project). Connection strings:

- `ConnectionStrings:CloudDatabase`
- `ConnectionStrings:BranchDatabase`

If PostgreSQL is unavailable at startup, branch/cloud contexts fall back to local SQLite files under the application base directory (scaffold only).

## Documentation

- [Architecture.md](Architecture.md)
- [DatabaseDesign.md](DatabaseDesign.md)
- [API-Specification.md](API-Specification.md)
- [Offline-Sync-Design.md](Offline-Sync-Design.md)
- [Development-Roadmap.md](Development-Roadmap.md)
- [docs/SPECIFICATION.md](docs/SPECIFICATION.md) — master product specification

## Windows POS desktop

```powershell
cd "e:\new Adi proj\POS\src\RestaurantPOS.Desktop"
dotnet run
```

By default the client uses the **sample catalog** (`Desktop:UseSampleCatalog` in `appsettings.json`) so billing works without the branch server. Local SQLite (`%LocalAppData%\RestaurantPOS\pos-local.db`) stores held orders and pending KOT/payment transactions for outage recovery.

With **`Desktop:AutoStartEmbeddedServers": true`** (default), launching `RestaurantPOS.Desktop.exe` also starts **branch** (`localhost:5030`) and **cloud** (`localhost:5031`) APIs in hidden background processes—no separate console windows. API binaries must live under `servers\branch` and `servers\cloud` (use `scripts\publish-desktop-bundle.ps1`). Logs: `%LocalAppData%\RestaurantPOS\logs\`.

Embedded APIs use SQLite under `%LocalAppData%\RestaurantPOS\servers\`. Standalone cloud API development can still use Neon via repo `.env.local`.

To use the branch API for live catalog/KOT, set `UseSampleCatalog` to `false`, and sign in under **Settings** (dev user `admin@demo.local` / `Password123!` from cloud seed).

Status bar shows **network**, **branch**, **cloud**, and **sync** (pending queue depth).

## Current milestone

**Milestone 2 (backend):** EF schemas, migrations, auth, branch/cloud APIs, integration tests.

**WPF POS (in progress):** MVVM billing UI (categories, search, cart, hold/resume, KOT, discounts, payment), navigation shell, offline catalog cache, `RestaurantPOS.Desktop.Tests` (9 tests). Operations / Reports / Live View screens are placeholders for the next milestone.