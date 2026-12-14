# Architecture

## Overview

RestaurantPOS is a multi-tenant SaaS-capable platform with three deployment roles:

1. **Cloud** — organization/branch administration, central reporting, backup.
2. **Branch** — authoritative operational database per branch; works offline from the internet.
3. **Devices** — Windows WPF and Android MAUI clients; SQLite for offline queue/cache.

```mermaid
flowchart TB
  subgraph devices [Devices - same branch LAN]
    WPF[Windows WPF POS]
    AND[Android MAUI POS]
  end

  subgraph branch [Branch site]
    BA[Branch API]
    BP[(Branch PostgreSQL)]
    SW[Sync Worker]
    PW[Print Worker]
  end

  subgraph cloud [Cloud]
    CA[Cloud API]
    CP[(Cloud PostgreSQL)]
  end

  WPF --> BA
  AND --> BA
  BA --> BP
  SW --> BP
  PW --> BP
  SW <-->|outbox/inbox| CA
  CA --> CP
```

## Layering (clean architecture)

| Layer | Projects | Responsibility |
|-------|----------|------------------|
| Domain | `RestaurantPOS.Domain` | Entities, value objects, domain rules, sync abstractions |
| Application | `RestaurantPOS.Application` | Use cases, validators, options, DI extensions |
| Contracts | `RestaurantPOS.Contracts` | Public DTOs shared across hosts |
| Infrastructure | `RestaurantPOS.Infrastructure` | EF Core, printing adapters, external APIs |
| Presentation | Desktop, Android, APIs, AdminPortal, Workers | UI, HTTP, background hosts |

Dependencies point inward only: Presentation → Application → Domain.

## Cross-cutting concerns (milestone 1)

- **DI:** `AddRestaurantPosApplication`, `AddRestaurantPosInfrastructure`
- **Logging:** Microsoft.Extensions.Logging on all hosts
- **Configuration:** `RestaurantPOS` section + connection strings; User Secrets in development
- **Health:** `GET /health`, `GET /api/v1/info` on web hosts

## Communication

- Devices talk only to the **Branch API** on LAN.
- Branch **Sync Worker** pushes/pulls cloud deltas when online.
- **SignalR** (planned) for live order visibility on the branch network.

## Security (planned milestones)

JWT access + refresh rotation, device registration, RBAC, tenant/branch isolation, audit logs.