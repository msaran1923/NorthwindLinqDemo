using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;
using NorthwindLinqDemo.ViewModels;

namespace NorthwindLinqDemo.Controllers;

/// <summary>
/// Part 9 — LINQ + EF Core: Putting It All Together.
/// </summary>
public class LinqEfCoreController : Controller
{
    private readonly NorthwindContext db;

    public LinqEfCoreController(NorthwindContext db) => this.db = db;

    public async Task<IActionResult> TopSellers()
    {
        var top = await db.Products
            .AsNoTracking()
            .Where(p => p.UnitsInStock > 0 && !p.Discontinued)
            .OrderByDescending(p => p.UnitPrice)
            .Take(5)
            .Select(p => new ProductCardViewModel
            {
                ProductId = p.ProductId,
                Name      = p.ProductName,
                Category  = p.Category!.CategoryName,
                Price     = p.UnitPrice ?? 0m,
                Stock     = p.UnitsInStock ?? 0
            })
            .ToListAsync();

        return View(top);
    }
}
