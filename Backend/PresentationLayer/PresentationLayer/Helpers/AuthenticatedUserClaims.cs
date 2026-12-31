using System.Security.Claims;
using BusinessLayer.Authorization;

namespace PresentationLayer.Helpers;

public static class AuthenticatedUserClaims
{
    public static int GetUserId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId) && userId > 0
            ? userId
            : throw new UnauthorizedAccessException("Invalid authenticated user.");
    }

    public static int? GetEmployeeId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("employee_id");
        return int.TryParse(value, out var employeeId) && employeeId > 0
            ? employeeId
            : null;
    }

    public static bool HasPermission(ClaimsPrincipal user, string permission)
    {
        return user.Claims
            .Where(claim => claim.Type == ClaimTypes.Role)
            .Any(claim => RolePermissions.HasPermission(claim.Value, permission));
    }
}
