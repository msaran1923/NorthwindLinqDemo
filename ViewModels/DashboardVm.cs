namespace NorthwindLinqDemo.ViewModels;

public class DashboardVm
{
    public int     TotalProducts    { get; set; }
    public int     TotalCustomers   { get; set; }
    public int     OrdersThisMonth  { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public int     LowStockCount    { get; set; }
}
