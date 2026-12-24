using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using PresentationLayer.Controllers;
using System.Reflection;
using Xunit;

namespace Motora.Authorization.Tests;

public sealed class EndpointAuthorizationTests
{
    private static readonly Dictionary<string, string> ExpectedPolicies = new()
    {
        // Appointments
        ["Appointments.GetAll"] = Permissions.AppointmentsView,
        ["Appointments.ExportAllCsv"] = Permissions.AppointmentsExport,
        ["Appointments.Count"] = Permissions.AppointmentsView,
        ["Appointments.Search"] = Permissions.AppointmentsView,
        ["Appointments.Create"] = Permissions.AppointmentsManage,
        ["Appointments.Update"] = Permissions.AppointmentsManage,

        // Customer complaints
        ["CustomerComplaints.ExportAllCsv"] = Permissions.CustomerComplaintsExport,
        ["CustomerComplaints.Create"] = Permissions.CustomerComplaintsManage,
        ["CustomerComplaints.Get"] = Permissions.CustomerComplaintsView,
        ["CustomerComplaints.GetPaged"] = Permissions.CustomerComplaintsView,
        ["CustomerComplaints.Search"] = Permissions.CustomerComplaintsView,
        ["CustomerComplaints.Count"] = Permissions.CustomerComplaintsView,
        ["CustomerComplaints.Update"] = Permissions.CustomerComplaintsManage,
        ["CustomerComplaints.Inactivate"] = Permissions.CustomerComplaintsManage,
        ["CustomerComplaints.Activate"] = Permissions.CustomerComplaintsManage,

        // Customers
        ["Customers.GetAll"] = Permissions.CustomersView,
        ["Customers.Search"] = Permissions.CustomersView,
        ["Customers.GetCounts"] = Permissions.CustomersView,
        ["Customers.GetById"] = Permissions.CustomersView,
        ["Customers.Create"] = Permissions.CustomersManage,
        ["Customers.Update"] = Permissions.CustomersManage,
        ["Customers.ExportAllCsv"] = Permissions.CustomersExport,

        // Customer vehicles
        ["CustomerVehicles.Create"] = Permissions.CustomerVehiclesManage,
        ["CustomerVehicles.CreateVehicleAndLink"] = Permissions.CustomerVehiclesManage,
        ["CustomerVehicles.GetByCustomer"] = Permissions.CustomerVehiclesView,

        // Dashboard
        ["Dashboard.Summary"] = Permissions.DashboardView,
        ["Dashboard.ChartsActivity"] = Permissions.DashboardView,

        // Employee payments
        ["EmployeePayments.CreatePayment"] = Permissions.EmployeePaymentsManage,

        // Employees
        ["Employees.GetEmployees"] = Permissions.EmployeesView,
        ["Employees.ExportAllCsv"] = Permissions.EmployeesExport,
        ["Employees.GetById"] = Permissions.EmployeesView,
        ["Employees.Create"] = Permissions.EmployeesManage,
        ["Employees.Update"] = Permissions.EmployeesManage,
        ["Employees.Activate"] = Permissions.EmployeesManage,
        ["Employees.Deactivate"] = Permissions.EmployeesManage,

        // General settings
        ["GeneralSettings.GetGeneralSettings"] = Permissions.SettingsView,
        ["GeneralSettings.CreateOrUpdate"] = Permissions.SettingsManage,
        ["GeneralSettings.GetDisplaySettings"] = Permissions.SettingsDisplay,

        // Inspection items
        ["InspectionItems.GetAll"] = Permissions.InspectionItemsView,
        ["InspectionItems.ExportAllCsv"] = Permissions.InspectionItemsExport,
        ["InspectionItems.Search"] = Permissions.InspectionItemsView,
        ["InspectionItems.GetById"] = Permissions.InspectionItemsView,
        ["InspectionItems.Create"] = Permissions.InspectionItemsManage,
        ["InspectionItems.Update"] = Permissions.InspectionItemsManage,
        ["InspectionItems.Activate"] = Permissions.InspectionItemsManage,
        ["InspectionItems.Deactivate"] = Permissions.InspectionItemsManage,

        // Part brands
        ["PartBrands.GetAll"] = Permissions.PartBrandsView,
        ["PartBrands.ExportCsv"] = Permissions.PartBrandsExport,
        ["PartBrands.GetById"] = Permissions.PartBrandsView,
        ["PartBrands.Create"] = Permissions.PartBrandsManage,
        ["PartBrands.Update"] = Permissions.PartBrandsManage,
        ["PartBrands.Delete"] = Permissions.PartBrandsManage,
        ["PartBrands.Restore"] = Permissions.PartBrandsManage,

        // Part categories
        ["PartCategories.GetAll"] = Permissions.PartCategoriesView,
        ["PartCategories.ExportAllCsv"] = Permissions.PartCategoriesExport,
        ["PartCategories.GetById"] = Permissions.PartCategoriesView,
        ["PartCategories.Create"] = Permissions.PartCategoriesManage,
        ["PartCategories.Update"] = Permissions.PartCategoriesManage,
        ["PartCategories.Delete"] = Permissions.PartCategoriesManage,
        ["PartCategories.Restore"] = Permissions.PartCategoriesManage,

        // Parts
        ["Parts.GetAll"] = Permissions.PartsView,
        ["Parts.ExportAllCsv"] = Permissions.PartsExport,

        // Parts purchases
        ["PartsPurchases.GetAll"] = Permissions.PartsPurchasesView,
        ["PartsPurchases.ExportAllCsv"] = Permissions.PartsPurchasesExport,
        ["PartsPurchases.Search"] = Permissions.PartsPurchasesView,
        ["PartsPurchases.Statistics"] = Permissions.PartsPurchasesView,
        ["PartsPurchases.GetItems"] = Permissions.PartsPurchasesView,
        ["PartsPurchases.GetById"] = Permissions.PartsPurchasesView,
        ["PartsPurchases.Receive"] = Permissions.PartsPurchasesManage,
        ["PartsPurchases.Cancel"] = Permissions.PartsPurchasesManage,
        ["PartsPurchases.Update"] = Permissions.PartsPurchasesManage,
        ["PartsPurchases.Create"] = Permissions.PartsPurchasesManage,

        // Payment methods
        ["PaymentMethods.GetAll"] = Permissions.PaymentMethodsView,
        ["PaymentMethods.GetActive"] = Permissions.PaymentMethodsView,
        ["PaymentMethods.ExportAllCsv"] = Permissions.PaymentMethodsView,
        ["PaymentMethods.GetStatistics"] = Permissions.PaymentMethodsView,
        ["PaymentMethods.GetById"] = Permissions.PaymentMethodsView,
        ["PaymentMethods.Create"] = Permissions.PaymentMethodsManage,
        ["PaymentMethods.Update"] = Permissions.PaymentMethodsManage,
        ["PaymentMethods.UpdateStatus"] = Permissions.PaymentMethodsManage,

        // Payroll details
        ["PayrollDetails.CreatePayrollDetails"] = Permissions.PayrollManage,
        ["PayrollDetails.GetPayrollDetails"] = Permissions.PayrollView,
        ["PayrollDetails.ExportAllCsv"] = Permissions.PayrollExport,
        ["PayrollDetails.GetStatistics"] = Permissions.PayrollView,

        // Payrolls
        ["Payrolls.CreatePayroll"] = Permissions.PayrollManage,

        // Repair order amendment additional hours
        ["RepairOrderAmendmentAdditionalHours.Create"] = Permissions.ExtraHoursCreate,
        ["RepairOrderAmendmentAdditionalHours.Review"] = Permissions.ExtraHoursReview,
        ["RepairOrderAmendmentAdditionalHours.GetRequests"] = Permissions.ExtraHoursView,
        ["RepairOrderAmendmentAdditionalHours.Statistics"] = Permissions.ExtraHoursView,
        ["RepairOrderAmendmentAdditionalHours.Get"] = Permissions.ExtraHoursView,

        // Repair order amendment work sessions
        ["RepairOrderAmendmentWorkSessions.Toggle"] = Permissions.WorkSessionsManage,
        ["RepairOrderAmendmentWorkSessions.Get"] = Permissions.WorkSessionsView,

        // Repair order amendments
        ["RepairOrderAmendments.GetById"] = Permissions.RepairOrderAmendmentsView,
        ["RepairOrderAmendments.GetByRepairOrder"] = Permissions.RepairOrderAmendmentsView,
        ["RepairOrderAmendments.Create"] = Permissions.RepairOrderAmendmentsManage,
        ["RepairOrderAmendments.Update"] = Permissions.RepairOrderAmendmentsManage,
        ["RepairOrderAmendments.ChangeStatus"] = Permissions.RepairOrderAmendmentsStatus,
        ["RepairOrderAmendments.CreateAssignments"] = Permissions.RepairOrderAmendmentsAssign,
        ["RepairOrderAmendments.GetAssignment"] = Permissions.RepairOrderAmendmentsView,

        // Repair order employee earning
        ["RepairOrderEmployeeEarning.CalculateEarnings"] = Permissions.PayrollManage,

        // Repair order invoices
        ["RepairOrderInvoice.Create"] = Permissions.InvoicesCreate,
        ["RepairOrderInvoice.Get"] = Permissions.InvoicesView,
        ["RepairOrderInvoice.GetByRepairOrder"] = Permissions.InvoicesView,
        ["RepairOrderInvoice.GetCompletedInvoices"] = Permissions.InvoicesView,
        ["RepairOrderInvoice.ExportAllCsv"] = Permissions.InvoicesExport,
        ["RepairOrderInvoice.GetCompletedInvoicesStatistics"] = Permissions.InvoicesView,

        // Repair order payments
        ["RepairOrderPayment.RecordPayment"] = Permissions.RepairOrderPaymentsRecord,
        ["RepairOrderPayment.GetCustomerPayments"] = Permissions.RepairOrderPaymentsView,

        // Repair orders
        ["RepairOrders.GetPaged"] = Permissions.RepairOrdersView,
        ["RepairOrders.GetByCustomer"] = Permissions.RepairOrdersView,
        ["RepairOrders.Search"] = Permissions.RepairOrdersView,
        ["RepairOrders.GetRepairOrdersStatistics"] = Permissions.RepairOrdersView,
        ["RepairOrders.ExportAllCsv"] = Permissions.RepairOrdersExport,
        ["RepairOrders.Create"] = Permissions.RepairOrdersCreate,
        ["RepairOrders.Update"] = Permissions.RepairOrdersUpdate,
        ["RepairOrders.ChangeStatusAndAssignEmployees"] = Permissions.RepairOrdersStatus,
        ["RepairOrders.GetRepairOrderServices"] = Permissions.RepairOrdersView,
        ["RepairOrders.GetRepairOrderServicesEmployeeWorkStatus"] = Permissions.RepairOrdersView,

        // Repair order service employee additional hours
        ["RepairOrderServiceEmployeeAdditionalHours.Create"] = Permissions.ExtraHoursCreate,
        ["RepairOrderServiceEmployeeAdditionalHours.ReviewAdditionalHoursRequest"] = Permissions.ExtraHoursReview,
        ["RepairOrderServiceEmployeeAdditionalHours.GetRequests"] = Permissions.ExtraHoursView,
        ["RepairOrderServiceEmployeeAdditionalHours.Statistics"] = Permissions.ExtraHoursView,

        // Repair order service employee work sessions
        ["RepairOrderServiceEmployeeWorkSessions.Toggle"] = Permissions.WorkSessionsManage,

        // Roles
        ["Roles.GetAll"] = Permissions.RolesView,

        // Services
        ["Services.GetAll"] = Permissions.ServicesView,
        ["Services.ExportAllCsv"] = Permissions.ServicesExport,
        ["Services.Search"] = Permissions.ServicesView,
        ["Services.GetStatistics"] = Permissions.ServicesView,
        ["Services.GetById"] = Permissions.ServicesView,
        ["Services.Create"] = Permissions.ServicesManage,
        ["Services.Update"] = Permissions.ServicesManage,
        ["Services.Activate"] = Permissions.ServicesManage,
        ["Services.Deactivate"] = Permissions.ServicesManage,

        // Stock movements
        ["StockMovements.GetAll"] = Permissions.StockMovementsView,
        ["StockMovements.ExportAllCsv"] = Permissions.StockMovementsExport,
        ["StockMovements.Search"] = Permissions.StockMovementsView,
        ["StockMovements.Statistics"] = Permissions.StockMovementsView,
        ["StockMovements.GetById"] = Permissions.StockMovementsView,

        // Supplier parts
        ["SupplierParts.GetAll"] = Permissions.SupplierPartsView,
        ["SupplierParts.ExportAllCsv"] = Permissions.SupplierPartsExport,
        ["SupplierParts.Search"] = Permissions.SupplierPartsView,
        ["SupplierParts.SearchAvailableParts"] = Permissions.SupplierPartsView,
        ["SupplierParts.CreatePartAndLink"] = Permissions.SupplierPartsManage,
        ["SupplierParts.LinkExistingPart"] = Permissions.SupplierPartsManage,
        ["SupplierParts.GetById"] = Permissions.SupplierPartsView,
        ["SupplierParts.Update"] = Permissions.SupplierPartsManage,
        ["SupplierParts.Deactivate"] = Permissions.SupplierPartsManage,
        ["SupplierParts.Reactivate"] = Permissions.SupplierPartsManage,

        // Suppliers
        ["Suppliers.GetAll"] = Permissions.SuppliersView,
        ["Suppliers.Count"] = Permissions.SuppliersView,
        ["Suppliers.ExportAllCsv"] = Permissions.SuppliersExport,
        ["Suppliers.GetById"] = Permissions.SuppliersView,
        ["Suppliers.Create"] = Permissions.SuppliersManage,
        ["Suppliers.Update"] = Permissions.SuppliersManage,
        ["Suppliers.Activate"] = Permissions.SuppliersManage,
        ["Suppliers.Deactivate"] = Permissions.SuppliersManage,

        // Users (GetUsers requires UsersView; profile endpoints are self-service authenticated-only)
        ["Users.GetUsers"] = Permissions.UsersView,

        // Vehicle check-ins
        ["VehicleCheckIns.GetStats"] = Permissions.VehicleCheckInsView,
        ["VehicleCheckIns.GetUsedAppointmentIds"] = Permissions.VehicleCheckInsView,
        ["VehicleCheckIns.ExportCsv"] = Permissions.VehicleCheckInsExport,
        ["VehicleCheckIns.GetAll"] = Permissions.VehicleCheckInsView,
        ["VehicleCheckIns.Search"] = Permissions.VehicleCheckInsView,
        ["VehicleCheckIns.GetById"] = Permissions.VehicleCheckInsView,
        ["VehicleCheckIns.Create"] = Permissions.VehicleCheckInsManage,
        ["VehicleCheckIns.Update"] = Permissions.VehicleCheckInsManage,
        ["VehicleCheckIns.UploadDamageImage"] = Permissions.VehicleCheckInsManage,
        ["VehicleCheckIns.DeleteDamageImage"] = Permissions.VehicleCheckInsManage,

        // Vehicle inspections
        ["VehicleInspections.GetStats"] = Permissions.InspectionsView,
        ["VehicleInspections.Create"] = Permissions.InspectionsManage,
        ["VehicleInspections.GetAll"] = Permissions.InspectionsView,
        ["VehicleInspections.ExportAllCsv"] = Permissions.InspectionsExport,
        ["VehicleInspections.Search"] = Permissions.InspectionsView,
        ["VehicleInspections.GetById"] = Permissions.InspectionsView,
        ["VehicleInspections.Update"] = Permissions.InspectionsManage,
        ["VehicleInspections.Complete"] = Permissions.InspectionsStatus,
        ["VehicleInspections.Cancel"] = Permissions.InspectionsStatus,

        // Vehicle repairs
        ["VehicleRepair.CompleteVehicleRepair"] = Permissions.VehicleRepairsManage,
        ["VehicleRepair.FinalizeEmployeeCompensation"] = Permissions.VehicleRepairsManage,

        // Vehicles
        ["Vehicles.Search"] = Permissions.VehiclesView,
        ["Vehicles.GetActiveCount"] = Permissions.VehiclesView,
        ["Vehicles.GetLookups"] = Permissions.VehiclesView,
        ["Vehicles.GetTypes"] = Permissions.VehiclesView,
        ["Vehicles.GetFuelTypes"] = Permissions.VehiclesView,
        ["Vehicles.Update"] = Permissions.VehiclesManage,
        ["Vehicles.GetPaged"] = Permissions.VehiclesView,
        ["Vehicles.GetTableCounts"] = Permissions.VehiclesView,
        ["Vehicles.GetOwners"] = Permissions.VehiclesView,
        ["Vehicles.Deactivate"] = Permissions.VehiclesManage,
        ["Vehicles.Activate"] = Permissions.VehiclesManage,
        ["Vehicles.GetDetails"] = Permissions.VehiclesView,
        ["Vehicles.GetStatistics"] = Permissions.VehiclesView,
        ["Vehicles.GetRepairHistory"] = Permissions.VehiclesView,
        ["Vehicles.GetRepairHistoryCount"] = Permissions.VehiclesView,
        ["Vehicles.GetAssociatedCustomers"] = Permissions.VehiclesView,
        ["Vehicles.LinkCustomer"] = Permissions.VehiclesManage,
        ["Vehicles.GetCheckInHistory"] = Permissions.VehiclesView,
        ["Vehicles.GetCheckInHistoryCount"] = Permissions.VehiclesView,
        ["Vehicles.GetActivityFeed"] = Permissions.VehiclesView,
        ["Vehicles.GetActivities"] = Permissions.VehiclesView,
        ["Vehicles.GetCounts"] = Permissions.VehiclesView,
        ["Vehicles.ExportAllCsv"] = Permissions.VehiclesExport,
    };

