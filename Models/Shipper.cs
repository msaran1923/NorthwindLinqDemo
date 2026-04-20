using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Shippers")]
public class Shipper
{
    [Key]
    public int ShipperId { get; set; }

    [Required, StringLength(40)]
    public string CompanyName { get; set; } = default!;

    [StringLength(24)]
    public string? Phone { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
