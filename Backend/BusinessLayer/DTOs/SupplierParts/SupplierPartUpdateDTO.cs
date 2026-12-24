using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.SupplierParts;

public class SupplierPartUpdateDTO
{
    [StringLength(255)]
    public string? SupplierPartNumber { get; set; }
}
