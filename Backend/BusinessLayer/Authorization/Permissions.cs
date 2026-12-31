namespace BusinessLayer.Authorization;

public static class Permissions
{
    public const string DashboardView = "Dashboard.ViewOperationalStatistics";
    public const string DashboardAppointments = "Dashboard.ViewAppointments";
    public const string DashboardVehicleStatuses = "Dashboard.ViewVehicleStatuses";
    public const string DashboardRevenue = "Dashboard.ViewRevenue";
    public const string DashboardExpenses = "Dashboard.ViewExpenses";
    public const string DashboardProfit = "Dashboard.ViewProfit";
    public const string DashboardPayrollStatistics = "Dashboard.ViewPayrollStatistics";
    public const string DashboardInventoryValuation = "Dashboard.ViewInventoryValuation";
    public const string DashboardMechanicPerformance = "Dashboard.ViewMechanicPerformance";

    public const string UsersView = "UsersRoles.ViewUsers";
    public const string UsersCreate = "UsersRoles.CreateUsers";
    public const string UsersEdit = "UsersRoles.EditUsers";
    public const string UsersDelete = "UsersRoles.DeleteUsers";
    public const string UsersAssignRoles = "UsersRoles.AssignRoles";

    public const string EmployeesView = "Employees.ViewEmployees";
    public const string EmployeesCreate = "Employees.CreateEmployees";
    public const string EmployeesEdit = "Employees.EditEmployees";
    public const string EmployeesDelete = "Employees.DeleteEmployees";
    public const string EmployeesOwnProfile = "Employees.ViewOwnProfile";
    public const string EmployeesExport = "Employees.ExportEmployees";

    public const string CustomersView = "Customers.ViewCustomers";
    public const string CustomersCreate = "Customers.CreateCustomers";
    public const string CustomersEdit = "Customers.EditCustomers";
    public const string CustomersDelete = "Customers.DeleteCustomers";
    public const string CustomersExport = "Customers.ExportCustomers";

    public const string CustomerComplaintsView = "CustomerComplaints.ViewComplaints";
    public const string CustomerComplaintsCreate = "CustomerComplaints.CreateComplaints";
    public const string CustomerComplaintsEdit = "CustomerComplaints.EditComplaints";
    public const string CustomerComplaintsDelete = "CustomerComplaints.DeleteComplaints";
    public const string CustomerComplaintsExport = "CustomerComplaints.ExportComplaints";

    public const string CustomerVehiclesView = "CustomerVehicles.ViewCustomerVehicles";
    public const string CustomerVehiclesCreate = "CustomerVehicles.CreateCustomerVehicles";
    public const string CustomerVehiclesEdit = "CustomerVehicles.EditCustomerVehicles";

    public const string VehiclesView = "Vehicles.ViewVehicles";
    public const string VehiclesCreate = "Vehicles.CreateVehicles";
    public const string VehiclesEdit = "Vehicles.EditVehicles";
    public const string VehiclesDelete = "Vehicles.DeleteVehicles";
    public const string VehiclesExport = "Vehicles.ExportVehicles";

    public const string AppointmentsView = "Appointments.ViewAppointments";
    public const string AppointmentsCreate = "Appointments.CreateAppointments";
    public const string AppointmentsEdit = "Appointments.EditAppointments";
    public const string AppointmentsCancel = "Appointments.CancelAppointments";
    public const string AppointmentsDelete = "Appointments.DeleteAppointments";
    public const string AppointmentsExport = "Appointments.ExportAppointments";

    public const string VehicleCheckInsView = "VehicleCheckIns.ViewCheckIns";
    public const string VehicleCheckInsCreate = "VehicleCheckIns.CreateCheckIns";
    public const string VehicleCheckInsEdit = "VehicleCheckIns.EditCheckIns";
    public const string VehicleCheckInsCancel = "VehicleCheckIns.CancelCheckIns";
    public const string VehicleCheckInsDelete = "VehicleCheckIns.DeleteCheckIns";
    public const string VehicleCheckInsExport = "VehicleCheckIns.ExportCheckIns";

    public const string InspectionsView = "Inspections.ViewInspections";
    public const string InspectionsCreate = "Inspections.CreateInspections";
    public const string InspectionsEdit = "Inspections.EditInspections";
    public const string InspectionsComplete = "Inspections.CompleteInspections";
    public const string InspectionsDelete = "Inspections.DeleteInspections";
    public const string InspectionsExport = "Inspections.ExportInspections";
    public const string InspectionsStatus = "Inspections.UpdateInspectionStatus";

