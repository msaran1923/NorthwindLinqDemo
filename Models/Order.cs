using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Orders")]
public class Order
{
    [Key]
    public int OrderId { get; set; }

    [StringLength(5)]
    public string? CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public DateTime? OrderDate    { get; set; }
    public DateTime? RequiredDate { get; set; }
    public DateTime? ShippedDate  { get; set; }

    public int? ShipVia { get; set; }

    public decimal? Freight { get; set; }

    [StringLength(40)] public string? ShipName       { get; set; }
    [StringLength(60)] public string? ShipAddress    { get; set; }
    [StringLength(15)] public string? ShipCity       { get; set; }
    [StringLength(15)] public string? ShipRegion     { get; set; }
    [StringLength(10)] public string? ShipPostalCode { get; set; }
    [StringLength(15)] public string? ShipCountry    { get; set; }

    // Navigation properties
    public Customer? Customer { get; set; }
    public Employee? Employee { get; set; }
    public Shipper?  Shipper  { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
