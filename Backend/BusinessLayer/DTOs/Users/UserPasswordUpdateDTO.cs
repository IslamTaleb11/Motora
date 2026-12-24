using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Users;

public sealed class UserPasswordUpdateDTO
{
    [Required(ErrorMessage = "Old password is required.")]
    public string OldPassword { get; set; } = null!;

    [Required(ErrorMessage = "New password is required.")]
    [MinLength(8, ErrorMessage = "New password must be at least 8 characters.")]
    [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "New password must contain upper and lower case letters, a digit, and a special character.")]
    public string NewPassword { get; set; } = null!;

    [Required(ErrorMessage = "Password confirmation is required.")]
    [Compare(nameof(NewPassword), ErrorMessage = "New password and confirmation password must match.")]
    public string ConfirmPassword { get; set; } = null!;
}
