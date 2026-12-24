namespace BusinessLayer.DTOs.Dashboard;

public class InventoryOverviewDTO
{
    public int LowStockPartsCount { get; set; }
    public int OutOfStockPartsCount { get; set; }
    public int PendingPurchasesCount { get; set; }
}
