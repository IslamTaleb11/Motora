namespace BusinessLayer.DTOs.Parts;

public class PartSupplierDTO
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? SupplierPartNumber { get; set; }
    public bool IsActive { get; set; }
}
