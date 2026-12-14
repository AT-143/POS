# RestaurantPOS — Master project specification

This file is the authoritative product brief for the POS repository. Implementation rules live in `.cursor/rules/restaurant-pos.mdc`.

## Product summary

Multi-tenant restaurant POS and management:

- **Windows** desktop (WPF, MVVM, EXE installer)
- **Android** (.NET MAUI, APK)
- **Cloud backend** (ASP.NET Core, PostgreSQL)
- **Branch server** (ASP.NET Core, local PostgreSQL, offline-capable)
- Offline billing, LAN order sharing, cloud sync when online
- GST/tax, invoice templates, thermal/KOT printing, analytics

## Technology stack

| Area | Stack |
|------|--------|
| Windows | C#, WPF, MVVM, CommunityToolkit.Mvvm, SQLite device cache, ESC/POS |
| Android | C#, .NET MAUI, MVVM, SQLite, Bluetooth/network printers |
| Cloud | ASP.NET Core Web API, EF Core, PostgreSQL, SignalR, JWT, background workers |
| Branch | Branch API, PostgreSQL, sync worker, print worker, Windows Service |

## Architecture principles

1. Cloud PostgreSQL — centralized administration and reporting.
2. Branch PostgreSQL — authoritative branch operations (works without internet).
3. Device SQLite — offline queue and cache.
4. UUIDs for all syncable records.
5. Outbox/inbox sync, idempotency, retries, audit logging.
6. Never lose an accepted bill due to network failure.

## Application modules (24)

Authentication; organizations; branches; devices; users/roles; menu categories; products/variants; billing/orders; GST/tax; invoice customization; KOT; tables; takeaway/pickup; payments; printers; cashier shifts; expenses; inventory; analytics; reports; offline sync; audit logs; settings; software updates.

## Billing, GST, invoices, analytics, printing, sync, security

See root documentation:

- [Architecture.md](../Architecture.md)
- [DatabaseDesign.md](../DatabaseDesign.md)
- [API-Specification.md](../API-Specification.md)
- [Offline-Sync-Design.md](../Offline-Sync-Design.md)

Key non-negotiables:

- Tax calculated by configured rules; presentation toggles must not remove legal tax.
- Permanent tax snapshot on every finalized bill.
- Invoice template version stored with historical bills.
- Analytics use server-side aggregation (no full transaction download to desktop).

## Development process

1. Inspect structure and docs before coding.
2. One module at a time: implement → build → test → document.
3. Clean architecture with migrations; no hardcoded production secrets.

## First milestone scope

Repository structure, shared domain/application/contracts/infrastructure, cloud and branch APIs, sync and print workers, test projects, Docker Compose, CI, architecture documentation — **no full billing UI** until foundation is verified.