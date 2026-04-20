using Microsoft.EntityFrameworkCore;
using NorthwindLinqDemo.Models;

namespace NorthwindLinqDemo.Data;

public class NorthwindContext : DbContext
{
    public NorthwindContext(DbContextOptions<NorthwindContext> options) : base(options) { }

    public DbSet<Category>    Categories    => Set<Category>();
    public DbSet<Product>     Products      => Set<Product>();
    public DbSet<Supplier>    Suppliers     => Set<Supplier>();
    public DbSet<Customer>    Customers     => Set<Customer>();
    public DbSet<Order>       Orders        => Set<Order>();
    public DbSet<OrderDetail> OrderDetails  => Set<OrderDetail>();
    public DbSet<Employee>    Employees     => Set<Employee>();
    public DbSet<Shipper>     Shippers      => Set<Shipper>();
    public DbSet<Region>      Regions       => Set<Region>();
    public DbSet<Territory>   Territories   => Set<Territory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── OrderDetail: composite primary key (OrderId, ProductId) ──────────
        modelBuilder.Entity<OrderDetail>()
            .HasKey(od => new { od.OrderId, od.ProductId });

        modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(od => od.OrderId);

        modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Product)
            .WithMany(p => p.OrderDetails)
            .HasForeignKey(od => od.ProductId);

        // ── Product relationships ────────────────────────────────────────────
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Supplier)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.SupplierId);

        // ── Order relationships ──────────────────────────────────────────────
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Employee)
            .WithMany(e => e.Orders)
            .HasForeignKey(o => o.EmployeeId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Shipper)
            .WithMany(s => s.Orders)
            .HasForeignKey(o => o.ShipVia);

        // ── Employee self-reference (Manager / Reports) ──────────────────────
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(e => e.Reports)
            .HasForeignKey(e => e.ReportsTo)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Territory -> Region ─────────────────────────────────────────────
        modelBuilder.Entity<Territory>()
            .HasOne(t => t.Region)
            .WithMany(r => r.Territories)
            .HasForeignKey(t => t.RegionId);

        // ── Many-to-many skip navigation: Employees <-> Territories ──────────
        // Maps to the real Northwind EmployeeTerritories junction table, which
        // has just two columns: EmployeeID and TerritoryID (composite PK).
        // Without these explicit FK names, EF Core would generate its convention
        // names (TerritoriesTerritoryId / EmployeesEmployeeId) and blow up against
        // the real schema.
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.Territories)
            .WithMany(t => t.Employees)
            .UsingEntity<Dictionary<string, object>>(
                "EmployeeTerritories",
                j => j.HasOne<Territory>()
                      .WithMany()
                      .HasForeignKey("TerritoryId"),
                j => j.HasOne<Employee>()
                      .WithMany()
                      .HasForeignKey("EmployeeId"),
                j =>
                {
                    j.HasKey("EmployeeId", "TerritoryId");
                    j.ToTable("EmployeeTerritories");
                });
    }
}
