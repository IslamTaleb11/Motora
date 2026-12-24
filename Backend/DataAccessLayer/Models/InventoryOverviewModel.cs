namespace DataAccessLayer.Models;

public sealed class InventoryOverviewModel
{
    public int LowStockPartsCount { get; set; }
    public int OutOfStockPartsCount { get; set; }
    public int PendingPurchasesCount { get; set; }
}
