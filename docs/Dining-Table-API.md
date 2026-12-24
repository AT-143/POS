# Dine-in table orders — Branch API (for waiter Android / LAN)

Counter PC runs **Branch API** on **port 5030**. Phone and desktop use the **same Wi‑Fi**. Login uses **Cloud API** (port 5031) JWT; pass `Authorization: Bearer <token>` to Branch.

## Auth

```http
POST http://<PC_IP>:5031/api/v1/auth/login
Content-Type: application/json

{ "email": "admin@example.com", "password": "..." }
```

Response includes `accessToken` — use on all Branch calls below.

## Health

```http
GET http://<PC_IP>:5030/health
```

## Catalog (waiter menu — use **Cloud API**, same as counter PC)

The counter keeps the real menu in **Cloud API** (Postgres). Branch SQLite may only have demo items until the desktop has synced once.

```http
GET http://<PC_IP>:5031/api/v1/categories
GET http://<PC_IP>:5031/api/v1/products
Authorization: Bearer <accessToken>
```

After desktop POS is running and signed in, it also **replicates** the menu to Branch so these work too:

```http
GET http://<PC_IP>:5030/api/v1/categories
GET http://<PC_IP>:5030/api/v1/products
Authorization: Bearer <accessToken>
```

## Table orders (new)

Base path: `/api/v1/dining/tables`  
Requires permission `orders.write`.

### List all tables (summaries)

```http
GET /api/v1/dining/tables
```

Response: array of:

```json
{
  "tableNumber": 5,
  "isOccupied": true,
  "itemCount": 3,
  "grandTotal": 750.0,
  "itemNames": ["Gongura pulav full ×1", "mixed pulav ×1"],
  "updatedAtUtc": "2026-12-24T15:40:00Z"
}
```

### Get open order for one table

```http
GET /api/v1/dining/tables/{tableNumber}/order
```

404 if empty. Example body:

```json
{
  "tableNumber": 5,
  "orderType": "DineIn",
  "billNumber": "BL261224-0067",
  "tokenNumber": "T067",
  "discountAmount": 0,
  "isGstEnabled": true,
  "lines": [
    {
      "productId": "9891929f-35fd-453b-ae59-437ddc48f4a2",
      "productName": "Gongura joint pulav full",
      "unitPrice": 400,
      "quantity": 1,
      "notes": null
    }
  ],
  "updatedAtUtc": "2026-12-24T15:40:00Z"
}
```

### Replace or merge cart

```http
PUT /api/v1/dining/tables/{tableNumber}/order
Content-Type: application/json

{
  "lines": [
    { "productId": "...", "productName": "", "unitPrice": 0, "quantity": 2, "notes": "less spicy" }
  ],
  "merge": true,
  "discountAmount": 0,
  "isGstEnabled": true
}
```

When `merge` is `true`, quantities add per `(productId + notes)`. Names/prices are filled from branch catalog when omitted.

### Add one line (shortcut)

```http
POST /api/v1/dining/tables/{tableNumber}/lines
Content-Type: application/json

{ "productId": "...", "quantity": 1, "notes": null }
```

### Clear table (after bill paid on counter)

```http
DELETE /api/v1/dining/tables/{tableNumber}/order
```

## Desktop POS

WPF **Tables** view polls `GET /api/v1/dining/tables` every 5s when signed in. Saving a table cart on the counter `PUT`s to the same API.

## Firewall

Allow inbound **TCP 5030** (Branch) and **5031** (Cloud login) on the counter PC.

## Table numbers

`1` … `8` (`DiningTableConstants.TableCount`).