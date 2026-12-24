namespace BusinessLayer.DTOs.Users;

public sealed class UserListDTO
{
    public int UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public bool IsEmailVerified { get; init; }
    public bool IsEmployee { get; init; }
}
