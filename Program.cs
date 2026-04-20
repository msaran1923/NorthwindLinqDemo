using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Services ────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// EF Core with SQL Server Express. Connection string is in appsettings.json.
// The default targets .\SQLEXPRESS; change to (localdb)\MSSQLLocalDB if you
// prefer LocalDB, or to a full SQL Server instance for production.
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Northwind"))
           // Helpful during lectures — shows generated SQL in the console.
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging(builder.Environment.IsDevelopment()));

var app = builder.Build();

// ── Pipeline ────────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
