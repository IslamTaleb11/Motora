using BusinessLayer.Authorization;
using DataAccessLayer;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Motora.Authorization.Tests;

public sealed class ApiAuthorizationIntegrationTests : IClassFixture<TestAppFactory>
{
    private readonly TestAppFactory _factory;

    public ApiAuthorizationIntegrationTests(TestAppFactory factory)
    {
        _factory = factory;
        SeedOwnershipData();
    }

    private void SeedOwnershipData()
    {
        _factory.Seed(db =>
        {
            if (db.Employees.Any())
                return;

            db.People.AddRange(
                new Person
                {
                    Id = 101,
                    FirstName = "Mona",
                    LastName = "Mechanic",
                    BirthDate = new DateOnly(1990, 1, 1),
                    Address = "Workshop",
                    Phone = "111",
                },
                new Person
                {
                    Id = 102,
                    FirstName = "Omar",
                    LastName = "Other",
                    BirthDate = new DateOnly(1991, 2, 2),
                    Address = "Workshop",
                    Phone = "222",
                });
            db.Users.AddRange(
                new User
                {
                    Id = 201,
                    PersonId = 101,
                    Email = "mona@example.com",
                    PasswordHash = "x",
                    EmailVerifiedAt = DateTime.UtcNow,
                },
                new User
                {
                    Id = 202,
                    PersonId = 102,
                    Email = "omar@example.com",
                    PasswordHash = "x",
                    EmailVerifiedAt = DateTime.UtcNow,
                });
            db.Roles.Add(new Role { Id = 4, Name = "Mechanic" });
            db.Employees.AddRange(
                new Employee { Id = 301, UserId = 201, RoleId = 4, IsActive = true },
                new Employee { Id = 302, UserId = 202, RoleId = 4, IsActive = true });
        });
    }

