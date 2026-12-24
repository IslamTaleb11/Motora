using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.SupplierParts;

public class SupplierPartQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than 0.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    public int? SupplierId { get; set; }
    public SupplierPartStatus Status { get; set; } = SupplierPartStatus.All;
    public int? CategoryId { get; set; }
}