    private static readonly HashSet<string> AnonymousActions = new()
    {
        "Auth.Register",
        "Auth.Login",
        "Auth.VerifyEmail",
        "Auth.ForgotPassword",
        "Auth.ResetPassword",
        "Auth.ResendVerification",
        "Auth.RefreshToken",
    };

    private static readonly HashSet<string> AuthenticatedOnlyActions = new()
    {
        "Auth.Logout",
        "Users.GetCurrentUser",
        "Users.UpdateProfile",
        "Users.UpdatePassword",
    };

    private static IEnumerable<(Type Controller, MethodInfo Method, string Key)> DiscoverActions()
    {
        var controllers = typeof(Program).Assembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract)
            .OrderBy(t => t.Name);
        foreach (var controller in controllers)
        {
            var controllerName = controller.Name.EndsWith("Controller")
                ? controller.Name[..^"Controller".Length]
                : controller.Name;
            foreach (var method in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                         .Where(m => m.GetCustomAttributes<HttpMethodAttribute>(inherit: true).Any())
                         .OrderBy(m => m.Name))
            {
                yield return (controller, method, $"{controllerName}.{method.Name}");
            }
        }
    }

    [Fact]
    public void Every_action_is_covered_by_the_expected_authorization_mapping()
    {
        var discovered = DiscoverActions().ToList();
        Assert.NotEmpty(discovered);

        var keys = discovered.Select(x => x.Key).ToList();
        Assert.Equal(keys.Count, keys.Distinct().Count());

        var unexpected = keys
            .Where(k => !ExpectedPolicies.ContainsKey(k) &&
                        !AnonymousActions.Contains(k) &&
                        !AuthenticatedOnlyActions.Contains(k))
            .ToList();
        Assert.True(unexpected.Count == 0, $"Unexpected unclassified actions: {string.Join(", ", unexpected)}");

        var missing = ExpectedPolicies.Keys.Concat(AnonymousActions).Concat(AuthenticatedOnlyActions)
            .Except(keys)
            .ToList();
        Assert.True(missing.Count == 0, $"Expected actions not found: {string.Join(", ", missing)}");
    }

    [Fact]
    public void Every_action_enforces_its_expected_policy()
    {
        var validPolicies = new HashSet<string>(Permissions.All, StringComparer.OrdinalIgnoreCase);

        foreach (var (controller, method, key) in DiscoverActions())
        {
            var allowAnonymous = method.GetCustomAttribute<AllowAnonymousAttribute>(inherit: true) is not null;
            var classAuthorize = controller.GetCustomAttribute<AuthorizeAttribute>(inherit: true);
            var methodPolicies = method.GetCustomAttributes<AuthorizeAttribute>(inherit: true)
                .Select(a => a.Policy)
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToArray();

            if (AnonymousActions.Contains(key))
            {
                Assert.True(allowAnonymous, $"{key} must allow anonymous access");
                Assert.Empty(methodPolicies);
                continue;
            }

            Assert.False(allowAnonymous, $"{key} must not allow anonymous access");
            Assert.NotNull(classAuthorize);

            if (AuthenticatedOnlyActions.Contains(key))
            {
                Assert.Empty(methodPolicies);
                continue;
            }

            Assert.True(ExpectedPolicies.TryGetValue(key, out var expected), $"{key} is missing an expected policy");
            Assert.True(validPolicies.Contains(expected!), $"{key} uses unknown policy {expected}");
            Assert.Single(methodPolicies);
            Assert.Equal(expected, methodPolicies[0]);
        }
    }

    [Fact]
    public void No_controller_uses_role_name_authorization()
    {
        var assemblies = new[]
        {
            typeof(Program).Assembly,
            typeof(BusinessLayer.Authorization.Permissions).Assembly,
        };

        foreach (var type in assemblies.SelectMany(a => a.GetTypes()))
        {
            var members = new List<ICustomAttributeProvider> { type };
            members.AddRange(type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly));
            members.AddRange(type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly));

            foreach (var member in members)
            {
                var attributes = member.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                    .Cast<AuthorizeAttribute>();
                foreach (var attribute in attributes)
                {
                    Assert.True(string.IsNullOrWhiteSpace(attribute.Roles),
                        $"{type.FullName} still authorizes by role names: {attribute.Roles}");
                }
            }
        }
    }

    [Fact]
    public void Every_permission_policy_has_a_handler_and_is_granted_to_admin()
    {
        Assert.NotEmpty(Permissions.All);
        foreach (var permission in Permissions.All)
        {
            Assert.True(RolePermissions.HasPermission("Admin", permission), $"Admin missing {permission}");
            Assert.True(RolePermissions.HasPermission("Manager", permission) ||
                        permission is Permissions.SettingsManage or Permissions.UsersManage or Permissions.RolesManage,
                $"Manager missing {permission}");
        }
    }
}
