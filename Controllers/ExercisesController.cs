using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;
using NorthwindLinqDemo.ViewModels;

namespace NorthwindLinqDemo.Controllers;

/// <summary>
/// Part 10 — In-Class Exercises (Northwind Edition). Each action runs the
/// sample solution and renders an HTML page showing the question, the LINQ
/// code, and the results.
/// </summary>
public class ExercisesController : Controller
{
    private readonly NorthwindContext db;

    public ExercisesController(NorthwindContext db) => this.db = db;

    public IActionResult Index() => View();

    // 1. All products in the "Beverages" category sorted by UnitPrice asc.
    public async Task<IActionResult> Q1()
    {
        var data = await db.Products
            .AsNoTracking()
            .Where(p => p.Category!.CategoryName == "Beverages")
            .OrderBy(p => p.UnitPrice)
            .Select(p => new { p.ProductName, p.UnitPrice })
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q1",
            Question = "Return all products in the Beverages category sorted by UnitPrice ascending.",
            Code = @"await db.Products
    .AsNoTracking()
    .Where(p => p.Category!.CategoryName == ""Beverages"")
    .OrderBy(p => p.UnitPrice)
    .Select(p => new { p.ProductName, p.UnitPrice })
    .ToListAsync();",
            Columns = new() { "Product", "Unit Price" },
            Rows = data.Select(d => new[]
            {
                d.ProductName,
                d.UnitPrice?.ToString("C2") ?? "—"
            }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 2. The 3 most expensive non-discontinued products.
    public async Task<IActionResult> Q2()
    {
        var data = await db.Products
            .AsNoTracking()
            .Where(p => !p.Discontinued)
            .OrderByDescending(p => p.UnitPrice)
            .Take(3)
            .Select(p => new { p.ProductName, p.UnitPrice })
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q2",
            Question = "Return the 3 most expensive non-discontinued products as an anonymous type containing only ProductName and UnitPrice.",
            Code = @"await db.Products
    .AsNoTracking()
    .Where(p => !p.Discontinued)
    .OrderByDescending(p => p.UnitPrice)
    .Take(3)
    .Select(p => new { p.ProductName, p.UnitPrice })
    .ToListAsync();",
            Columns = new() { "Product", "Unit Price" },
            Rows = data.Select(d => new[]
            {
                d.ProductName,
                d.UnitPrice?.ToString("C2") ?? "—"
            }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 3. Total inventory value per category, sorted desc.
    public async Task<IActionResult> Q3()
    {
        var data = await db.Products
            .AsNoTracking()
            .GroupBy(p => p.Category!.CategoryName)
            .Select(g => new
            {
                Category = g.Key,
                Value    = g.Sum(p => (p.UnitPrice ?? 0m) * (p.UnitsInStock ?? 0))
            })
            .OrderByDescending(x => x.Value)
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q3",
            Question = "Compute the total inventory value (UnitPrice * UnitsInStock) per category, sorted by value descending.",
            Code = @"await db.Products
    .AsNoTracking()
    .GroupBy(p => p.Category!.CategoryName)
    .Select(g => new
    {
        Category = g.Key,
        Value    = g.Sum(p => (p.UnitPrice ?? 0m) * (p.UnitsInStock ?? 0))
    })
    .OrderByDescending(x => x.Value)
    .ToListAsync();",
            Columns = new() { "Category", "Inventory Value" },
            Rows = data.Select(d => new[]
            {
                d.Category,
                d.Value.ToString("C2")
            }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 4. Categories with at least one out-of-stock product.
    public async Task<IActionResult> Q4()
    {
        var data = await db.Products
            .AsNoTracking()
            .Where(p => p.UnitsInStock == 0)
            .Select(p => p.Category!.CategoryName)
            .Distinct()
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q4",
            Question = "List categories that have at least one out-of-stock product (one expression, returns IEnumerable<string>).",
            Code = @"await db.Products
    .AsNoTracking()
    .Where(p => p.UnitsInStock == 0)
    .Select(p => p.Category!.CategoryName)
    .Distinct()
    .ToListAsync();",
            Columns = new() { "Category" },
            Rows = data.Select(c => new[] { c }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 5. Dictionary: CategoryName -> count of products.
    public async Task<IActionResult> Q5()
    {
        var data = await db.Products
            .AsNoTracking()
            .GroupBy(p => p.Category!.CategoryName)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q5",
            Question = "Return a dictionary mapping CategoryName -> count of products in that category.",
            Code = @"await db.Products
    .AsNoTracking()
    .GroupBy(p => p.Category!.CategoryName)
    .ToDictionaryAsync(g => g.Key, g => g.Count());",
            Columns = new() { "Category", "Product Count" },
            Rows = data.OrderByDescending(kv => kv.Value)
                       .Select(kv => new[] { kv.Key, kv.Value.ToString() })
                       .ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 6. Top 3 suppliers by number of products.
    public async Task<IActionResult> Q6()
    {
        var data = await db.Suppliers
            .AsNoTracking()
            .Select(s => new { s.CompanyName, ProductCount = s.Products.Count })
            .OrderByDescending(x => x.ProductCount)
            .Take(3)
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q6",
            Question = "Top 3 suppliers by number of products they supply.",
            Code = @"await db.Suppliers
    .AsNoTracking()
    .Select(s => new { s.CompanyName, ProductCount = s.Products.Count })
    .OrderByDescending(x => x.ProductCount)
    .Take(3)
    .ToListAsync();",
            Columns = new() { "Supplier", "Product Count" },
            Rows = data.Select(d => new[] { d.CompanyName, d.ProductCount.ToString() }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 7. Customers from Germany with more than 5 orders.
    public async Task<IActionResult> Q7()
    {
        var data = await db.Customers
            .AsNoTracking()
            .Where(c => c.Country == "Germany" && c.Orders.Count > 5)
            .Select(c => new { c.CompanyName, Orders = c.Orders.Count })
            .OrderByDescending(x => x.Orders)
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q7",
            Question = "Customers from Germany who have placed more than 5 orders.",
            Code = @"await db.Customers
    .AsNoTracking()
    .Where(c => c.Country == ""Germany"" && c.Orders.Count > 5)
    .Select(c => new { c.CompanyName, Orders = c.Orders.Count })
    .OrderByDescending(x => x.Orders)
    .ToListAsync();",
            Columns = new() { "Customer", "Order Count" },
            Rows = data.Select(d => new[] { d.CompanyName, d.Orders.ToString() }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 8. Total number of orders placed in 1997.
    public async Task<IActionResult> Q8()
    {
        var count = await db.Orders
            .AsNoTracking()
            .Where(o => o.OrderDate >= new DateTime(1997, 1, 1)
                     && o.OrderDate <  new DateTime(1998, 1, 1))
            .CountAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q8",
            Question = "Count the total number of orders placed in 1997 (use a date-range predicate — do not pull rows into memory).",
            Code = @"await db.Orders
    .AsNoTracking()
    .Where(o => o.OrderDate >= new DateTime(1997, 1, 1)
             && o.OrderDate <  new DateTime(1998, 1, 1))
    .CountAsync();",
            Summary = count.ToString("N0") + " orders placed in 1997",
            Columns = new() { "Metric", "Value" },
            Rows = new List<string[]>
            {
                new[] { "Orders in 1997", count.ToString("N0") }
            }
        };
        return View("ExerciseResult", vm);
    }

    // 9. Category SelectListItems for a dropdown.
    public async Task<IActionResult> Q9()
    {
        var items = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text  = c.CategoryName
            })
            .ToListAsync();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q9",
            Question = "Build a List<SelectListItem> of categories for a dropdown, ordered alphabetically by name.",
            Code = @"await db.Categories
    .AsNoTracking()
    .OrderBy(c => c.CategoryName)
    .Select(c => new SelectListItem
    {
        Value = c.CategoryId.ToString(),
        Text  = c.CategoryName
    })
    .ToListAsync();",
            Columns = new() { "Value", "Text" },
            Rows = items.Select(i => new[] { i.Value, i.Text }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 10. Monthly revenue for 1997.
    public async Task<IActionResult> Q10()
    {
        var data = await db.Orders
            .AsNoTracking()
            .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Year == 1997)
            .GroupBy(o => o.OrderDate!.Value.Month)
            .Select(g => new
            {
                Month   = g.Key,
                Revenue = g.SelectMany(o => o.OrderDetails)
                           .Sum(d => d.UnitPrice * d.Quantity)
            })
            .OrderBy(x => x.Month)
            .ToListAsync();

        var monthNames = new[] { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                     "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q10",
            Question = "Produce a monthly revenue report for 1997: each row contains the month number and the summed revenue (UnitPrice * Quantity across all OrderDetails), sorted by month.",
            Code = @"await db.Orders
    .AsNoTracking()
    .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Year == 1997)
    .GroupBy(o => o.OrderDate!.Value.Month)
    .Select(g => new
    {
        Month   = g.Key,
        Revenue = g.SelectMany(o => o.OrderDetails)
                   .Sum(d => d.UnitPrice * d.Quantity)
    })
    .OrderBy(x => x.Month)
    .ToListAsync();",
            Columns = new() { "Month", "Revenue" },
            Rows = data.Select(d => new[]
            {
                $"{monthNames[d.Month]} ({d.Month:D2})",
                d.Revenue.ToString("C2")
            }).ToList()
        };
        return View("ExerciseResult", vm);
    }

    // 11. (Stretch) Products priced above their category's average.
    //
    // The naïve version from the tutorial —
    //     .GroupBy(p => p.Category!.CategoryName)
    //     .SelectMany(g => g.Where(p => (p.UnitPrice ?? 0m) > g.Average(x => x.UnitPrice ?? 0m)), ...)
    // cannot be translated by EF Core: the inner Average inside the SelectMany lambda
    // creates a nested aggregate-over-group that the SQL generator rejects.
    //
    // The fix: do the grouping + averaging SERVER-SIDE (which EF Core handles well),
    // then flatten to the above-average rows IN MEMORY. Still one round-trip.
    public async Task<IActionResult> Q11()
    {
        var grouped = await db.Products
            .AsNoTracking()
            .GroupBy(p => p.Category!.CategoryName)
            .Select(g => new
            {
                Category = g.Key,
                Avg      = g.Average(p => p.UnitPrice ?? 0m),
                Items    = g.Select(p => new { p.ProductName, p.UnitPrice }).ToList()
            })
            .ToListAsync();

        var aboveAvg = grouped
            .SelectMany(g => g.Items
                .Where(p => (p.UnitPrice ?? 0m) > g.Avg)
                .Select(p => new
                {
                    Category    = g.Category,
                    Product     = p.ProductName,
                    Price       = p.UnitPrice ?? 0m,
                    CategoryAvg = g.Avg
                }))
            .OrderBy(x => x.Category).ThenByDescending(x => x.Price)
            .ToList();

        var vm = new ExerciseResultVm
        {
            QuestionNumber = "Q11",
            Question = "(Stretch) Find every product whose UnitPrice is above the average for its category. (Hint: group, select with the inner average, then SelectMany.)",
            Code = @"// Step 1 — group + average on the server (EF Core handles this).
var grouped = await db.Products
    .AsNoTracking()
    .GroupBy(p => p.Category!.CategoryName)
    .Select(g => new
    {
        Category = g.Key,
        Avg      = g.Average(p => p.UnitPrice ?? 0m),
        Items    = g.Select(p => new { p.ProductName, p.UnitPrice }).ToList()
    })
    .ToListAsync();

// Step 2 — flatten in memory to the above-average rows.
var aboveAvg = grouped
    .SelectMany(g => g.Items
        .Where(p => (p.UnitPrice ?? 0m) > g.Avg)
        .Select(p => new
        {
            Category    = g.Category,
            Product     = p.ProductName,
            Price       = p.UnitPrice ?? 0m,
            CategoryAvg = g.Avg
        }))
    .OrderBy(x => x.Category).ThenByDescending(x => x.Price)
    .ToList();",
            Columns = new() { "Category", "Product", "Price", "Category Avg" },
            Rows = aboveAvg.Select(r => new[]
            {
                r.Category,
                r.Product,
                r.Price.ToString("C2"),
                r.CategoryAvg.ToString("C2")
            }).ToList()
        };
        return View("ExerciseResult", vm);
    }
}
