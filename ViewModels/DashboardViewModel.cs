namespace InventoryManagement.ViewModels;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalSuppliers { get; set; }
    public int TotalReceipts { get; set; }
    public int TotalIssues { get; set; }
    public int LowStockProducts { get; set; }
    public decimal TotalInventoryValue { get; set; }
}
