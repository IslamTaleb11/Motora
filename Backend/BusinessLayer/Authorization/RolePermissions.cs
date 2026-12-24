using Shared.Enums;

namespace BusinessLayer.Authorization;

/// <summary>
/// Centralized mapping of the six database roles to their permissions.
/// This is the single source of truth used when issuing JWT permission claims
/// and as a fallback for tokens issued before permissions were embedded.
/// </summary>
public static class RolePermissions
{
    private static readonly IReadOnlyDictionary<string, HashSet<string>> Map =
        new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            [nameof(RoleEnum.Admin)] = new HashSet<string>(Permissions.All, StringComparer.OrdinalIgnoreCase),

            [nameof(RoleEnum.Manager)] = ManagerPermissions(),

            [nameof(RoleEnum.Receptionist)] = Set(
                Permissions.DashboardView, Permissions.DashboardReception,
                Permissions.CustomersView, Permissions.CustomersManage, Permissions.CustomersExport,
                Permissions.CustomerComplaintsView, Permissions.CustomerComplaintsManage, Permissions.CustomerComplaintsExport,
                Permissions.CustomerVehiclesView, Permissions.CustomerVehiclesManage,
                Permissions.VehiclesView, Permissions.VehiclesManage, Permissions.VehiclesExport,
                Permissions.AppointmentsView, Permissions.AppointmentsManage, Permissions.AppointmentsExport,
                Permissions.VehicleCheckInsView, Permissions.VehicleCheckInsManage, Permissions.VehicleCheckInsExport,
                Permissions.InspectionsView, Permissions.InspectionItemsView,
                Permissions.RepairOrdersView, Permissions.RepairOrdersCreate, Permissions.RepairOrdersUpdate, Permissions.RepairOrdersStatus,
                Permissions.RepairOrderAmendmentsView, Permissions.RepairOrderAmendmentsManage, Permissions.RepairOrderAmendmentsStatus, Permissions.RepairOrderAmendmentsAssign,
                Permissions.VehicleRepairsManage,
                Permissions.ServicesView,
                Permissions.InvoicesView, Permissions.InvoicesCreate,
                Permissions.RepairOrderPaymentsView, Permissions.RepairOrderPaymentsRecord,
                Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
                Permissions.PaymentMethodsView,
                Permissions.ReportsView,
                Permissions.SettingsDisplay),

            [nameof(RoleEnum.Mechanic)] = Set(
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
                Permissions.SettingsDisplay),

            [nameof(RoleEnum.Accountant)] = Set(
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
                Permissions.SettingsDisplay),

            [nameof(RoleEnum.Pending)] = Set(),
        };

    private static HashSet<string> ManagerPermissions()
    {
        var permissions = new HashSet<string>(Permissions.All, StringComparer.OrdinalIgnoreCase);
        // General Settings: Manager Limited (view only).
        permissions.Remove(Permissions.SettingsManage);
        // User & Role Management: Manager Limited (view only).
        permissions.Remove(Permissions.UsersManage);
        permissions.Remove(Permissions.RolesManage);
        return permissions;
    }

    private static HashSet<string> Set(params string[] permissions) =>
        new(permissions, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<string> GetPermissions(string? roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return Array.Empty<string>();

        return Map.TryGetValue(roleName.Trim(), out var permissions)
            ? permissions
            : Array.Empty<string>();
    }

    public static bool HasPermission(string? roleName, string permission)
    {
        if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(permission))
            return false;

        return Map.TryGetValue(roleName.Trim(), out var permissions) &&
               permissions.Contains(permission);
    }

    public static bool IsKnownRole(string? roleName) =>
        !string.IsNullOrWhiteSpace(roleName) && Map.ContainsKey(roleName.Trim());
}
