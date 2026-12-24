using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.PaymentMethods;

public class PaymentMethodUpdateDTO
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }
}
