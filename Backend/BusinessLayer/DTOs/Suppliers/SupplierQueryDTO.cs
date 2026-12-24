using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Suppliers;

public class SupplierQueryDTO
{
    // Query string binding: /api/suppliers?pageNumber=2&pageSize=50&status=Active&searchTerm=acme
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than 0.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    public string? SearchTerm { get; set; }

    public SupplierFilterEnum.SupplierFilter Status { get; set; } = SupplierFilterEnum.SupplierFilter.All;
}
