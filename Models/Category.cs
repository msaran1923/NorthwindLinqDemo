using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Categories")]
public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required, StringLength(15)]
    public string CategoryName { get; set; } = default!;

    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
