# API specification

## Conventions (target)

- REST over HTTPS (branch API also serves LAN HTTP in controlled deployments).
- Base paths: `/api/v1/...`
- JSON request/response bodies.
- Problem Details (`RFC 7807`) for errors.
- JWT bearer authentication (milestones 2+).
- `Idempotency-Key` header on mutating device requests.

## Milestone 1 endpoints (implemented)

| Method | Path | Hosts | Description |
|--------|------|-------|-------------|
| GET | `/health` | Cloud API, Branch API, Admin Portal | Liveness + service metadata |
| GET | `/api/v1/info` | Cloud API, Branch API | Service name, role, version |

### `GET /health` response

```json
{
  "status": "Healthy",
  "service": "RestaurantPOS.BranchApi",
  "environment": "Development",
  "timestampUtc": "2026-12-05T10:00:00Z"
}
```

## Planned API surface (by module)

| Module | Cloud API | Branch API |
|--------|-----------|------------|
| Auth | `/api/v1/auth/*` | `/api/v1/auth/*` |
| Organizations | `/api/v1/organizations/*` | — |
| Branches | `/api/v1/branches/*` | `/api/v1/branch/settings` |
| Devices | `/api/v1/devices/*` | `/api/v1/devices/*` |
| Catalog | sync down | `/api/v1/menu/*` |
| Orders & billing | reporting sync | `/api/v1/orders/*`, `/api/v1/bills/*` |
| KOT / print | — | `/api/v1/kot/*`, `/api/v1/print-jobs/*` |
| Analytics | `/api/v1/analytics/*` | `/api/v1/analytics/*` (aggregated) |
| Sync | `/api/v1/sync/*` | `/api/v1/sync/*` |

OpenAPI documents exposed in Development via `MapOpenApi()` on API projects.

SignalR hubs (planned): branch order board, kitchen display, print status.