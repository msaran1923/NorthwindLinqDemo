using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;
using NorthwindLinqDemo.ViewModels;

namespace NorthwindLinqDemo.Controllers;

/// <summary>
/// Part 4 of the tutorial — The Core Operators (Live Demo Controller).
/// Every action here corresponds to one numbered example in the lecture demo.
/// </summary>
public class LinqBasicsController : Controller
{
    private readonly NorthwindContext db;

    public LinqBasicsController(NorthwindContext db) => this.db = db;

    // 4.1 Where
    public async Task<IActionResult> Filtered()
    {
        var data = await db.Products
            .AsNoTracking()
            .Where(p => p.UnitsInStock > 0 && !p.Discontinued)
            .ToListAsync();

        return View("List", data);
    }

    // 4.2 Select (projection)
    public async Task<IActionResult> Names()
    {
        var data = await db.Products
            .AsNoTracking()
            .Select(p => new ProductNameDto
            {
                ProductName = p.ProductName,
                UnitPrice   = p.UnitPrice
            })
            .ToListAsync();

        return View(data);
    }

    // 4.3 Sorting (multi-key)
    public async Task<IActionResult> Sorted()
    {
        var data = await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Category!.CategoryName)
            .ThenByDescending(p => p.UnitPrice)
            .ToListAsync();

        return View("List", data);
    }

    // 4.4 Paging with Skip / Take
    public async Task<IActionResult> Page(int page = 1, int size = 10)
    {
        var data = await db.Products
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        ViewData["Page"] = page;
        return View("List", data);
    }

    // 4.5 Aggregations
    public async Task<IActionResult> Stats()
    {
        var stats = new StatsDto
        {
            Count        = await db.Products.CountAsync(),
            TotalValue   = await db.Products.SumAsync(p => (p.UnitPrice ?? 0m) * (p.UnitsInStock ?? 0)),
            AveragePrice = await db.Products.AverageAsync(p => p.UnitPrice ?? 0m),
            MaxPrice     = await db.Products.MaxAsync(p => p.UnitPrice),
            MinPrice     = await db.Products.MinAsync(p => p.UnitPrice)
        };
        return View(stats);
    }

    // 4.6 Grouping — products per category
    public async Task<IActionResult> ByCategory()
    {
        var grouped = await db.Products
            .AsNoTracking()
            .GroupBy(p => p.Category!.CategoryName)
            .Select(g => new CategoryStatDto
            {
                Category = g.Key,
                Items    = g.Count(),
                AvgPrice = g.Average(p => p.UnitPrice ?? 0m),
                Stock    = g.Sum(p => p.UnitsInStock ?? 0)
            })
            .OrderByDescending(x => x.AvgPrice)
            .ToListAsync();

        return View(grouped);
    }

    // 4.7 Any / All
    public async Task<IActionResult> StockCheck()
    {
        var vm = new StockCheckDto
        {
            AnyOutOfStock = await db.Products.AnyAsync(p => p.UnitsInStock == 0),
            AllInStock    = await db.Products.AllAsync(p => (p.UnitsInStock ?? 0) > 0)
        };
        return View(vm);
    }

    // 4.8 First / Single / FirstOrDefault
    public async Task<IActionResult> Find(int id)
    {
        var product = await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null) return NotFound();
        return View("Details", product);
    }
}
