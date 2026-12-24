namespace BusinessLayer.Authorization;

/// <summary>
/// Centralized permission names. Every protected endpoint maps to exactly one
/// of these permissions via <c>[Authorize(Policy = Permissions.X)]</c>.
/// </summary>
public static class Permissions
{
    // Dashboard
    public const string DashboardView = "dashboard.view";
    public const string DashboardFull = "dashboard.full";
    public const string DashboardReception = "dashboard.reception";
    public const string DashboardOwn = "dashboard.own";
    public const string DashboardFinancial = "dashboard.financial";

    // Customers
    public const string CustomersView = "customers.view";
    public const string CustomersManage = "customers.manage";
    public const string CustomersExport = "customers.export";

    // Customer complaints
    public const string CustomerComplaintsView = "customer-complaints.view";
    public const string CustomerComplaintsManage = "customer-complaints.manage";
    public const string CustomerComplaintsExport = "customer-complaints.export";

    // Customer vehicles (link/create vehicles for a customer)
    public const string CustomerVehiclesView = "customer-vehicles.view";
    public const string CustomerVehiclesManage = "customer-vehicles.manage";

    // Vehicles
    public const string VehiclesView = "vehicles.view";
    public const string VehiclesManage = "vehicles.manage";
    public const string VehiclesExport = "vehicles.export";

    // Appointments
    public const string AppointmentsView = "appointments.view";
    public const string AppointmentsManage = "appointments.manage";
    public const string AppointmentsExport = "appointments.export";

    // Vehicle check-ins
    public const string VehicleCheckInsView = "vehicle-checkins.view";
    public const string VehicleCheckInsManage = "vehicle-checkins.manage";
    public const string VehicleCheckInsExport = "vehicle-checkins.export";

    // Inspections
    public const string InspectionsView = "inspections.view";
    public const string InspectionsManage = "inspections.manage";
    public const string InspectionsStatus = "inspections.status";
    public const string InspectionsExport = "inspections.export";

    // Inspection items (catalog)
    public const string InspectionItemsView = "inspection-items.view";
    public const string InspectionItemsManage = "inspection-items.manage";
    public const string InspectionItemsExport = "inspection-items.export";

    // Repair orders
    public const string RepairOrdersView = "repair-orders.view";
    public const string RepairOrdersCreate = "repair-orders.create";
    public const string RepairOrdersUpdate = "repair-orders.update";
    public const string RepairOrdersStatus = "repair-orders.status";
    public const string RepairOrdersAssign = "repair-orders.assign";
    public const string RepairOrdersExport = "repair-orders.export";

    // Repair order amendments
    public const string RepairOrderAmendmentsView = "repair-order-amendments.view";
    public const string RepairOrderAmendmentsManage = "repair-order-amendments.manage";
    public const string RepairOrderAmendmentsStatus = "repair-order-amendments.status";
    public const string RepairOrderAmendmentsAssign = "repair-order-amendments.assign";

    // Vehicle repairs workflow
    public const string VehicleRepairsManage = "vehicle-repairs.manage";

    // Repair services (catalog)
    public const string ServicesView = "services.view";
    public const string ServicesManage = "services.manage";
    public const string ServicesExport = "services.export";

    // Work sessions
    public const string WorkSessionsView = "work-sessions.view";
    public const string WorkSessionsManage = "work-sessions.manage";

    // Extra hours
    public const string ExtraHoursView = "extra-hours.view";
    public const string ExtraHoursCreate = "extra-hours.create";
    public const string ExtraHoursReview = "extra-hours.review";

    // Invoices
    public const string InvoicesView = "invoices.view";
    public const string InvoicesCreate = "invoices.create";
    public const string InvoicesExport = "invoices.export";

    // Customer payments (repair order payments)
    public const string RepairOrderPaymentsView = "repair-order-payments.view";
    public const string RepairOrderPaymentsRecord = "repair-order-payments.record";

    // Parts & inventory
    public const string PartsView = "parts.view";
    public const string PartsManage = "parts.manage";
    public const string PartsExport = "parts.export";

    public const string PartBrandsView = "part-brands.view";
    public const string PartBrandsManage = "part-brands.manage";
    public const string PartBrandsExport = "part-brands.export";

    public const string PartCategoriesView = "part-categories.view";
    public const string PartCategoriesManage = "part-categories.manage";
    public const string PartCategoriesExport = "part-categories.export";

    public const string SupplierPartsView = "supplier-parts.view";
    public const string SupplierPartsManage = "supplier-parts.manage";
    public const string SupplierPartsExport = "supplier-parts.export";

    public const string SuppliersView = "suppliers.view";
    public const string SuppliersManage = "suppliers.manage";
    public const string SuppliersExport = "suppliers.export";

    public const string PartsPurchasesView = "parts-purchases.view";
    public const string PartsPurchasesManage = "parts-purchases.manage";
    public const string PartsPurchasesExport = "parts-purchases.export";

    public const string StockMovementsView = "stock-movements.view";
    public const string StockMovementsExport = "stock-movements.export";

    public const string StockReservationsView = "stock-reservations.view";

    // Payment methods
    public const string PaymentMethodsView = "payment-methods.view";
    public const string PaymentMethodsManage = "payment-methods.manage";

    // Employees & compensation
    public const string EmployeesView = "employees.view";
    public const string EmployeesManage = "employees.manage";
    public const string EmployeesExport = "employees.export";
    public const string CompensationView = "compensation.view";

    // Payroll
    public const string PayrollView = "payroll.view";
    public const string PayrollManage = "payroll.manage";
    public const string PayrollExport = "payroll.export";

    // Employee payments
    public const string EmployeePaymentsView = "employee-payments.view";
    public const string EmployeePaymentsManage = "employee-payments.manage";

    // Reports (mapped to statistics/export endpoints that report data)
    public const string ReportsView = "reports.view";
    public const string ReportsExport = "reports.export";

    // General settings
    public const string SettingsView = "settings.view";
    public const string SettingsManage = "settings.manage";
    public const string SettingsDisplay = "settings.display";

    // Users & roles
    public const string UsersView = "users.view";
    public const string UsersManage = "users.manage";
    public const string RolesView = "roles.view";
    public const string RolesManage = "roles.manage";

    public static readonly IReadOnlyList<string> All = typeof(Permissions)
        .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
        .Where(f => f.FieldType == typeof(string))
        .Select(f => (string)f.GetValue(null)!)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(p => p, StringComparer.Ordinal)
        .ToArray();
}
