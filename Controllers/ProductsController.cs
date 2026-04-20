using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;
using NorthwindLinqDemo.Models;
using NorthwindLinqDemo.ViewModels;

namespace NorthwindLinqDemo.Controllers;

/// <summary>
/// Part 11 — Real-World Patterns You'll Use Daily.
/// Each action corresponds to one subsection (11.1 through 11.11).
/// </summary>
public class ProductsController : Controller
{
    private readonly NorthwindContext db;

    public ProductsController(NorthwindContext db) => this.db = db;

    // Landing page with links to every pattern.
    public IActionResult Index() => View();

    // ── 11.1 Optional / dynamic filters ─────────────────────────────────────
    // GET /Products/Search?name=tea&categoryId=1&minPrice=10&inStockOnly=true
    public async Task<IActionResult> Search(
        string? name, int? categoryId, decimal? minPrice, bool inStockOnly = false)
    {
        IQueryable<Product> q = db.Products.AsNoTracking().Include(p => p.Category);

        if (!string.IsNullOrWhiteSpace(name))
            q = q.Where(p => p.ProductName.Contains(name));

        if (categoryId is not null)
            q = q.Where(p => p.CategoryId == categoryId);

        if (minPrice is not null)
            q = q.Where(p => p.UnitPrice >= minPrice);

        if (inStockOnly)
            q = q.Where(p => (p.UnitsInStock ?? 0) > 0);

        var data = await q
            .OrderBy(p => p.ProductName)
            .ToListAsync();

        // Populate the filter form's category dropdown.
        ViewBag.Categories = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text  = c.CategoryName
            })
            .ToListAsync();

        ViewData["FilterName"]        = name ?? "";
        ViewData["FilterCategoryId"]  = categoryId?.ToString() ?? "";
        ViewData["FilterMinPrice"]    = minPrice?.ToString() ?? "";
        ViewData["FilterInStockOnly"] = inStockOnly;
        return View(data);
    }

    // ── 11.2 Case-insensitive search with EF.Functions.Like ─────────────────
    public async Task<IActionResult> SearchByName(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            ViewBag.Q = "";
            return View(Array.Empty<Product>());
        }

        var pattern = $"%{q}%";
        var hits = await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => EF.Functions.Like(p.ProductName, pattern))
            .OrderBy(p => p.ProductName)
            .Take(50)
            .ToListAsync();

        ViewBag.Q = q;
        return View(hits);
    }

    // ── 11.3 Dynamic sorting by user-selected column ────────────────────────
    public async Task<IActionResult> List(string sort = "name", string dir = "asc")
    {
        IQueryable<Product> q = db.Products.AsNoTracking().Include(p => p.Category);

        q = (sort, dir) switch
        {
            ("name",  "asc")  => q.OrderBy(p => p.ProductName),
            ("name",  "desc") => q.OrderByDescending(p => p.ProductName),
            ("price", "asc")  => q.OrderBy(p => p.UnitPrice),
            ("price", "desc") => q.OrderByDescending(p => p.UnitPrice),
            ("stock", "asc")  => q.OrderBy(p => p.UnitsInStock),
            ("stock", "desc") => q.OrderByDescending(p => p.UnitsInStock),
            _                 => q.OrderBy(p => p.ProductId)
        };

        ViewData["Sort"] = sort;
        ViewData["Dir"]  = dir;
        var data = await q.Take(100).ToListAsync();
        return View(data);
    }

    // ── 11.4 Pagination with total count — PagedResult<T> ───────────────────
    public async Task<IActionResult> Page(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var baseQuery = db.Products.AsNoTracking();

        var total = await baseQuery.CountAsync();

        var items = await baseQuery
            .OrderBy(p => p.ProductId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductCardViewModel
            {
                ProductId = p.ProductId,
                Name      = p.ProductName,
                Category  = p.Category!.CategoryName,
                Price     = p.UnitPrice ?? 0m,
                Stock     = p.UnitsInStock ?? 0
            })
            .ToListAsync();

        var result = new PagedResult<ProductCardViewModel>
        {
            Items      = items,
            TotalCount = total,
            Page       = page,
            PageSize   = pageSize
        };

        return View(result);
    }

    // ── 11.5 Dropdown list population (SelectListItem) ──────────────────────
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text  = c.CategoryName
            })
            .ToListAsync();

        ViewBag.Suppliers = await db.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.CompanyName)
            .Select(s => new SelectListItem
            {
                Value = s.SupplierId.ToString(),
                Text  = s.CompanyName + " (" + s.Country + ")"
            })
            .ToListAsync();

        return View();
    }

    // ── 11.6 Filtering by a list — IN (…) via Contains ──────────────────────
    // GET /Products/ByIds?ids=1&ids=2&ids=3
    public async Task<IActionResult> ByIds([FromQuery] int[]? ids)
    {
        if (ids is null || ids.Length == 0)
        {
            ViewData["Ids"] = "";
            return View(new List<ProductIdNamePriceDto>());
        }

        var products = await db.Products
            .AsNoTracking()
            .Where(p => ids.Contains(p.ProductId))
            .Select(p => new ProductIdNamePriceDto
            {
                ProductId   = p.ProductId,
                ProductName = p.ProductName,
                UnitPrice   = p.UnitPrice
            })
            .ToListAsync();

        ViewData["Ids"] = string.Join(", ", ids);
        return View(products);
    }

    // ── 11.7 Date range filtering ───────────────────────────────────────────
    public async Task<IActionResult> RecentOrders(int days = 365)
    {
        // Using a wide default window because the seed data is from 1996-1998.
        // With current date, "last 30 days" would return nothing — so we default
        // to 365 and let the user shrink it with ?days=30.
        var cutoff = DateTime.UtcNow.AddDays(-days);

        var orders = await db.Orders
            .AsNoTracking()
            .Where(o => o.OrderDate >= cutoff)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new RecentOrderViewModel
            {
                OrderId   = o.OrderId,
                OrderDate = o.OrderDate,
                Customer  = o.Customer!.CompanyName,
                Total     = o.OrderDetails.Sum(d => d.UnitPrice * d.Quantity)
            })
            .ToListAsync();

        ViewBag.Days  = days;
        ViewBag.Count = orders.Count;
        return View(orders);
    }

    // ── 11.8 Time-series aggregation — monthly revenue ──────────────────────
    public async Task<IActionResult> MonthlyRevenue(int year = 1997)
    {
        var data = await db.Orders
            .AsNoTracking()
            .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Year == year)
            .GroupBy(o => new { o.OrderDate!.Value.Year, o.OrderDate.Value.Month })
            .Select(g => new MonthlyRevenueDto
            {
                Year    = g.Key.Year,
                Month   = g.Key.Month,
                Orders  = g.Count(),
                Revenue = g.SelectMany(o => o.OrderDetails)
                           .Sum(d => d.UnitPrice * d.Quantity)
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        ViewData["Year"] = year;
        return View(data);
    }

    // ── 11.9 Many-to-many — Employees ↔ Territories ─────────────────────────
    public async Task<IActionResult> EmployeesWithTerritories()
    {
        var rows = await db.Employees
            .AsNoTracking()
            .Select(e => new EmployeeTerritoriesDto
            {
                Employee    = e.FirstName + " " + e.LastName,
                Title       = e.Title,
                Territories = e.Territories.Select(t => t.TerritoryDescription).ToList(),
                Count       = e.Territories.Count
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        return View(rows);
    }

    // ── 11.10 Autocomplete / typeahead endpoint ─────────────────────────────
    // GET /Products/Autocomplete?q=ch  (returns JSON — the API that a JS typeahead calls)
    public async Task<IActionResult> Autocomplete(string? q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            return Json(Array.Empty<object>());

        var suggestions = await db.Products
            .AsNoTracking()
            .Where(p => p.ProductName.StartsWith(q))
            .OrderBy(p => p.ProductName)
            .Take(10)
            .Select(p => new { id = p.ProductId, label = p.ProductName })
            .ToListAsync();

        return Json(suggestions);
    }

    // HTML page that exercises the JSON endpoint above with a live typeahead input.
    public IActionResult AutocompleteDemo() => View();

    // ── 11.11 Dashboard KPIs ────────────────────────────────────────────────
    public async Task<IActionResult> Dashboard()
    {
        // Anchor the dashboard date to the most recent seeded order so every
        // KPI returns meaningful numbers for the demo.
        var latestOrderDate = await db.Orders.MaxAsync(o => o.OrderDate) ?? DateTime.UtcNow;
        var monthStart = new DateTime(latestOrderDate.Year, latestOrderDate.Month, 1);

        var vm = new DashboardVm
        {
            TotalProducts    = await db.Products.CountAsync(),
            TotalCustomers   = await db.Customers.CountAsync(),
            OrdersThisMonth  = await db.Orders.CountAsync(o => o.OrderDate >= monthStart),
            RevenueThisMonth = await db.OrderDetails
                .Where(d => d.Order!.OrderDate >= monthStart)
                .SumAsync(d => d.UnitPrice * d.Quantity),
            LowStockCount    = await db.Products
                .CountAsync(p => (p.UnitsInStock ?? 0) < 10 && !p.Discontinued)
        };

        ViewBag.AnchorDate = monthStart;
        return View(vm);
    }

    // ── Details view for a single product (used from List/Search) ───────────
    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null) return NotFound();
        return View(product);
    }
}
