# PL3 Simple Store Simulator

F# + Windows Forms store: browse products, add/remove items in a cart, checkout with the total.

## Run

```bash
dotnet build          # any OS
dotnet run            # Windows only (opens the window)
dotnet fsi tests.fsx  # logic tests, any OS
```

## Screenshots

### Browse products

![Catalog with Apple selected, its description below the list, and an empty cart](screenshots/catalog.png)

### Search and add to the cart

![Search results for “coffe” with two breads and five coffees in the cart, totaling 499.00](screenshots/cart.png)

### Checkout

![Receipt showing seven items, a total of 499.00, and the saved text file location](screenshots/receipt.png)

## Team

| Role | Name | Owns |
|------|------|------|
| A — Lead & Integrator | ismail| `Domain.fs`, `Program.fs`, cart side of `UI.fs`, `.fsproj` |
| B — Catalog Owner |awab | `Catalog.fs` |
| C — Cart Logic Owner |abdo | `Cart.fs` (add, removeOne, total, summary, receipt), cart tests, receipt to .txt |
| D — GUI Owner |osman | `UI.fs` layout + browse |
