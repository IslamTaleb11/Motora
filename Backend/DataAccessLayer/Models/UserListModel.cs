namespace DataAccessLayer.Models;

public sealed class UserListModel
{
    public int UserId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public DateTime? EmailVerifiedAt { get; init; }
    public bool IsEmployee { get; init; }
}
