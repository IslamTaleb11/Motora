using BusinessLayer.Authorization;
using BusinessLayer.Exceptions;
using Microsoft.AspNetCore.Authorization;
using PresentationLayer.Middleware;
using Shared.Enums;
using System.Security.Claims;
using Xunit;

namespace Motora.Authorization.Tests;

public sealed class RolePermissionMatrixTests
{
    private static readonly string[] ManagerExcluded =
    {
        Permissions.SettingsManage,
        Permissions.UsersManage,
        Permissions.RolesManage,
    };

    private static readonly string[] ReceptionistExpected =
    {
        Permissions.DashboardView, Permissions.DashboardReception,
        Permissions.CustomersView, Permissions.CustomersManage, Permissions.CustomersExport,
        Permissions.CustomerComplaintsView, Permissions.CustomerComplaintsManage, Permissions.CustomerComplaintsExport,
        Permissions.CustomerVehiclesView, Permissions.CustomerVehiclesManage,
        Permissions.VehiclesView, Permissions.VehiclesManage, Permissions.VehiclesExport,
        Permissions.AppointmentsView, Permissions.AppointmentsManage, Permissions.AppointmentsExport,
        Permissions.VehicleCheckInsView, Permissions.VehicleCheckInsManage, Permissions.VehicleCheckInsExport,
        Permissions.InspectionsView, Permissions.InspectionItemsView,
        Permissions.RepairOrdersView, Permissions.RepairOrdersCreate, Permissions.RepairOrdersUpdate, Permissions.RepairOrdersStatus,
        Permissions.RepairOrderAmendmentsView, Permissions.RepairOrderAmendmentsManage,
        Permissions.RepairOrderAmendmentsStatus, Permissions.RepairOrderAmendmentsAssign,
        Permissions.VehicleRepairsManage,
        Permissions.ServicesView,
        Permissions.InvoicesView, Permissions.InvoicesCreate,
        Permissions.RepairOrderPaymentsView, Permissions.RepairOrderPaymentsRecord,
        Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
        Permissions.PaymentMethodsView,
        Permissions.ReportsView,
        Permissions.SettingsDisplay,
    };

    private static readonly string[] MechanicExpected =
    {
        Permissions.DashboardView, Permissions.DashboardOwn,
        Permissions.CustomersView,
        Permissions.CustomerComplaintsView,
        Permissions.CustomerVehiclesView,
        Permissions.VehiclesView,
        Permissions.AppointmentsView,
        Permissions.VehicleCheckInsView,
        Permissions.InspectionsView, Permissions.InspectionsManage, Permissions.InspectionsStatus,
        Permissions.InspectionItemsView,
        Permissions.RepairOrdersView,
        Permissions.RepairOrderAmendmentsView,
        Permissions.ServicesView,
        Permissions.WorkSessionsView, Permissions.WorkSessionsManage,
        Permissions.ExtraHoursView, Permissions.ExtraHoursCreate,
        Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
        Permissions.StockMovementsView,
        Permissions.StockReservationsView,
        Permissions.EmployeesView, Permissions.CompensationView,
        Permissions.PayrollView,
        Permissions.EmployeePaymentsView,
        Permissions.SettingsDisplay,
    };

    private static readonly string[] AccountantExpected =
    {
        Permissions.DashboardView, Permissions.DashboardFinancial,
        Permissions.CustomersView,
        Permissions.CustomerComplaintsView,
        Permissions.CustomerVehiclesView,
        Permissions.VehiclesView,
        Permissions.RepairOrdersView,
        Permissions.RepairOrderAmendmentsView,
        Permissions.ServicesView,
        Permissions.InvoicesView, Permissions.InvoicesCreate, Permissions.InvoicesExport,
        Permissions.RepairOrderPaymentsView, Permissions.RepairOrderPaymentsRecord,
        Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
        Permissions.SuppliersView,
        Permissions.PartsPurchasesView,
        Permissions.StockMovementsView,
        Permissions.PaymentMethodsView,
        Permissions.EmployeesView, Permissions.CompensationView,
        Permissions.PayrollView, Permissions.PayrollManage, Permissions.PayrollExport,
        Permissions.EmployeePaymentsView, Permissions.EmployeePaymentsManage,
        Permissions.ReportsView, Permissions.ReportsExport,
        Permissions.SettingsDisplay,
    };

    public static IEnumerable<object[]> RoleMatrix()
    {
        yield return new object[] { "Admin", Permissions.All };
        yield return new object[]
        {
            "Manager",
            Permissions.All.Where(p => !ManagerExcluded.Contains(p)).ToArray(),
        };
        yield return new object[] { "Receptionist", ReceptionistExpected };
        yield return new object[] { "Mechanic", MechanicExpected };
        yield return new object[] { "Accountant", AccountantExpected };
        yield return new object[] { "Pending", Array.Empty<string>() };
    }

