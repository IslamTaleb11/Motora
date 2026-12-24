namespace BusinessLayer.Authorization;

/// <summary>
/// Read-only view of the authenticated caller derived from validated JWT claims.
/// Services use this for ownership checks and role-scoped data instead of
/// trusting identifiers supplied by the client.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    int? UserId { get; }
    int? EmployeeId { get; }
    string Role { get; }
    IReadOnlyCollection<string> Permissions { get; }

    bool HasPermission(string permission);
    bool HasAnyPermission(params string[] permissions);
    bool HasRole(string role);
}
