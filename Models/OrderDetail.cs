using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

// Composite key (OrderId, ProductId) is configured via Fluent API in NorthwindContext.
// NOTE: the real Northwind table name has a SPACE — "Order Details" — not "OrderDetails".
[Table("Order Details")]
public class OrderDetail
{
    public int OrderId   { get; set; }
    public int ProductId { get; set; }

    public decimal UnitPrice { get; set; }

    public short Quantity { get; set; }
    public float Discount { get; set; }

    public Order?   Order   { get; set; }
    public Product? Product { get; set; }
}