    [Theory]
    [MemberData(nameof(RoleMatrix))]
    public void Role_map_matches_authorization_matrix(string role, string[] expected)
    {
        var actual = RolePermissions.GetPermissions(role);
        Assert.Equal(
            expected.OrderBy(p => p, StringComparer.OrdinalIgnoreCase),
            actual.OrderBy(p => p, StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void Every_database_role_has_a_mapping()
    {
        var roleNames = Enum.GetNames<RoleEnum>();
        Assert.Equal(6, roleNames.Length);
        foreach (var role in roleNames)
        {
            Assert.True(RolePermissions.IsKnownRole(role), $"Missing permission mapping for {role}");
        }
        Assert.False(RolePermissions.IsKnownRole("UnknownRole"));
        Assert.False(RolePermissions.IsKnownRole(null));
    }

    [Fact]
    public void Every_granted_permission_exists_in_central_definitions()
    {
        var all = new HashSet<string>(Permissions.All, StringComparer.OrdinalIgnoreCase);
        foreach (var role in Enum.GetNames<RoleEnum>())
        {
            foreach (var permission in RolePermissions.GetPermissions(role))
            {
                Assert.Contains(permission, all);
            }
        }
    }

    [Fact]
    public void Manager_and_admin_have_full_operational_and_financial_access()
    {
        string[] fullOperationalFinancial =
        {
            Permissions.CustomersManage, Permissions.CustomersExport,
            Permissions.VehiclesManage, Permissions.AppointmentsManage,
            Permissions.VehicleCheckInsManage, Permissions.InspectionsManage, Permissions.InspectionsStatus,
            Permissions.RepairOrdersCreate, Permissions.RepairOrdersUpdate, Permissions.RepairOrdersStatus, Permissions.RepairOrdersAssign,
            Permissions.WorkSessionsManage, Permissions.ExtraHoursCreate, Permissions.ExtraHoursReview,
            Permissions.InvoicesCreate, Permissions.InvoicesExport, Permissions.RepairOrderPaymentsRecord,
            Permissions.PartsPurchasesManage, Permissions.PaymentMethodsManage,
            Permissions.EmployeesManage, Permissions.PayrollManage, Permissions.EmployeePaymentsManage,
            Permissions.ReportsView, Permissions.ReportsExport,
        };

        foreach (var role in new[] { "Admin", "Manager" })
        {
            foreach (var permission in fullOperationalFinancial)
            {
                Assert.True(RolePermissions.HasPermission(role, permission), $"{role} should have {permission}");
            }
        }
    }

    [Theory]
    [InlineData("Admin", Permissions.SettingsManage, true)]
    [InlineData("Manager", Permissions.SettingsManage, false)]
    [InlineData("Manager", Permissions.SettingsView, true)]
    [InlineData("Manager", Permissions.UsersView, true)]
    [InlineData("Manager", Permissions.UsersManage, false)]
    [InlineData("Manager", Permissions.RolesView, true)]
    [InlineData("Manager", Permissions.RolesManage, false)]
    [InlineData("Receptionist", Permissions.SettingsView, false)]
    [InlineData("Mechanic", Permissions.SettingsView, false)]
    [InlineData("Accountant", Permissions.SettingsView, false)]
    [InlineData("Pending", Permissions.SettingsDisplay, false)]
    [InlineData("Pending", Permissions.DashboardView, false)]
    public void Settings_and_user_management_limits(string role, string permission, bool expected)
    {
        Assert.Equal(expected, RolePermissions.HasPermission(role, permission));
    }

    [Fact]
    public void Receptionist_receives_limited_workflow_and_payment_actions()
    {
        Assert.True(RolePermissions.HasPermission("Receptionist", Permissions.InvoicesView));
        Assert.True(RolePermissions.HasPermission("Receptionist", Permissions.InvoicesCreate));
        Assert.False(RolePermissions.HasPermission("Receptionist", Permissions.InvoicesExport));
        Assert.True(RolePermissions.HasPermission("Receptionist", Permissions.RepairOrderPaymentsView));
        Assert.True(RolePermissions.HasPermission("Receptionist", Permissions.RepairOrderPaymentsRecord));
        Assert.False(RolePermissions.HasPermission("Receptionist", Permissions.SuppliersView));
        Assert.False(RolePermissions.HasPermission("Receptionist", Permissions.PartsPurchasesView));
        Assert.False(RolePermissions.HasPermission("Receptionist", Permissions.EmployeesView));
        Assert.False(RolePermissions.HasPermission("Receptionist", Permissions.PayrollView));
        Assert.False(RolePermissions.HasPermission("Receptionist", Permissions.SettingsManage));
    }

    [Fact]
    public void Accountant_receives_read_only_operational_and_full_financial_actions()
    {
        foreach (var permission in new[]
                 {
                     Permissions.InvoicesView, Permissions.InvoicesCreate, Permissions.InvoicesExport,
                     Permissions.RepairOrderPaymentsView, Permissions.RepairOrderPaymentsRecord,
                     Permissions.PayrollView, Permissions.PayrollManage, Permissions.PayrollExport,
                     Permissions.EmployeePaymentsView, Permissions.EmployeePaymentsManage,
                     Permissions.ReportsView, Permissions.ReportsExport,
                     Permissions.SuppliersView, Permissions.PartsPurchasesView, Permissions.StockMovementsView,
                     Permissions.PaymentMethodsView, Permissions.EmployeesView, Permissions.CompensationView,
                 })
        {
            Assert.True(RolePermissions.HasPermission("Accountant", permission), $"Accountant should have {permission}");
        }

        foreach (var permission in new[]
                 {
                     Permissions.SuppliersManage, Permissions.SuppliersExport,
                     Permissions.PartsPurchasesManage, Permissions.PartsPurchasesExport,
                     Permissions.StockMovementsExport, Permissions.StockReservationsView,
                     Permissions.InspectionsView, Permissions.AppointmentsView,
                     Permissions.VehicleCheckInsView, Permissions.RepairOrdersCreate,
                     Permissions.RepairOrdersUpdate, Permissions.RepairOrdersStatus,
                     Permissions.CustomersManage, Permissions.EmployeesManage,
                     Permissions.SettingsView, Permissions.SettingsManage,
                 })
        {
            Assert.False(RolePermissions.HasPermission("Accountant", permission), $"Accountant should not have {permission}");
        }
    }

    [Fact]
    public void Mechanic_receives_own_scoped_actions_only()
    {
        foreach (var permission in new[]
                 {
                     Permissions.InspectionsView, Permissions.InspectionsManage, Permissions.InspectionsStatus,
                     Permissions.ExtraHoursView, Permissions.ExtraHoursCreate,
                     Permissions.WorkSessionsView, Permissions.WorkSessionsManage,
                     Permissions.CustomersView, Permissions.PayrollView,
                     Permissions.EmployeesView, Permissions.CompensationView, Permissions.EmployeePaymentsView,
                     Permissions.StockReservationsView,
                 })
        {
            Assert.True(RolePermissions.HasPermission("Mechanic", permission), $"Mechanic should have {permission}");
        }

        foreach (var permission in new[]
                 {
                     Permissions.InspectionsExport, Permissions.ExtraHoursReview,
                     Permissions.RepairOrdersCreate, Permissions.RepairOrdersUpdate,
                     Permissions.RepairOrdersStatus, Permissions.RepairOrdersAssign,
                     Permissions.InvoicesView, Permissions.RepairOrderPaymentsView,
                     Permissions.PayrollManage, Permissions.PayrollExport,
                     Permissions.EmployeesManage, Permissions.EmployeesExport,
                     Permissions.SettingsView, Permissions.SettingsManage,
                     Permissions.AppointmentsManage, Permissions.VehicleCheckInsManage,
                 })
        {
            Assert.False(RolePermissions.HasPermission("Mechanic", permission), $"Mechanic should not have {permission}");
        }
    }

    [Fact]
    public void Handler_uses_claims_first_and_falls_back_to_role_map()
    {
        var handler = new PermissionAuthorizationHandler();

        static ClaimsPrincipal Principal(string role, params string[] permissions)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, "tester"),
                new(ClaimTypes.Role, role),
            };
            claims.AddRange(permissions.Select(p => new Claim("permission", p)));
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }

        Assert.True(RequirementSucceeds(handler, Principal("Admin"), Permissions.CustomersManage));
        Assert.False(RequirementSucceeds(handler, Principal("Pending"), Permissions.CustomersManage));
        // Permission claims are authoritative when present.
        Assert.False(RequirementSucceeds(handler, Principal("Admin", Permissions.CustomersView), Permissions.CustomersManage));
        Assert.True(RequirementSucceeds(handler, Principal("Pending", Permissions.CustomersManage), Permissions.CustomersManage));
        // Legacy tokens without permission claims fall back to the role map.
        Assert.True(RequirementSucceeds(handler, Principal("Receptionist"), Permissions.CustomersManage));
        Assert.False(RequirementSucceeds(handler, Principal("Receptionist"), Permissions.SettingsManage));

        // Unauthenticated principals never satisfy a requirement.
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
        Assert.False(RequirementSucceeds(handler, anonymous, Permissions.CustomersView));
    }

    private static bool RequirementSucceeds(
        PermissionAuthorizationHandler handler,
        ClaimsPrincipal principal,
        string permission)
    {
        var requirement = new PermissionRequirement(permission);
        var context = new AuthorizationHandlerContext(new[] { requirement }, principal, null);
        handler.HandleAsync(context).GetAwaiter().GetResult();
        return context.HasSucceeded;
    }

    [Fact]
    public async Task Forbidden_middleware_converts_own_scope_exception_to_json_403()
    {
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = new ForbiddenAccessMiddleware(_ => throw new ForbiddenAccessException());

        await middleware.InvokeAsync(context);

        Assert.Equal(403, context.Response.StatusCode);
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        var body = await reader.ReadToEndAsync();
        Assert.Contains("do not have access to this resource", body, StringComparison.OrdinalIgnoreCase);
    }
}
