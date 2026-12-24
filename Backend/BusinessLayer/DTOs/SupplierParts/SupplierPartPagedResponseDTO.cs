namespace BusinessLayer.DTOs.SupplierParts;

public class SupplierPartPagedResponseDTO
{
    public List<SupplierPartListDTO> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