    public const string InspectionItemsView = "InspectionItems.ViewInspectionItems";
    public const string InspectionItemsCreate = "InspectionItems.CreateInspectionItems";
    public const string InspectionItemsEdit = "InspectionItems.EditInspectionItems";
    public const string InspectionItemsDelete = "InspectionItems.DeleteInspectionItems";
    public const string InspectionItemsExport = "InspectionItems.ExportInspectionItems";

    public const string RepairOrdersView = "RepairOrders.ViewRepairOrders";
    public const string RepairOrdersCreate = "RepairOrders.CreateRepairOrders";
    public const string RepairOrdersEditCustomerDetails = "RepairOrders.EditCustomerDetails";
    public const string RepairOrdersEditRepairDescription = "RepairOrders.EditRepairDescription";
    public const string RepairOrdersManageRepairServices = "RepairOrders.ManageRepairServices";
    //public const string RepairOrdersEditLaborEstimates = "RepairOrders.EditLaborEstimates";
    //public const string RepairOrdersAssignMechanics = "RepairOrders.AssignMechanics";
    //public const string RepairOrdersInternalApproval = "RepairOrders.InternalApproval";
    public const string RepairOrdersRecordCustomerDecision = "RepairOrders.RecordCustomerDecision";
    //public const string RepairOrdersRequestCancellation = "RepairOrders.RequestCancellation";
    //public const string RepairOrdersCancel = "RepairOrders.CancelRepairOrder";
    //public const string RepairOrdersComplete = "RepairOrders.CompleteRepairOrder";
    //public const string RepairOrdersDelete = "RepairOrders.DeleteRepairOrder";
    public const string RepairOrdersHistory = "RepairOrders.ViewRepairHistory";
    public const string RepairOrdersExport = "RepairOrders.ExportRepairOrders";
    public const string RepairOrdersUpdate = "RepairOrders.UpdateRepairOrder";
    //public const string RepairOrdersStatus = "RepairOrders.UpdateRepairOrderStatus";
    //public const string RepairOrdersAssign = "RepairOrders.AssignRepairOrder";
    public const string RepairOrdersChangeStatusAndAssignEmployees = "RepairOrders.ChangeStatusAndAssignEmployees";

    public const string RepairOrderAmendmentsView = "RepairOrderAmendments.ViewAmendments";
    public const string RepairOrderAmendmentsCreate = "RepairOrderAmendments.CreateAmendment";
    public const string RepairOrderAmendmentsEdit = "RepairOrderAmendments.UpdateAmendment";
    public const string RepairOrderAmendmentsStatus = "RepairOrderAmendments.UpdateAmendmentStatus";
    public const string RepairOrderAmendmentsAssign = "RepairOrderAmendments.AssignAmendment";

    public const string VehicleRepairsView = "VehicleRepairs.ViewVehicleRepairs";
    public const string VehicleRepairsStart = "VehicleRepairs.StartRepair";
    public const string VehicleRepairsProgress = "VehicleRepairs.UpdateRepairProgress";
    public const string VehicleRepairsComplete = "VehicleRepairs.CompleteRepair";
    public const string VehicleRepairsTechnicalNotes = "VehicleRepairs.EditTechnicalNotes";
    public const string VehicleRepairsDelete = "VehicleRepairs.DeleteVehicleRepair";
    public const string VehicleRepairsExport = "VehicleRepairs.ExportVehicleRepairs";

    public const string ServicesView = "RepairServices.ViewServiceDefinitions";
    public const string ServicesCreate = "RepairServices.CreateServiceDefinitions";
    public const string ServicesEdit = "RepairServices.EditServiceDefinitions";
    public const string ServicesDelete = "RepairServices.DeleteServiceDefinitions";
    public const string ServicesAssigned = "RepairServices.ViewAssignedServices";
    public const string ServicesProgress = "RepairServices.UpdateRepairProgress";
    public const string ServicesExport = "RepairServices.ExportRepairServices";

