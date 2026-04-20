# Northwind LINQ Demo

A companion project for the CENG 382 lecture **"LINQ Fundamentals with Northwind & EF Core."**
Every numbered example from the lecture — Parts 4, 5, 6, 9, 10, and 11 — is implemented as a
runnable controller action you can click through.

Target stack:
- **.NET 10** (LTS, November 2025) with **C# 14**
- **ASP.NET Core MVC 10**
- **Entity Framework Core 10** with the SQL Server provider
- **SQL Server Express** for the database

## Prerequisites

1. **.NET 10 SDK** — <https://dotnet.microsoft.com/download/dotnet/10.0>
   Verify with `dotnet --list-sdks` (you should see a `10.x.x` entry).
2. **SQL Server Express** or **LocalDB** with Microsoft's **Northwind** sample database
   already restored.
   - If you don't have Northwind yet, download Microsoft's `instnwnd.sql` script
     (<https://github.com/microsoft/sql-server-samples/tree/master/samples/databases/northwind-pubs>)
     and run it once against your SQL Server instance:
     `sqlcmd -S .\SQLEXPRESS -E -i instnwnd.sql`
3. (Optional) **SQL Server Management Studio (SSMS)** or **Azure Data Studio** to inspect
   the database.

## Running the project

From the project root:

```
dotnet restore
dotnet run
```

Then open <http://localhost:5080>. The app connects to an **existing `Northwind`**
database on your SQL Server instance — it does **not** create the database and does
**not** seed any data. That's deliberate: you bring Northwind, the demo reads from it.

Every LINQ query prints its generated SQL to the console. Keep the terminal visible during
lectures so students can see the translation from C# to SQL in real time.

## Connection strings

The default connection string in `appsettings.json` targets **SQL Server Express** via the
named instance `.\SQLEXPRESS`:

```
Server=.\SQLEXPRESS;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

If your SQL Server Express uses a different instance name, adjust the `Server=` portion.
Common alternatives:

| Scenario                  | `Server=` value                    |
|---------------------------|------------------------------------|
| Default named instance    | `.\SQLEXPRESS`                     |
| LocalDB (bundled with VS) | `(localdb)\MSSQLLocalDB`           |
| Default SQL Server        | `localhost` or `.`                 |
| Docker container on host  | `localhost,1433`                   |
| Remote server             | `your-server-name`                 |

If you use SQL authentication instead of Windows authentication, replace
`Trusted_Connection=True` with `User Id=<user>;Password=<password>`.

`TrustServerCertificate=True` is there because the default dev certificate on SQL Server Express
is self-signed; in production against a proper CA-issued cert, remove this flag.

## Project layout

```
NorthwindLinqDemo/
├── NorthwindLinqDemo.csproj          .NET 10 + EF Core 10 + SqlServer provider
├── Program.cs                         MVC + DbContext wiring + seed bootstrap
├── appsettings.json                   SQL Server Express connection string
├── appsettings.Development.json
├── Properties/
│   └── launchSettings.json            localhost:5080 (HTTP) / :7080 (HTTPS)
├── Data/
│   └── NorthwindContext.cs            Full Fluent API configuration
├── Models/
│   ├── Category.cs           Product.cs        Supplier.cs
│   ├── Customer.cs           Order.cs          OrderDetail.cs
│   ├── Employee.cs           Territory.cs      Region.cs
│   └── Shipper.cs
├── ViewModels/
│   ├── ProductCardViewModel.cs        Used by Part 9 capstone + 11.4 paging
│   ├── PagedResult.cs                 Generic paged wrapper (Part 11.4)
│   └── DashboardVm.cs                 KPI bundle (Part 11.11)
├── Controllers/
│   ├── HomeController.cs              Landing page
│   ├── LinqBasicsController.cs        Part 4 — 8 core operators
│   ├── LinqJoinsController.cs         Part 5 — Include, Join, GroupJoin
│   ├── LinqSalesController.cs         Part 6 — TopProducts, TopCustomers, NeverOrdered
│   ├── LinqEfCoreController.cs        Part 9 — TopSellers capstone
│   ├── ExercisesController.cs         Part 10 — all 11 sample solutions
│   └── ProductsController.cs          Part 11 — all 11 real-world patterns
├── Views/
│   ├── _ViewImports.cshtml   _ViewStart.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml             Sidebar navigation to every demo
│   │   ├── List.cshtml                Reused by Filtered/Sorted/Page
│   │   └── Details.cshtml
│   ├── Home/Index.cshtml              Dashboard landing page
│   ├── Products/*.cshtml              Search, SearchByName, List, Page,
│   │                                  Create, RecentOrders, Dashboard, ...
│   ├── LinqEfCore/TopSellers.cshtml
│   └── Exercises/Index.cshtml
└── wwwroot/css/site.css
```

## Pattern-to-code map

Every example in the lecture demo maps to one controller action. Paths are relative to
`http://localhost:5080/`.

### Part 4 — Core operators

| § | Example                  | Route                               |
|---|--------------------------|-------------------------------------|
| 4.1 | `Where`                | `/LinqBasics/Filtered`              |
| 4.2 | `Select` (projection)  | `/LinqBasics/Names`                 |
| 4.3 | `OrderBy` / `ThenBy`   | `/LinqBasics/Sorted`                |
| 4.4 | `Skip` / `Take`        | `/LinqBasics/Page?page=2&size=10`   |
| 4.5 | Aggregations           | `/LinqBasics/Stats`                 |
| 4.6 | `GroupBy`              | `/LinqBasics/ByCategory`            |
| 4.7 | `Any` / `All`          | `/LinqBasics/StockCheck`            |
| 4.8 | `FirstOrDefault`       | `/LinqBasics/Find/1`                |

### Part 5 — Joins

| § | Example                            | Route                                           |
|---|------------------------------------|-------------------------------------------------|
| 5.1 | `Include` (eager loading)        | `/LinqJoins/ProductsWithRelations`              |
| 5.2 | Explicit `Join` (method syntax)  | `/LinqJoins/ProductsWithSuppliers_Method`       |
| 5.2 | Same `Join` (query syntax)       | `/LinqJoins/ProductsWithSuppliers_Query`        |
| 5.3 | `GroupJoin`                      | `/LinqJoins/CategoriesWithProducts`             |

### Part 6 — Sales aggregations

| § | Example                    | Route                         |
|---|----------------------------|-------------------------------|
| 6.1 | Top 5 by revenue         | `/LinqSales/TopProducts`      |
| 6.2 | Top 10 customers         | `/LinqSales/TopCustomers`     |
| 6.3 | Never-ordered products   | `/LinqSales/NeverOrdered`     |

### Part 9 — Capstone
- `/LinqEfCore/TopSellers` — filter + projection into `ProductCardViewModel` + sort + `Take(5)`

### Part 10 — Exercises

One action per exercise (JSON output) under `/Exercises/Q1` … `/Exercises/Q11`.
Landing page at `/Exercises`.

### Part 11 — Real-world patterns

| §    | Pattern                                | Route                                                            |
|------|----------------------------------------|------------------------------------------------------------------|
| 11.1 | Dynamic/optional filters               | `/Products/Search?name=tea&categoryId=1&minPrice=10`             |
| 11.2 | `EF.Functions.Like` search             | `/Products/SearchByName?q=cha`                                   |
| 11.3 | Dynamic sorting (whitelisted `switch`) | `/Products/List?sort=price&dir=desc`                             |
| 11.4 | Pagination with total count            | `/Products/Page?page=2&pageSize=10`                              |
| 11.5 | Dropdown list population               | `/Products/Create`                                               |
| 11.6 | `IN` clause via `Contains`             | `/Products/ByIds?ids=1&ids=2&ids=3`                              |
| 11.7 | Date-range filtering                   | `/Products/RecentOrders?days=365`                                |
| 11.8 | Time-series (monthly revenue)          | `/Products/MonthlyRevenue?year=1997`                             |
| 11.9 | Many-to-many (Employees ↔ Territories) | `/Products/EmployeesWithTerritories`                             |
|11.10 | Autocomplete / typeahead               | `/Products/Autocomplete?q=ch`                                    |
|11.11 | Dashboard KPIs                         | `/Products/Dashboard`                                            |

## Source data

The project reads from Microsoft's standard **Northwind** sample database — the same one
you may have seen in MSDN tutorials and textbook examples. That means you'll see the full
dataset:

- 8 Categories
- 29 Suppliers
- 77 Products
- 91 Customers (including 11 from Germany, so exercise 7 returns a non-trivial result)
- 9 Employees with a manager hierarchy
- 4 Regions / 53 Territories
- 3 Shippers
- 830 Orders across 1996–1998, with 2,155 `Order Details` rows

Everything in the tutorial was written against this exact dataset, so numbers you compute
in class match the numbers in the lecture slides.

### Schema notes

Two table names in real Northwind don't follow the plural convention EF Core uses by
default, and the project handles them with explicit `[Table]` attributes:

- `Order Details` — two words, with a space. Configured on `Models/OrderDetail.cs`.
- `Region` — singular, not `Regions`. Configured on `Models/Region.cs`.

## Common trouble

- **`A network-related or instance-specific error occurred`** — SQL Server Express isn't running
  or the instance name doesn't match. Open SQL Server Configuration Manager, start
  `SQL Server (SQLEXPRESS)`, and verify the instance name.
- **`Login failed for user`** — Windows Authentication can't find your account. Run
  `sqlcmd -S .\SQLEXPRESS -E -Q "SELECT 1"` from an elevated prompt to confirm access,
  or switch to a SQL login in the connection string.
- **`Invalid object name 'Order Details'`** / **`Invalid object name 'Region'`** — your
  Northwind database was built from a variant script with different table names. Check the
  `[Table(...)]` attributes in `Models/OrderDetail.cs` and `Models/Region.cs` and adjust
  to match your schema.
- **`The certificate chain was issued by an authority that is not trusted`** — make sure
  `TrustServerCertificate=True` is present in the connection string (it is by default here).
- **Want to target LocalDB instead** — change the connection string to
  `Server=(localdb)\MSSQLLocalDB;Database=Northwind;Trusted_Connection=True`.

## For instructors

- Every action has a docblock tying it back to the tutorial section it demos. Show the
  controller code first, then click through to the running action — students see the LINQ,
  the rendered output, and the SQL (in the console) all at once.
- The `EnableSensitiveDataLogging(IsDevelopment())` in `Program.cs` means parameter values
  appear in the logged SQL during development. Turn it off for production.
- `AsNoTracking()` is used on every read query — matches the "Always `AsNoTracking()` on reads"
  rule from Part 4 of the tutorial.

## License

Educational material for CENG 382 at Çankaya University. Use freely.
