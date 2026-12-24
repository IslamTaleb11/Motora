using Shared.Enums;

namespace BusinessLayer.DTOs.StockMovements;

public class StockMovementDetailsDTO
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int Id { get; set; }
    public MovementType MovementType { get; set; }
    public ReferenceType? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public int Quantity { get; set; }
    public int QuantityBefore { get; set; }
    public int QuantityAfter { get; set; }
    public DateTime MovementDate { get; set; }
    public int? CreatedById { get; set; }
    public string? CreatedByName { get; set; }
    public string? Reason { get; set; }
}
