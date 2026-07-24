# Warung Ku — Point of Sale

A simple Point of Sale (POS) web application built as a recruitment test for
PT. TMG (Junior Programmer). It lets a user enter POS transaction details and
view a daily summary of transactions.

## Tech stack

- **ASP.NET Core MVC** (.NET 8)
- **Entity Framework Core** with **SQLite** (code-first migrations)
- **JavaScript / jQuery** for interactive calculation on the POS page
- **Bootstrap 5** for layout
- Validation on **both client side and server side**

## Features

### Page 1 — Point Of Sale (`/Pos`)
- Enter User Login, Customer Name, Discount (%) and Voucher (Rp).
- Add items (name, quantity, price); each row shows its subtotal, with a Delete action.
- Live calculation (JavaScript) of **Total**, **Discount**, **Voucher**, and **Grand Total**.
- **Cash** / **Non Cash** payment buttons persist the transaction.

Calculation:

```
Total       = Σ (quantity × price)
Discount    = Total × DiscountPercent / 100
Grand Total = Total − Discount − Voucher
```

Example matching the mockup: `Total 11.000`, `Discount −1.100 (10%)`,
`Voucher −250` → `Grand Total 9.650`.

### Page 2 — List Transaction (`/Transaction`)
- Filter transactions by date ("Find" button).
- Table of Date, User, Total, Discount, Voucher, Grand Total.

## Validation

- **Client side** (`wwwroot/js/pos.js`): required item name, quantity ≥ 1,
  non-negative price, discount 0–100, non-negative voucher, at least one item
  before payment.
- **Server side** (`Models/CreateTransactionViewModel`, `PosController`):
  DataAnnotations + `ModelState` checks. All money is **recomputed on the
  server** — client-sent totals are never trusted. Grand total is rejected if
  it would be negative.

## Getting started

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet restore
dotnet run
```

The SQLite database (`warungku.db`) is created automatically on first run via
`db.Database.Migrate()`. Open the URL printed in the console (e.g.
`http://localhost:5058`).

### Recreating the database migrations

```bash
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Project structure

```
Controllers/
  PosController.cs          POS page + Create (payment) endpoint
  TransactionController.cs  Transaction list + date filter
Data/
  AppDbContext.cs           EF Core DbContext
Models/
  Transaction.cs            Transaction entity
  TransactionItem.cs        Line item entity
  CreateTransactionViewModel.cs  POST payload + validation
Views/
  Pos/Index.cshtml          Page 1
  Transaction/Index.cshtml  Page 2
  Shared/_Layout.cshtml     Nav tabs
wwwroot/js/pos.js           Cart, live calc, client validation, AJAX POST
Migrations/                 EF Core migrations
```
