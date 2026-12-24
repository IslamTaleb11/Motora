using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Auth
{
    public class ResetPasswordRequestDTO
    {
        [Required(ErrorMessage = "Token is required.")]
        public string Token { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "Password must contain upper and lower case letters, a digit and a special character.")]
        public string Password { get; set; } = null!;
    }
}
