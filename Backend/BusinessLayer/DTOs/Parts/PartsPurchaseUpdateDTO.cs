using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Parts;

public class PartsPurchaseUpdateDTO
{
    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    public DateTime PurchaseDate { get; set; }

    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus PaymentStatus { get; set; }

    [StringLength(4000)]
    public string? Notes { get; set; }
}
