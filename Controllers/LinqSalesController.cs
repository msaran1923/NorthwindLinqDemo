using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;
using NorthwindLinqDemo.ViewModels;

namespace NorthwindLinqDemo.Controllers;

/// <summary>
/// Part 6 — Real Aggregations Against Sales Data.
/// </summary>
public class LinqSalesController : Controller
{
    private readonly NorthwindContext db;

    public LinqSalesController(NorthwindContext db) => this.db = db;

    // 6.1 Top 5 products by revenue (UnitPrice * Quantity across all OrderDetails)
    public async Task<IActionResult> TopProducts()
    {
        var top = await db.OrderDetails
            .GroupBy(od => od.Product!.ProductName)
            .Select(g => new TopProductDto
            {
                Product = g.Key,
                Revenue = g.Sum(od => od.UnitPrice * od.Quantity)
            })
            .OrderByDescending(x => x.Revenue)
            .Take(5)
            .ToListAsync();

        return View(top);
    }

    // 6.2 Top 10 customers by total spend
    public async Task<IActionResult> TopCustomers()
    {
        var top = await db.Orders
            .Where(o => o.Customer != null)
            .GroupBy(o => new { o.CustomerId, o.Customer!.CompanyName, o.Customer.Country })
            .Select(g => new TopCustomerDto
            {
                Customer = g.Key.CompanyName,
                Country  = g.Key.Country,
                Orders   = g.Count(),
                Spend    = g.SelectMany(o => o.OrderDetails)
                            .Sum(od => od.UnitPrice * od.Quantity)
            })
            .OrderByDescending(x => x.Spend)
            .Take(10)
            .ToListAsync();

        return View(top);
    }

    // 6.3 Products that have NEVER been ordered
    public async Task<IActionResult> NeverOrdered()
    {
        var orphans = await db.Products
            .AsNoTracking()
            .Where(p => !p.OrderDetails.Any())
            .Select(p => new ProductIdNameDto
            {
                ProductId   = p.ProductId,
                ProductName = p.ProductName
            })
            .ToListAsync();

        return View(orphans);
    }
}