    public const string WorkSessionsView = "WorkSessions.ViewWorkSessions";
    public const string WorkSessionsManage = "WorkSessions.ManageWorkSessions";
    public const string WorkSessionsStart = "WorkSessions.StartWorkSession";
    public const string WorkSessionsStop = "WorkSessions.StopWorkSession";
    public const string WorkSessionsEdit = "WorkSessions.EditWorkSession";
    public const string WorkSessionsDelete = "WorkSessions.DeleteWorkSession";
    public const string WorkSessionsExport = "WorkSessions.ExportWorkSessions";

    public const string ExtraHoursView = "ExtraHoursRequests.ViewRequests";
    public const string ExtraHoursCreate = "ExtraHoursRequests.CreateRequests";
    public const string ExtraHoursApprove = "ExtraHoursRequests.ApproveRequests";
    public const string ExtraHoursReject = "ExtraHoursRequests.RejectRequests";
    public const string ExtraHoursExport = "ExtraHoursRequests.ExportRequests";
    public const string ExtraHoursReview = "ExtraHoursRequests.ReviewRequests";

    public const string InvoicesView = "Invoices.ViewInvoices";
    public const string InvoicesCreate = "Invoices.CreateInvoices";
    public const string InvoicesEdit = "Invoices.EditInvoices";
    public const string InvoicesFinalize = "Invoices.FinalizeInvoices";
    public const string InvoicesDelete = "Invoices.DeleteInvoices";
    public const string InvoicesExport = "Invoices.ExportInvoices";

    public const string RepairOrderPaymentsView = "CustomerPayments.ViewPayments";
    public const string RepairOrderPaymentsRecord = "CustomerPayments.RecordPayments";
    public const string CustomerPaymentsEdit = "CustomerPayments.EditPayments";
    public const string CustomerPaymentsDelete = "CustomerPayments.DeletePayments";
    public const string CustomerPaymentsRefund = "CustomerPayments.IssueRefunds";
    public const string CustomerPaymentsHistory = "CustomerPayments.ViewPaymentHistory";
    public const string CustomerPaymentsExport = "CustomerPayments.ExportPayments";

    public const string PartsView = "PartsInventory.ViewParts";
    public const string PartsCreate = "PartsInventory.CreateParts";
    public const string PartsEdit = "PartsInventory.EditParts";
    public const string PartsDelete = "PartsInventory.DeleteParts";
    public const string PartsAdjustStock = "PartsInventory.AdjustStock";
    public const string PartsExport = "PartsInventory.ExportInventory";

    public const string PartBrandsView = "PartBrands.ViewPartBrands";
    public const string PartBrandsCreate = "PartBrands.CreatePartBrands";
    public const string PartBrandsEdit = "PartBrands.EditPartBrands";
    public const string PartBrandsDelete = "PartBrands.DeletePartBrands";
    public const string PartBrandsRestore = "PartBrands.RestorePartBrands";
    public const string PartBrandsExport = "PartBrands.ExportPartBrands";

    public const string PartCategoriesView = "PartCategories.ViewPartCategories";
    public const string PartCategoriesCreate = "PartCategories.CreatePartCategories";
    public const string PartCategoriesEdit = "PartCategories.EditPartCategories";
    public const string PartCategoriesDelete = "PartCategories.DeletePartCategories";
    public const string PartCategoriesRestore = "PartCategories.RestorePartCategories";
    public const string PartCategoriesExport = "PartCategories.ExportPartCategories";

    public const string SupplierPartsView = "SupplierParts.ViewSupplierParts";
    public const string SupplierPartsCreate = "SupplierParts.CreateSupplierParts";
    public const string SupplierPartsLink = "SupplierParts.LinkSupplierParts";
    public const string SupplierPartsEdit = "SupplierParts.EditSupplierParts";
    public const string SupplierPartsDeactivate = "SupplierParts.DeactivateSupplierParts";
    public const string SupplierPartsReactivate = "SupplierParts.ReactivateSupplierParts";
    public const string SupplierPartsExport = "SupplierParts.ExportSupplierParts";

    public const string SuppliersView = "Suppliers.ViewSuppliers";
    public const string SuppliersCreate = "Suppliers.CreateSuppliers";
    public const string SuppliersEdit = "Suppliers.EditSuppliers";
    public const string SuppliersDelete = "Suppliers.DeleteSuppliers";
    public const string SuppliersExport = "Suppliers.ExportSuppliers";

