using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.SupplierParts;

public class SupplierPartSearchDTO : SupplierPartQueryDTO
{
    [Required(AllowEmptyStrings = false)]
    public string SearchTerm { get; set; } = string.Empty;
}
