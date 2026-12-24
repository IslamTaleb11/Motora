using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.SupplierParts;

public class CreatePartAndLinkDTO
{
    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(255)]
    public string SKU { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int BrandId { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CostPrice { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal SellingPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumStock { get; set; }

    [StringLength(255)]
    public string? Location { get; set; }

    [StringLength(255)]
    public string? Barcode { get; set; }

    public string? Description { get; set; }

    [StringLength(255)]
    public string? SupplierPartNumber { get; set; }
}
