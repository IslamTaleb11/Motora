using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Shared.Enums;
using System.Security.Claims;
using Xunit;

namespace Motora.Authorization.Tests;

public sealed class AuthorizationServiceTests : IClassFixture<TestAppFactory>
{
    private readonly IAuthorizationService _authorizationService;

    public AuthorizationServiceTests(TestAppFactory factory)
    {
        _authorizationService = factory.Services.GetRequiredService<IAuthorizationService>();
    }

    private static ClaimsPrincipal CreatePrincipal(
        string role,
        bool includePermissionClaims,
        IEnumerable<string>? overridePermissions = null,
        bool authenticated = true)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "1"),
            new("employee_id", "5"),
            new("role_id", ((int)Enum.Parse<RoleEnum>(role)).ToString()),
        };
        if (!string.IsNullOrEmpty(role))
            claims.Add(new Claim(ClaimTypes.Role, role));
        if (includePermissionClaims)
        {
            foreach (var permission in overridePermissions ?? RolePermissions.GetPermissions(role))
                claims.Add(new Claim("permission", permission));
        }
        var identity = new ClaimsIdentity(claims, authenticated ? "TestAuth" : null);
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public async Task Every_role_is_authorized_for_exactly_its_mapped_permissions()
    {
        foreach (var role in Enum.GetNames<RoleEnum>())
        {
            var principal = CreatePrincipal(role, includePermissionClaims: true);
            foreach (var permission in Permissions.All)
            {
                var expected = RolePermissions.HasPermission(role, permission);
                var result = await _authorizationService.AuthorizeAsync(principal, null, permission);
                Assert.Equal(expected, result.Succeeded);
            }
        }
    }

    [Fact]
    public async Task Legacy_tokens_without_permission_claims_fall_back_to_the_role_map()
    {
        foreach (var role in Enum.GetNames<RoleEnum>())
        {
            var principal = CreatePrincipal(role, includePermissionClaims: false);
            foreach (var permission in Permissions.All)
            {
                var expected = RolePermissions.HasPermission(role, permission);
                var result = await _authorizationService.AuthorizeAsync(principal, null, permission);
                Assert.Equal(expected, result.Succeeded);
            }
        }
    }

    [Fact]
    public async Task Permission_claims_on_the_token_are_authoritative()
    {
        var restrictedAdmin = CreatePrincipal(
            "Admin",
            includePermissionClaims: true,
            overridePermissions: new[] { Permissions.CustomersView });

        Assert.True((await _authorizationService.AuthorizeAsync(restrictedAdmin, null, Permissions.CustomersView)).Succeeded);
        Assert.False((await _authorizationService.AuthorizeAsync(restrictedAdmin, null, Permissions.CustomersManage)).Succeeded);
        Assert.False((await _authorizationService.AuthorizeAsync(restrictedAdmin, null, Permissions.SettingsManage)).Succeeded);
    }

    [Fact]
    public async Task Unauthenticated_callers_never_satisfy_permission_policies()
    {
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
        var pending = CreatePrincipal("Pending", includePermissionClaims: true);
        var admin = CreatePrincipal("Admin", includePermissionClaims: true);

        foreach (var permission in Permissions.All)
        {
            Assert.False((await _authorizationService.AuthorizeAsync(anonymous, null, permission)).Succeeded);
            Assert.False((await _authorizationService.AuthorizeAsync(pending, null, permission)).Succeeded);
            Assert.True((await _authorizationService.AuthorizeAsync(admin, null, permission)).Succeeded);
        }
    }

    [Fact]
    public async Task Manager_is_denied_only_the_admin_management_actions()
    {
        var manager = CreatePrincipal("Manager", includePermissionClaims: true);

        foreach (var permission in new[]
                 {
                     Permissions.SettingsManage,
                     Permissions.UsersManage,
                     Permissions.RolesManage,
                 })
        {
            Assert.False((await _authorizationService.AuthorizeAsync(manager, null, permission)).Succeeded);
        }

        foreach (var permission in new[]
                 {
                     Permissions.SettingsView,
                     Permissions.UsersView,
                     Permissions.RolesView,
                     Permissions.CustomersManage,
                     Permissions.InvoicesCreate,
                     Permissions.PayrollManage,
                 })
        {
            Assert.True((await _authorizationService.AuthorizeAsync(manager, null, permission)).Succeeded);
        }
    }
}
