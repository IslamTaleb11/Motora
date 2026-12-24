using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Users;

public sealed class UserProfileUpdateDTO
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(255, ErrorMessage = "First name must be at most 255 characters.")]
    [RegularExpression(@"^[\p{L}]+(?:[ '\-][\p{L}]+)*$", ErrorMessage = "First name contains invalid characters.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Second name is required.")]
    [StringLength(255, ErrorMessage = "Second name must be at most 255 characters.")]
    [RegularExpression(@"^[\p{L}]+(?:[ '\-][\p{L}]+)*$", ErrorMessage = "Second name contains invalid characters.")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(255, ErrorMessage = "Email must be at most 255 characters.")]
    public string Email { get; set; } = null!;
}
