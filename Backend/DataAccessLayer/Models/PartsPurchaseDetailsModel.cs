using Shared.Enums;

namespace DataAccessLayer.Models;

public class PartsPurchaseDetailsModel
{
    public int Id { get; set; }
    public string PurchaseNumber { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public PurchaseStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<PartsPurchaseItemDetailsModel> Items { get; set; } = new();
}

public class PartsPurchaseItemDetailsModel
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalPrice { get; set; }
}
