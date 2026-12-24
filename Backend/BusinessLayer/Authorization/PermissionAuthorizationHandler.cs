using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace BusinessLayer.Authorization;

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }

    public string Permission { get; }
}

/// <summary>
/// Succeeds when the JWT carries the required permission claim or, for tokens
/// issued before permission claims existed, when the centralized role map
/// grants the permission to one of the caller's roles.
/// </summary>
public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var user = context.User;
        if (user.Identity?.IsAuthenticated != true)
            return Task.CompletedTask;

        var permissionClaims = user.FindAll("permission")
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .ToList();

        if (permissionClaims.Count > 0)
        {
            if (permissionClaims.Contains(requirement.Permission, StringComparer.OrdinalIgnoreCase))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }

        var roles = user.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .Concat(user.FindAll("role").Select(c => c.Value));

        foreach (var role in roles)
        {
            if (RolePermissions.HasPermission(role, requirement.Permission))
            {
                context.Succeed(requirement);
                break;
            }
        }

        return Task.CompletedTask;
    }
}
