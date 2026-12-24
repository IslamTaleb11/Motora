using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Customers;

public class CustomerUpdateDTO
{
    [Required(ErrorMessage = "Id is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "First name must be between 1 and 255 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Last name must be between 1 and 255 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Primary phone is required.")]
    [StringLength(50, ErrorMessage = "Primary phone must be at most 50 characters.")]
    public string PrimaryPhone { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Secondary phone must be at most 50 characters.")]
    public string? SecondaryPhone { get; set; }

    [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
    [StringLength(255, ErrorMessage = "Email must be at most 255 characters.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Customer status is required.")]
    public bool CustomerStatus { get; set; }

    [StringLength(255, ErrorMessage = "Address must be at most 255 characters.")]
    public string? Address { get; set; }

    [StringLength(1000, ErrorMessage = "Notes must be at most 1000 characters.")]
    public string? Notes { get; set; }
}
