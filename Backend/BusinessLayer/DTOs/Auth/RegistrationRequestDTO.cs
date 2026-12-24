using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Auth;

public class RegistrationRequestDTO
{
    [Required(ErrorMessage = "First name is required.")]
    [MaxLength(255)]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Last name is required.")]
    [MaxLength(255)]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [MaxLength(255)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    [MaxLength(100)]
    [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "Password must contain upper and lower case letters, a digit and a special character.")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Birth date is required.")]
    public DateOnly BirthDate { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required.")]
    [MaxLength(255)]
    public string Phone { get; set; } = null!;
}
