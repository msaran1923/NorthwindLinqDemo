namespace NorthwindLinqDemo.ViewModels;

public class ProductCardViewModel
{
    public int     ProductId { get; set; }
    public string  Name      { get; set; } = default!;
    public string? Category  { get; set; }
    public decimal Price     { get; set; }
    public int     Stock     { get; set; }
}
