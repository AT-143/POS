# Database design

## Storage tiers

| Tier | Engine | Scope | Purpose |
|------|--------|-------|---------|
| Cloud | PostgreSQL | Platform | Organizations, branches, central reporting, licensing |
| Branch | PostgreSQL | Single branch | Authoritative menus, orders, bills, inventory, shifts |
| Device | SQLite | Single terminal | Offline outbox, cache, recovery queue |

EF Core contexts (milestone 1 — empty schemas):

- `CloudDbContext` — cloud PostgreSQL
- `BranchDbContext` — branch PostgreSQL
- Device SQLite context — added with device module

## Identity and sync columns (all syncable tables)

Every business table will include:

| Column | Type | Notes |
|--------|------|-------|
| `Id` | `uuid` | Primary key |
| `OrganizationId` | `uuid` | Tenant |
| `BranchId` | `uuid` | Nullable on org-level rows |
| `DeviceId` | `uuid` | Originating device when applicable |
| `UserId` | `uuid` | Acting user |
| `CreatedAtUtc` | `timestamptz` | |
| `UpdatedAtUtc` | `timestamptz` | |
| `Version` | `bigint` | Optimistic concurrency |
| `SyncStatus` | `smallint` | Pending, InProgress, Synchronized, Conflict, Failed |

Domain mirror: `ISyncTrackable`, `SyncRecordMetadata`.

## Planned major aggregates

- Tenancy: Organization, Branch, Device, User, Role
- Catalog: Category, Product, Variant, TaxProfile
- Operations: Order, OrderLine, Payment, Shift, Table
- Finance: Bill, BillTaxSnapshot, InvoiceTemplateVersion
- Kitchen: KotTicket, KotLine
- System: OutboxMessage, InboxMessage, AuditLog, SyncCheckpoint

## Migrations

- Separate migration history per context (cloud vs branch).
- Migrations live under `RestaurantPOS.Infrastructure/Persistence/Migrations/{Cloud|Branch}` (to be added per module).

## Historical financial data

Finalized bills store immutable line, tax, and template version snapshots — never recompute from current tax settings.