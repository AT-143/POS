# RestaurantPOS — modern professional UI (recommended)

This product intentionally uses a **contemporary POS layout**, not a pixel copy of legacy desktop POS screenshots.

## Principles

1. **Speed first** — billing, search, and pay are one or two taps; destructive actions are separated from primary CTAs.
2. **Dark, low-glare shell** — sidebar navigation + content canvas; status always visible (network, branch server, sync).
3. **Touch-friendly targets** — minimum ~48dp interactive height on billing actions and product tiles.
4. **Clear money hierarchy** — subtotal → tax → discount → **total**; accent color only on pay and active navigation.
5. **Progressive disclosure** — payment sheet as modal; held orders and discounts grouped below the cart.
6. **Consistency** — shared card panels, search field, segment toggles, and pill status indicators across Desktop (and MAUI Android where applicable).

## Desktop billing layout

| Zone | Role |
|------|------|
| Left rail | Cashier-only sections (billing, ops, reports, kitchen) — admin lives in **Admin Portal** |
| Top bar | Page title + connection/sync pills |
| Column 1 | Categories |
| Column 2 | Search + order type + product grid |
| Column 3 | Bill/token badges, cart, totals, KOT / hold / pay |

## What we avoid

- Dense gray toolbars copied from 1990s ERP POS
- Tiny text-only menus without hierarchy
- Multiple competing accent colors on one screen

## Customization (desktop)

Cashiers open **Appearance** in the sidebar to switch **light/dark**, **accent presets**, **text scale** (100–125%), and **density**. Preferences persist at `%LocalAppData%\RestaurantPOS\ui-preferences.json`.

Billing layout adapts to window width: category rail hides below ~1180px and becomes a dropdown above the product grid.

## Reference

External mood boards (e.g. shared ChatGPT links) are inspiration only; implementation lives in `RestaurantPOS.Desktop/Themes/`, `Services/UiThemeService.cs`, and `Views/BillingView.xaml`.