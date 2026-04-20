namespace NorthwindLinqDemo.ViewModels;

public class RecentOrderViewModel
{
    public int       OrderId   { get; set; }
    public DateTime? OrderDate { get; set; }
    public string?   Customer  { get; set; }
    public decimal   Total     { get; set; }
}
