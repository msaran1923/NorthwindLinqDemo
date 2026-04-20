using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;
using NorthwindLinqDemo.ViewModels;

namespace NorthwindLinqDemo.Controllers;

/// <summary>
/// Part 5 — Joins: Navigation Properties vs Explicit Join.
/// </summary>
public class LinqJoinsController : Controller
{
    private readonly NorthwindContext db;

    public LinqJoinsController(NorthwindContext db) => this.db = db;

    // 5.1 Include — eager loading via navigation properties
    public async Task<IActionResult> ProductsWithRelations()
    {
        var data = await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .ToListAsync();

        return View("List", data);
    }

    // 5.2 Explicit Join (method syntax) — flat projection
    public async Task<IActionResult> ProductsWithSuppliers_Method()
    {
        var rows = await db.Products
            .Join(db.Suppliers,
                  p => p.SupplierId,
                  s => s.SupplierId,
                  (p, s) => new ProductSupplierDto
                  {
                      Product  = p.ProductName,
                      Supplier = s.CompanyName,
                      Country  = s.Country,
                      Price    = p.UnitPrice
                  })
            .ToListAsync();

        ViewData["Syntax"] = "method";
        return View("ProductsWithSuppliers", rows);
    }

    // 5.2 Explicit Join (query syntax) — identical result, often clearer
    public async Task<IActionResult> ProductsWithSuppliers_Query()
    {
        var rows = await (from p in db.Products
                          join s in db.Suppliers on p.SupplierId equals s.SupplierId
                          select new ProductSupplierDto
                          {
                              Product  = p.ProductName,
                              Supplier = s.CompanyName,
                              Country  = s.Country,
                              Price    = p.UnitPrice
                          }).ToListAsync();

        ViewData["Syntax"] = "query";
        return View("ProductsWithSuppliers", rows);
    }

    // 5.3 Group join — categories with their products
    public async Task<IActionResult> CategoriesWithProducts()
    {
        var data = await (from c in db.Categories
                          join p in db.Products on c.CategoryId equals p.CategoryId into productsInCategory
                          select new CategoryWithProductsDto
                          {
                              Category = c.CategoryName,
                              Count    = productsInCategory.Count(),
                              Items    = productsInCategory.Select(p => p.ProductName).ToList()
                          }).ToListAsync();

        return View(data);
    }
}
