# PL3 Simple Store Simulator

F# + Windows Forms store: browse products, add/remove items in a cart, checkout with the total.

## Run

```bash
dotnet build          # any OS
dotnet run            # Windows only (opens the window)
dotnet fsi tests.fsx  # logic tests, any OS
```

## Team

| Role | Name | Owns |
|------|------|------|
| A — Lead & Integrator | ismail| `Domain.fs`, `Program.fs`, cart side of `UI.fs`, `.fsproj` |
| B — Catalog Owner |awab | `Catalog.fs` |
| C — Cart Logic Owner | osman| `Cart.fs` |
| D — GUI Owner |abdo | `UI.fs` layout + browse |
