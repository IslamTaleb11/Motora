using Shared.Enums;

namespace BusinessLayer.DTOs.Parts;

public class PartsPurchaseCreateResponseDTO
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public PurchaseStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<CreatedPartDTO> Parts { get; set; } = new();
    public List<CreatedPurchaseItemDTO> PurchaseItems { get; set; } = new();
}

public class CreatedPartDTO
{
    public int Id { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class CreatedPurchaseItemDTO
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public int PurchaseId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalPrice { get; set; }
}
