using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Suppliers;

public class SupplierUpdateDTO
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 255 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Phone must be between 1 and 255 characters.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
    [StringLength(255, ErrorMessage = "Email must be at most 255 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(1000, ErrorMessage = "Address must be at most 1000 characters.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tax number is required.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Tax number must be between 1 and 255 characters.")]
    public string TaxNumber { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Notes must be at most 1000 characters.")]
    public string? Notes { get; set; }
}
