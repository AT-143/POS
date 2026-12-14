# Offline sync design

## Goals

- Branch continues operating without internet.
- Devices continue billing offline; accepted bills are never lost.
- When connectivity returns, changes replicate to cloud deterministically.

## Patterns

| Pattern | Usage |
|---------|--------|
| Outbox | Branch/device writes business row + outbox entry in one transaction |
| Inbox | Receiver deduplicates by `(OrganizationId, IdempotencyKey)` or message ID |
| Checkpoints | Per-device or per-branch cursor for incremental pull |
| Version field | Optimistic concurrency; conflicts surfaced, not silently merged |

## Message lifecycle

```mermaid
sequenceDiagram
  participant Device
  participant BranchDB as Branch PostgreSQL
  participant BranchAPI as Branch API
  participant Worker as Sync Worker
  participant Cloud as Cloud API

  Device->>BranchAPI: Finalize bill (LAN)
  BranchAPI->>BranchDB: Bill + Outbox (single transaction)
  Worker->>BranchDB: Read pending outbox
  Worker->>Cloud: POST /api/v1/sync/messages
  Cloud-->>Worker: ACK + server checkpoint
  Worker->>BranchDB: Mark synchronized
```

## Idempotency

- Cloud and branch handlers must be **idempotent** on message primary key.
- Retries use exponential backoff with jitter.
- Failed messages move to a dead-letter state with operator visibility.

## Conflict rules

- **Finalized financial records** are append-only; corrections use refund/return workflows.
- Master data (menu) uses branch-wins or cloud-wins per entity type (documented per module).
- Conflicts create `SyncStatus.Conflict` rows and audit entries — no silent overwrite.

## Device SQLite

- Pending uploads queued locally when branch API unreachable.
- On reconnect, device replays queue to branch API with idempotency keys.

## Milestone 1 status

Domain sync abstractions (`ISyncTrackable`, `SyncStatus`) and worker/API hosts are scaffolded. Outbox tables, transport protocol, and reconciliation jobs come in the dedicated sync milestone.