using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Auth;

public class LoginRequestDTO
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [MaxLength(255)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    [MaxLength(100)]
    public string Password { get; set; } = null!;
}
