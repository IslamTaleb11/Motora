namespace BusinessLayer.DTOs.Users;

public sealed class CurrentUserDTO
{
    public int UserId { get; init; }
    public int EmployeeId { get; init; }
    public int RoleId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Name of the role assigned to the employee record (e.g. "Admin").
    /// </summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>
    /// Whether the employee record linked to the user is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Permissions granted to the current role.
    /// </summary>
    public IReadOnlyList<string> Permissions { get; init; } = Array.Empty<string>();
}
