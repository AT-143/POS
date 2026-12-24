# Chittibabu Waiter — Dine-In Table Ordering App

Android waiter ordering app for **Chittibabu Kodi Pulav** (Andhra Kitchen). Connects over local Wi-Fi to the Windows counter PC running **RestaurantPOS** with the Branch API and Cloud API. Changes appear on the counter PC **Tables** view within ~5 seconds (server is the shared source of truth).

> Payment and final GST bill printing stay on the counter POS only. There is no local SQLite `Users` table — authentication happens strictly through the counter PC APIs on Wi-Fi.

---

## Menu catalog

Load **categories and products together** from **Cloud API** (`5031`) with the Bearer token from `lan-access` — same menu as the desktop counter. Branch API (`5030`) is only a fallback if cloud is empty. Table orders and KOT still use Branch.

---

## Default LAN URLs (Editable in Settings)

- **Branch API**: `http://192.168.0.135:5030`
- **Cloud API**: `http://192.168.0.135:5031`

Use the counter PC's Wi-Fi IPv4 address from Windows `ipconfig` (never `127.0.0.1`).

---

## Startup & Auth Flow (No Login Screen When APIs Are Healthy)

1. On app open (or when tapping **Connect / Retry**), the app calls both:
   - `GET {BranchUrl}/health`
   - `GET {CloudUrl}/health`
2. If **both** return HTTP 200 with `"status": "Healthy"`:
   - Sends `POST {CloudUrl}/api/v1/auth/lan-access` with an **empty body** (no email, no password).
   - Encrypts and stores the returned `accessToken` (and optional `refreshToken` / `branchId`) via Android Keystore + DataStore.
   - Opens the **Tables** screen immediately with a green **Connected** badge.
3. If either health check fails:
   - Shows the **Connect** screen with Branch + Cloud URL fields, **Save**, and **Connect / Retry** (no password fields shown by default).
   - Displays clear status errors: **Branch offline**, **Cloud offline**, or **Cannot reach PC — check Wi-Fi and firewall ports 5030–5031**.
4. **Advanced fallback (collapsed)**:
   - Only inside the collapsed **Advanced** card on the Connect/Settings screen, an optional `POST {CloudUrl}/api/v1/auth/login` form is available if `lan-access` returns 404 or fails.

---

## Building the APK

```bash
./gradlew :app:assembleDebug
```
Output APK: `app/build/outputs/apk/debug/app-debug.apk`

---

## Windows Firewall Rules (Counter PC)

Run in an elevated Command Prompt on the counter PC:
```cmd
netsh advfirewall firewall add rule name="RestaurantPOS Branch API" dir=in action=allow protocol=TCP localport=5030
netsh advfirewall firewall add rule name="RestaurantPOS Cloud API" dir=in action=allow protocol=TCP localport=5031
```

---

## API Endpoints Used

| Purpose | Method & Path | Server |
| --- | --- | --- |
| Branch health | `GET /health` | Branch (5030) |
| Cloud health | `GET /health` | Cloud (5031) |
| Passwordless LAN access | `POST /api/v1/auth/lan-access` (empty body) | Cloud (5031) |
| Optional fallback login | `POST /api/v1/auth/login` | Cloud (5031) |
| Categories | `GET /api/v1/categories` | Branch (5030) |
| Menu products | `GET /api/v1/products` | Branch (5030) |
| List tables (1–8) | `GET /api/v1/dining/tables` (polled every 5s) | Branch (5030) |
| Table order detail | `GET /api/v1/dining/tables/{n}/order` | Branch (5030) |
| Save cart lines | `PUT /api/v1/dining/tables/{n}/order` (`merge: true`) | Branch (5030) |
| Send KOT | `POST /api/v1/dining/tables/{n}/kot` | Branch (5030) |
| Clear table | `DELETE /api/v1/dining/tables/{n}/order` | Branch (5030) |

All Branch API calls (except `/health`) send `Authorization: Bearer <accessToken>`.

---

## Local Storage (No Users Table)

- **DataStore + Android Keystore**: saved Branch/Cloud URLs, encrypted `accessToken`, `refreshToken`, `branchId`, `userId`, `organizationId`.
- **Room (`chittibabu_waiter.db`)**: only `categories`, `products` (menu cache), and `pending_order_lines` (offline queue). When the Branch API is offline, saved cart lines are queued in FIFO order and auto-synced via `PUT /api/v1/dining/tables/{n}/order` once Wi-Fi / Branch API reconnects.
