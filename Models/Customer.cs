using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Customers")]
public class Customer
{
    // Northwind uses 5-char alphanumeric codes (e.g. "ALFKI") as the primary key.
    [Key, StringLength(5)]
    public string CustomerId { get; set; } = default!;

    [Required, StringLength(40)]
    public string CompanyName { get; set; } = default!;

    [StringLength(30)] public string? ContactName  { get; set; }
    [StringLength(30)] public string? ContactTitle { get; set; }
    [StringLength(60)] public string? Address      { get; set; }
    [StringLength(15)] public string? City         { get; set; }
    [StringLength(15)] public string? Region       { get; set; }
    [StringLength(10)] public string? PostalCode   { get; set; }
    [StringLength(15)] public string? Country      { get; set; }
    [StringLength(24)] public string? Phone        { get; set; }
    [StringLength(24)] public string? Fax          { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
