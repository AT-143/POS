# Development roadmap

## Milestone 1 — Solution foundation ✅

- Solution and project structure
- Central package management, DI, logging, configuration
- Empty EF contexts, health endpoints
- WPF/Android/Admin scaffolds
- Unit, integration, and sync test projects
- Docker Compose (PostgreSQL), CI workflow, architecture docs

## Milestone 2 — Tenancy and auth

- Organization, branch, device, user entities and migrations
- JWT + refresh tokens, RBAC permission matrix
- Device registration and branch pairing
- Admin portal auth shell

## Milestone 3 — Catalog and tax

- Categories, products, variants
- GST module with immutable bill tax snapshots
- Cloud → branch catalog sync

## Milestone 4 — Branch operations core

- Tables, orders, payments, shifts
- Branch API LAN deployment (Windows Service)
- SignalR order visibility

## Milestone 5 — Billing UI (Windows + Android)

**Analytics & reports:** `RestaurantPOS.Analytics`, branch API `/api/v1/analytics/*`, WPF Reports screen, CSV/Excel/PDF export, 14+ unit tests + integration tests.

**Analytics & reports:** `RestaurantPOS.Analytics`, branch API `/api/v1/analytics/*`, WPF Reports UI, CSV/Excel/PDF export. See `RestaurantPOS.Analytics.Tests` and `AnalyticsApiTests`.

**Android (MAUI):** `RestaurantPOS.Android` + `RestaurantPOS.Client` — login, device registration, branch selection, POS/cart, tables, KOT, payment, order history, SQLite offline queue, background sync, LAN/Bluetooth print, branch live poll. See `docs/Android-Build.md`.

- Touch-friendly POS grid, search, splits, reprints
- Offline device SQLite queue

## Milestone 6 — Kitchen, printing, invoices

- KOT flows, print workers, ESC/POS routing
- Invoice template editor and versioning

## Milestone 7 — Inventory, expenses, analytics

- Stock movement, expenses
- Server-side aggregated reporting and exports

## Milestone 8 — Hardening

- Installer (Windows EXE), Android APK pipeline
- Monitoring, backups, update channel
- Performance, security review, penetration testing checklist

## Deferred follow-ups — GST & invoicing (queued)

Tracked for a later session after the initial GST engine + invoice designer foundation.

1. **EF migration (Postgres branch DB)** — Add migration for `BranchGstSettings`, `InvoiceTemplateAssignment`, extended `TaxClassification` / `Bill` columns. Dev SQLite uses `EnsureCreated`; run `dotnet ef migrations add` before production Postgres deploy.

2. **Invoice designer UI** — Logo upload, full label/alignment/margin editor, multiple templates, assign templates to branches and order types (entity + branch API exist; desktop UI partial).

3. **Print worker** — Consume finalized bills from branch DB or sync queue; invoke `PdfInvoiceRenderer` / `ThermalInvoiceRenderer` and route to `Printer` entities.

4. **Desktop offline history** — Persist finalized bills + `TaxSnapshotJson` + template version in local SQLite (not only in pending `bill.finalize` JSON).