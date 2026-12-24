namespace BusinessLayer.DTOs.StockMovements;

public class StockMovementStatisticsDTO
{
    public int TotalMovements { get; set; }
    public int PurchaseMovements { get; set; }
    public int ConsumptionMovements { get; set; }
    public int ReturnMovements { get; set; }
    public int DamageMovements { get; set; }
    public int AdjustmentMovements { get; set; }
}
