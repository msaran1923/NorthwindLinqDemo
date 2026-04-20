namespace NorthwindLinqDemo.ViewModels;

// Part 4.2 — Select projection
public class ProductNameDto
{
    public string   ProductName { get; set; } = default!;
    public decimal? UnitPrice   { get; set; }
}

// Part 4.5 — Aggregations
public class StatsDto
{
    public int      Count        { get; set; }
    public decimal  TotalValue   { get; set; }
    public decimal  AveragePrice { get; set; }
    public decimal? MaxPrice     { get; set; }
    public decimal? MinPrice     { get; set; }
}

// Part 4.6 — Group by category
public class CategoryStatDto
{
    public string  Category { get; set; } = default!;
    public int     Items    { get; set; }
    public decimal AvgPrice { get; set; }
    public int     Stock    { get; set; }
}

// Part 4.7 — Any / All
public class StockCheckDto
{
    public bool AnyOutOfStock { get; set; }
    public bool AllInStock    { get; set; }
}

// Part 5.2 — Explicit Join
public class ProductSupplierDto
{
    public string   Product  { get; set; } = default!;
    public string   Supplier { get; set; } = default!;
    public string?  Country  { get; set; }
    public decimal? Price    { get; set; }
}

// Part 5.3 — Group join
public class CategoryWithProductsDto
{
    public string       Category { get; set; } = default!;
    public int          Count    { get; set; }
    public List<string> Items    { get; set; } = new();
}

// Part 6.1 — Top products by revenue
public class TopProductDto
{
    public string  Product { get; set; } = default!;
    public decimal Revenue { get; set; }
}

// Part 6.2 — Top customers by spend
public class TopCustomerDto
{
    public string  Customer { get; set; } = default!;
    public string? Country  { get; set; }
    public int     Orders   { get; set; }
    public decimal Spend    { get; set; }
}

// Part 6.3 — Products never ordered
public class ProductIdNameDto
{
    public int    ProductId   { get; set; }
    public string ProductName { get; set; } = default!;
}

// Part 11.6 — IN clause filter
public class ProductIdNamePriceDto
{
    public int      ProductId   { get; set; }
    public string   ProductName { get; set; } = default!;
    public decimal? UnitPrice   { get; set; }
}

// Part 11.8 — Monthly revenue time series
public class MonthlyRevenueDto
{
    public int     Year    { get; set; }
    public int     Month   { get; set; }
    public int     Orders  { get; set; }
    public decimal Revenue { get; set; }
}

// Part 11.9 — Employees ↔ Territories many-to-many
public class EmployeeTerritoriesDto
{
    public string       Employee    { get; set; } = default!;
    public string?      Title       { get; set; }
    public List<string> Territories { get; set; } = new();
    public int          Count       { get; set; }
}
