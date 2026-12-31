using Shared.Enums;

namespace BusinessLayer.Authorization;

/// <summary>
/// Centralized mapping of the six database roles to their permissions.
/// This is the single source of truth used when issuing JWT permission claims
/// and as a fallback for tokens issued before permissions were embedded.
/// </summary>
public static class RolePermissions
{
    private static readonly IReadOnlyDictionary<string, HashSet<string>> _map =
        new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            [nameof(RoleEnum.Admin)] = new HashSet<string>(Permissions.All, StringComparer.OrdinalIgnoreCase),

            [nameof(RoleEnum.Manager)] = ManagerPermissions(),

            //[nameof(RoleEnum.Receptionist)] = Set(
            //    Permissions.DashboardView, Permissions.DashboardAppointments,
            //    Permissions.CustomersView, Permissions.CustomersEdit, Permissions.CustomersExport,
            //    Permissions.CustomerComplaintsView, Permissions.CustomerComplaintsEdit, Permissions.CustomerComplaintsExport,
            //    Permissions.CustomerVehiclesView, Permissions.CustomerVehiclesEdit,
            //    Permissions.VehiclesView, Permissions.VehiclesEdit, Permissions.VehiclesExport,
            //    Permissions.AppointmentsView, Permissions.AppointmentsEdit, Permissions.AppointmentsExport,
            //    Permissions.VehicleCheckInsView, Permissions.VehicleCheckInsEdit, Permissions.VehicleCheckInsExport,
            //    Permissions.InspectionsView, Permissions.InspectionItemsView,
            //    Permissions.RepairOrdersView, Permissions.RepairOrdersCreate, Permissions.RepairOrdersUpdate,
            //    Permissions.RepairOrderAmendmentsView, Permissions.RepairOrderAmendmentsEdit, Permissions.RepairOrderAmendmentsStatus, Permissions.RepairOrderAmendmentsAssign,
            //    Permissions.VehicleRepairsProgress,
            //    Permissions.ServicesView,
            //    Permissions.InvoicesView, Permissions.InvoicesCreate,
            //    Permissions.RepairOrderPaymentsView, Permissions.RepairOrderPaymentsRecord,
            //    Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
            //    Permissions.PaymentMethodsView,
            //    Permissions.ReportsView,
            //    Permissions.SettingsView),

            [nameof(RoleEnum.Mechanic)] = Set(
                Permissions.DashboardView, Permissions.DashboardView,
                Permissions.CustomersView,
                Permissions.CustomerComplaintsView,
                Permissions.CustomerVehiclesView,
                Permissions.VehiclesView,
                Permissions.AppointmentsView,
                Permissions.VehicleCheckInsView,
                Permissions.InspectionsView, Permissions.InspectionsEdit, Permissions.InspectionsStatus,
                Permissions.InspectionItemsView,
                Permissions.RepairOrdersView,
                Permissions.RepairOrderAmendmentsView,
                Permissions.ServicesView,
                Permissions.WorkSessionsView, Permissions.WorkSessionsStart, Permissions.WorkSessionsStop, Permissions.WorkSessionsEdit,
                Permissions.ExtraHoursView, Permissions.ExtraHoursCreate,
                Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
                Permissions.StockMovementsView,
                Permissions.StockReservationsView,
                Permissions.EmployeesView, Permissions.CompensationView,
                Permissions.PayrollView,
                Permissions.EmployeePaymentsView,
                Permissions.SettingsView),

            //[nameof(RoleEnum.Accountant)] = Set(
            //    Permissions.DashboardView, Permissions.DashboardRevenue,
            //    Permissions.CustomersView,
            //    Permissions.CustomerComplaintsView,
            //    Permissions.CustomerVehiclesView,
            //    Permissions.VehiclesView,
            //    Permissions.RepairOrdersView,
            //    Permissions.RepairOrderAmendmentsView,
            //    Permissions.ServicesView,
            //    Permissions.InvoicesView, Permissions.InvoicesCreate, Permissions.InvoicesExport,
            //    Permissions.RepairOrderPaymentsView, Permissions.RepairOrderPaymentsRecord,
            //    Permissions.PartsView, Permissions.PartBrandsView, Permissions.PartCategoriesView, Permissions.SupplierPartsView,
            //    Permissions.SuppliersView,
            //    Permissions.PartsPurchasesView,
            //    Permissions.StockMovementsView,
            //    Permissions.PaymentMethodsView,
            //    Permissions.EmployeesView, Permissions.CompensationView,
            //    Permissions.PayrollView, Permissions.PayrollEdit, Permissions.PayrollExport,
            //    Permissions.EmployeePaymentsView, Permissions.EmployeePaymentsEdit,
            //    Permissions.ReportsView, Permissions.ReportsExport,
            //    Permissions.SettingsView),

            [nameof(RoleEnum.Pending)] = Set(),
        };

    public static IReadOnlyDictionary<RoleEnum, string[]> Map =>
        _map.ToDictionary(
            entry => Enum.Parse<RoleEnum>(entry.Key),
            entry => entry.Value.ToArray());

    private static HashSet<string> ManagerPermissions()
    {
        var permissions = new HashSet<string>(Permissions.All, StringComparer.OrdinalIgnoreCase);
        // General Settings: Manager Limited (view only).
        permissions.Remove(Permissions.SettingsWorkshop);
        // User & Role Management: Manager Limited (view only).
        permissions.Remove(Permissions.UsersEdit);
        permissions.Remove(Permissions.UsersAssignRoles);
        return permissions;
    }

    private static HashSet<string> Set(params string[] permissions) =>
        new(permissions, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<string> GetPermissions(string? roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return Array.Empty<string>();

        return _map.TryGetValue(roleName.Trim(), out var permissions)
            ? permissions
            : Array.Empty<string>();
    }

    public static bool HasPermission(string? roleName, string permission)
    {
        if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(permission))
            return false;

        return _map.TryGetValue(roleName.Trim(), out var permissions) &&
               permissions.Contains(permission);
    }

    public static bool IsKnownRole(string? roleName) =>
        !string.IsNullOrWhiteSpace(roleName) && _map.ContainsKey(roleName.Trim());
}
