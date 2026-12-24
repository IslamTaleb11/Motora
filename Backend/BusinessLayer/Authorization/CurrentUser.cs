using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.Authorization;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private IReadOnlyCollection<string>? _permissions;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int? UserId
    {
        get
        {
            var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? Principal?.FindFirstValue("nameid");
            return int.TryParse(value, out var id) ? id : null;
        }
    }

    public int? EmployeeId
    {
        get
        {
            var value = Principal?.FindFirstValue("employee_id");
            return int.TryParse(value, out var id) ? id : null;
        }
    }

    public string Role =>
        Principal?.FindFirstValue(ClaimTypes.Role)
        ?? Principal?.FindFirstValue("role")
        ?? string.Empty;

    public IReadOnlyCollection<string> Permissions => _permissions ??= ResolvePermissions();

    private IReadOnlyCollection<string> ResolvePermissions()
    {
        var principal = Principal;
        if (principal is null)
            return Array.Empty<string>();

        var claims = principal.FindAll("permission")
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .ToList();

        if (claims.Count > 0)
            return claims.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

        // Backward compatibility for tokens issued before permission claims existed.
        return RolePermissions.GetPermissions(Role).ToArray();
    }

    public bool HasPermission(string permission) =>
        !string.IsNullOrWhiteSpace(permission) &&
        Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

    public bool HasAnyPermission(params string[] permissions) =>
        permissions.Any(HasPermission);

    public bool HasRole(string role) =>
        !string.IsNullOrWhiteSpace(role) &&
        string.Equals(Role, role, StringComparison.OrdinalIgnoreCase);
}