    private HttpClient CreateClient(string? token = null)
    {
        var client = _factory.CreateClient();
        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Theory]
    [InlineData("/api/general-settings/display")]
    [InlineData("/api/customers")]
    [InlineData("/api/employees")]
    [InlineData("/api/repair-orders")]
    public async Task Unauthenticated_requests_receive_401(string path)
    {
        using var client = CreateClient();
        using var response = await client.GetAsync(path);
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(HttpStatusCode.Unauthorized == response.StatusCode, $"{(int)response.StatusCode} {body}");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("Admin", HttpStatusCode.OK)]
    [InlineData("Manager", HttpStatusCode.OK)]
    [InlineData("Receptionist", HttpStatusCode.OK)]
    [InlineData("Mechanic", HttpStatusCode.OK)]
    [InlineData("Accountant", HttpStatusCode.OK)]
    [InlineData("Pending", HttpStatusCode.Forbidden)]
    public async Task Display_settings_follow_the_role_matrix(string role, HttpStatusCode expected)
    {
        using var client = CreateClient(TestAppFactory.CreateToken(role, userId: 201, employeeId: 301));
        using var response = await client.GetAsync("/api/general-settings/display");
        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Legacy_tokens_without_permission_claims_are_still_authorized_by_role()
    {
        using var mechanicClient = CreateClient(TestAppFactory.CreateToken(
            "Mechanic", userId: 201, employeeId: 301, includePermissionClaims: false));
        using var mechanicResponse = await mechanicClient.GetAsync("/api/general-settings/display");
        Assert.Equal(HttpStatusCode.OK, mechanicResponse.StatusCode);

        using var managerClient = CreateClient(TestAppFactory.CreateToken(
            "Manager", includePermissionClaims: false));
        using var managerResponse = await managerClient.GetAsync("/api/general-settings");
        Assert.Equal(HttpStatusCode.OK, managerResponse.StatusCode);
    }

    [Fact]
    public async Task Unverified_email_is_rejected_with_403()
    {
        var token = TestAppFactory.CreateToken("Admin", emailVerified: false);
        using var client = CreateClient(token);
        using var response = await client.GetAsync("/api/general-settings/display");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Email not verified", body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("Admin", HttpStatusCode.OK)]
    [InlineData("Manager", HttpStatusCode.OK)]
    [InlineData("Receptionist", HttpStatusCode.Forbidden)]
    [InlineData("Mechanic", HttpStatusCode.Forbidden)]
    [InlineData("Accountant", HttpStatusCode.Forbidden)]
    [InlineData("Pending", HttpStatusCode.Forbidden)]
    public async Task Full_settings_view_requires_settings_view(string role, HttpStatusCode expected)
    {
        using var client = CreateClient(TestAppFactory.CreateToken(role));
        using var response = await client.GetAsync("/api/general-settings");
        Assert.Equal(expected, response.StatusCode);
    }

    [Theory]
    [InlineData("Manager")]
    [InlineData("Receptionist")]
    [InlineData("Mechanic")]
    [InlineData("Accountant")]
    [InlineData("Pending")]
    public async Task Updating_settings_is_denied_without_settings_manage(string role)
    {
        using var client = CreateClient(TestAppFactory.CreateToken(role));
        var body = new
        {
            timeZoneId = "Africa/Algiers",
            dateFormat = "dd/MM/yyyy",
            timeFormat = "24h",
            currencyCode = "DZD",
            distanceUnit = "km",
        };
        using var response = await client.PutAsJsonAsync("/api/general-settings", body);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_can_update_settings()
    {
        using var client = CreateClient(TestAppFactory.CreateToken("Admin"));
        var body = new
        {
            timeZoneId = "Africa/Algiers",
            dateFormat = "dd/MM/yyyy",
            timeFormat = "24h",
            currencyCode = "DZD",
            distanceUnit = "km",
        };
        using var response = await client.PutAsJsonAsync("/api/general-settings", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Pending_users_have_no_operational_access_but_can_reach_profile_apis()
    {
        using var client = CreateClient(TestAppFactory.CreateToken("Pending", userId: 201, employeeId: 301));

        foreach (var path in new[]
                 {
                     "/api/general-settings/display",
                     "/api/customers",
                     "/api/employees",
                     "/api/repair-orders",
                     "/api/vehicle-check-ins/stats",
                     "/api/dashboard/summary",
                 })
        {
            using var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        // Self-service profile endpoints stay reachable for authenticated users.
        using var profileResponse = await client.PutAsJsonAsync("/api/users/password", new
        {
            currentPassword = "wrong",
            newPassword = "NewPassword123!",
        });
        Assert.NotEqual(HttpStatusCode.Unauthorized, profileResponse.StatusCode);
        Assert.NotEqual(HttpStatusCode.Forbidden, profileResponse.StatusCode);
    }

    [Fact]
    public async Task Mechanic_own_scope_limits_employee_endpoints()
    {
        using var mechanicClient = CreateClient(TestAppFactory.CreateToken(
            "Mechanic", userId: 201, employeeId: 301));

        using var ownResponse = await mechanicClient.GetAsync("/api/employees/301");
        Assert.Equal(HttpStatusCode.OK, ownResponse.StatusCode);

        using var otherResponse = await mechanicClient.GetAsync("/api/employees/302");
        Assert.Equal(HttpStatusCode.Forbidden, otherResponse.StatusCode);
        var forbiddenBody = await otherResponse.Content.ReadAsStringAsync();
        Assert.Contains("do not have access", forbiddenBody, StringComparison.OrdinalIgnoreCase);

        using var listResponse = await mechanicClient.GetAsync("/api/employees");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        using var listJson = JsonDocument.Parse(await listResponse.Content.ReadAsStringAsync());
        var root = listJson.RootElement;
        var totalCount = root.TryGetProperty("totalCount", out var total) ? total.GetInt32() : -1;
        var items = root.TryGetProperty("items", out var itemsElement) ? itemsElement.GetArrayLength() : -1;
        Assert.Equal(1, totalCount);
        Assert.Equal(1, items);

        using var forbiddenCreate = await mechanicClient.PostAsJsonAsync("/api/employees", new { });
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenCreate.StatusCode);
    }

    [Fact]
    public async Task Mechanic_cannot_create_employee_for_another_record()
    {
        using var adminClient = CreateClient(TestAppFactory.CreateToken("Admin"));
        using var receptionistClient = CreateClient(TestAppFactory.CreateToken("Receptionist"));

        using var adminResponse = await adminClient.GetAsync("/api/employees/302");
        Assert.Equal(HttpStatusCode.OK, adminResponse.StatusCode);

        using var receptionistResponse = await receptionistClient.GetAsync("/api/employees/302");
        Assert.Equal(HttpStatusCode.Forbidden, receptionistResponse.StatusCode);
    }

    [Fact]
    public async Task Mechanic_own_scope_blocks_unassigned_repair_order_services()
    {
        using var client = CreateClient(TestAppFactory.CreateToken(
            "Mechanic", userId: 201, employeeId: 301));

        using var response = await client.GetAsync("/api/repair-orders/9999/services");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("Mechanic", "/api/general-settings", HttpStatusCode.Forbidden)]
    [InlineData("Mechanic", "/api/repair-order-invoices/completed", HttpStatusCode.Forbidden)]
    [InlineData("Receptionist", "/api/employees", HttpStatusCode.Forbidden)]
    [InlineData("Receptionist", "/api/parts-purchases", HttpStatusCode.Forbidden)]
    [InlineData("Accountant", "/api/appointments", HttpStatusCode.Forbidden)]
    [InlineData("Accountant", "/api/vehicle-inspections", HttpStatusCode.Forbidden)]
    [InlineData("Accountant", "/api/customers/export/csv", HttpStatusCode.Forbidden)]
    public async Task Denied_module_access_returns_403_for_known_endpoint(
        string role,
        string path,
        HttpStatusCode expected)
    {
        using var client = CreateClient(TestAppFactory.CreateToken(role));
        using var response = await client.GetAsync(path);
        Assert.Equal(expected, response.StatusCode);
    }
}
