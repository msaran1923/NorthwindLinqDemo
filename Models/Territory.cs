using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Territories")]
public class Territory
{
    [Key, StringLength(20)]
    public string TerritoryId { get; set; } = default!;

    [Required, StringLength(50)]
    public string TerritoryDescription { get; set; } = default!;

    public int RegionId { get; set; }

    public Region? Region { get; set; }

    // Skip-navigation for the many-to-many with Employee.
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
