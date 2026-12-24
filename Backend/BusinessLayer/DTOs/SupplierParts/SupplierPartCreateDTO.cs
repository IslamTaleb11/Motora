using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.SupplierParts;

public class SupplierPartCreateDTO
{
    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    [Range(1, int.MaxValue)]
    public int PartId { get; set; }

    [StringLength(255)]
    public string? SupplierPartNumber { get; set; }
}
