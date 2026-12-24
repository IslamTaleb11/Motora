using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderSearchQueryDTO : RepairOrderQueryDTO
{
    [Required(ErrorMessage = "SearchTerm is required.")]
    [StringLength(100, ErrorMessage = "SearchTerm cannot exceed 100 characters.")]
    public string? SearchTerm { get; set; }
}
