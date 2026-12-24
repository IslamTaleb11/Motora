using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Auth;

public class ResendVerificationRequestDTO
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = null!;
}
