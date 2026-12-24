using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Customers;

public class CustomerComplaintCreateDTO
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }
}
