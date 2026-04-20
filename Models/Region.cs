using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Region")]
public class Region
{
    [Key]
    public int RegionId { get; set; }

    [Required, StringLength(50)]
    public string RegionDescription { get; set; } = default!;

    public ICollection<Territory> Territories { get; set; } = new List<Territory>();
}
