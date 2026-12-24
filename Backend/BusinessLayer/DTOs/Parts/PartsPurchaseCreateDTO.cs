using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Parts;

public class PartsPurchaseCreateDTO
{
    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    public DateTime PurchaseDate { get; set; }

    [EnumDataType(typeof(PurchaseStatus))]
    public PurchaseStatus Status { get; set; }

    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus PaymentStatus { get; set; }

    [StringLength(4000)]
    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    public List<PartPurchasePartCreateDTO> Parts { get; set; } = new();
}