    public const string PartsPurchasesView = "PartsPurchases.ViewPurchases";
    public const string PartsPurchasesCreate = "PartsPurchases.CreatePurchases";
    public const string PartsPurchasesEdit = "PartsPurchases.EditPurchases";
    public const string PartsPurchasesApprove = "PartsPurchases.ApprovePurchases";
    public const string PartsPurchasesDelete = "PartsPurchases.DeletePurchases";
    public const string PartsPurchasesExport = "PartsPurchases.ExportPurchases";

    public const string StockMovementsView = "StockMovements.ViewMovements";
    public const string StockMovementsCreate = "StockMovements.CreateMovements";
    public const string StockMovementsEdit = "StockMovements.EditMovements";
    public const string StockMovementsExport = "StockMovements.ExportStockMovements";

    public const string StockReservationsView = "StockReservations.ViewReservations";
    public const string StockReservationsCreate = "StockReservations.CreateReservations";
    public const string StockReservationsCancel = "StockReservations.CancelReservations";
    public const string StockReservationsExport = "StockReservations.ExportReservations";

    public const string PaymentMethodsView = "PaymentMethods.ViewPaymentMethods";
    public const string PaymentMethodsCreate = "PaymentMethods.CreatePaymentMethods";
    public const string PaymentMethodsEdit = "PaymentMethods.EditPaymentMethods";
    public const string PaymentMethodsStatus = "PaymentMethods.UpdatePaymentMethodStatus";

    public const string CompensationView = "Compensation.ViewCompensation";
    public const string CompensationCreate = "Compensation.CreateCompensation";
    public const string CompensationEdit = "Compensation.EditCompensation";
    public const string CompensationDelete = "Compensation.DeleteCompensation";
    public const string CompensationExport = "Compensation.ExportCompensation";

    public const string PayrollView = "Payroll.ViewPayroll";
    public const string PayrollGenerate = "Payroll.GeneratePayroll";
    public const string PayrollEdit = "Payroll.EditPayroll";
    public const string PayrollApprove = "Payroll.ApprovePayroll";
    public const string PayrollExport = "Payroll.ExportPayroll";

    public const string EmployeePaymentsView = "EmployeePayments.ViewPayments";
    public const string EmployeePaymentsRecord = "EmployeePayments.RecordPayments";
    public const string EmployeePaymentsEdit = "EmployeePayments.EditPayments";
    public const string EmployeePaymentsDelete = "EmployeePayments.DeletePayments";
    public const string EmployeePaymentsExport = "EmployeePayments.ExportEmployeePayments";

    public const string ReportsView = "ReportsAnalytics.ViewOperationalReports";
    public const string ReportsFinancial = "ReportsAnalytics.ViewFinancialReports";
    public const string ReportsInventory = "ReportsAnalytics.ViewInventoryReports";
    public const string ReportsMechanicPerformance = "ReportsAnalytics.ViewMechanicPerformance";
    public const string ReportsExport = "ReportsAnalytics.ExportOperationalReports";
    public const string ReportsFinancialExport = "ReportsAnalytics.ExportFinancialReports";
    public const string ReportsInventoryExport = "ReportsAnalytics.ExportInventoryReports";
    public const string ReportsMechanicPerformanceExport = "ReportsAnalytics.ExportMechanicPerformanceReports";

    public const string SettingsView = "GeneralSettings.ViewSettings";
    public const string SettingsBusinessInformation = "GeneralSettings.EditBusinessInformation";
    public const string SettingsCurrency = "GeneralSettings.ChangeCurrency";
    public const string SettingsTimezone = "GeneralSettings.ChangeTimezoneDateFormat";
    public const string SettingsWorkshop = "GeneralSettings.ManageWorkshopSettings";
    public const string SettingsExport = "GeneralSettings.ExportSettings";

    public const string AccountViewOwnProfile = "Account.ViewOwnProfile";
    public const string AccountUpdateOwnProfile = "Account.UpdateOwnProfile";
    public const string AccountUpdateOwnPassword = "Account.UpdateOwnPassword";
    public const string AccountLogout = "Account.Logout";

    public static readonly IReadOnlyList<string> All = typeof(Permissions)
        .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
        .Where(field => field.FieldType == typeof(string))
        .Select(field => (string)field.GetValue(null)!)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(permission => permission, StringComparer.Ordinal)
        .ToArray();
}
