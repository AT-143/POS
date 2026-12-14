# RestaurantPOS — client demo (local)

## Start stack (PowerShell)

```powershell
cd "e:\new Adi proj\POS"
.\scripts\start-demo.ps1
```

Or manually:

1. `docker compose up -d` (cloud Postgres)
2. Cloud API: `dotnet run --project src\RestaurantPOS.CloudApi --launch-profile http`
3. Branch API (SQLite ok for demo):
   ```powershell
   $env:Testing__SqliteDatabasePath = "e:\new Adi proj\POS\data\branch-demo.db"
   dotnet run --project src\RestaurantPOS.BranchApi --launch-profile http
   ```
4. Desktop:
   ```powershell
   Start-Process -WorkingDirectory src\RestaurantPOS.Desktop\bin\Release\net10.0-windows `
     .\RestaurantPOS.Desktop.exe
   ```

## Demo login

`appsettings.json` uses **DemoAutoSignIn** with `admin@demo.local` / `Password123!` (cloud + branch JWT).

## Suggested walkthrough (5–8 minutes)

1. **Billing** — pick category, add items (e.g. Chicken Curry, Masala Dosa).
2. **Bill preview** — review thermal invoice layout before payment.
3. **Send KOT** — KOT print preview opens; ticket appears on **Live kitchen**.
4. **Live kitchen** — mark **Ready** → **Served** (auto-refresh every 8s).
5. **Take payment** — Cash/Card/UPI → bill print preview after pay.
6. **Operations** — management hub (menu, categories, session orders).
7. **Reports** — pick date range, export (branch API must be up + signed in).

## URLs

| Service | URL |
|---------|-----|
| Branch API | http://localhost:5030/health |
| Cloud API | http://localhost:5031/health |