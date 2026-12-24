namespace BusinessLayer.DTOs.Parts;

public class PartsPurchaseStatisticsDTO
{
    public int TotalPurchases { get; set; }
    public int PendingPurchases { get; set; }
    public int ReceivedPurchases { get; set; }
    public int CancelledPurchases { get; set; }
    public decimal TotalPurchaseAmount { get; set; }
}
