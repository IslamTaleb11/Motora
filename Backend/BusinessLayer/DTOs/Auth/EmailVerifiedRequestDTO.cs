using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Auth;

public class EmailVerifiedRequestDTO
{
    [Required(ErrorMessage = "Token is required.")]
    public string Token { get; set; } = null!;
}
