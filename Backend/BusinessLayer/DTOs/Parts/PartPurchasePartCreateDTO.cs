using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Parts;

public class PartPurchasePartCreateDTO
{
    [Range(1, int.MaxValue)]
    public int PartId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
