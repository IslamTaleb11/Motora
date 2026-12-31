// Centralized permission definitions and role mapping.
// Keep PERMISSIONS values and ROLE_PERMISSIONS in sync with the backend
// BusinessLayer/Authorization/Permissions.cs and RolePermissions.cs.

export const PERMISSIONS = Object.freeze({
  // Dashboard
  DashboardView: 'Dashboard.ViewOperationalStatistics',
  DashboardAppointments: 'Dashboard.ViewAppointments',
  DashboardVehicleStatuses: 'Dashboard.ViewVehicleStatuses',
  DashboardRevenue: 'Dashboard.ViewRevenue',
  DashboardExpenses: 'Dashboard.ViewExpenses',
  DashboardProfit: 'Dashboard.ViewProfit',
  DashboardPayrollStatistics: 'Dashboard.ViewPayrollStatistics',
  DashboardInventoryValuation: 'Dashboard.ViewInventoryValuation',
  DashboardMechanicPerformance: 'Dashboard.ViewMechanicPerformance',

  // UsersRoles
  UsersView: 'UsersRoles.ViewUsers',
  UsersCreate: 'UsersRoles.CreateUsers',
  UsersEdit: 'UsersRoles.EditUsers',
  UsersDelete: 'UsersRoles.DeleteUsers',
  UsersAssignRoles: 'UsersRoles.AssignRoles',

  // Employees
  EmployeesView: 'Employees.ViewEmployees',
  EmployeesCreate: 'Employees.CreateEmployees',
  EmployeesEdit: 'Employees.EditEmployees',
  EmployeesDelete: 'Employees.DeleteEmployees',
  EmployeesOwnProfile: 'Employees.ViewOwnProfile',
  EmployeesExport: 'Employees.ExportEmployees',

  // Customers
  CustomersView: 'Customers.ViewCustomers',
  CustomersCreate: 'Customers.CreateCustomers',
  CustomersEdit: 'Customers.EditCustomers',
  CustomersDelete: 'Customers.DeleteCustomers',
  CustomersExport: 'Customers.ExportCustomers',

  // CustomerComplaints
  CustomerComplaintsView: 'CustomerComplaints.ViewComplaints',
  CustomerComplaintsCreate: 'CustomerComplaints.CreateComplaints',
  CustomerComplaintsEdit: 'CustomerComplaints.EditComplaints',
  CustomerComplaintsDelete: 'CustomerComplaints.DeleteComplaints',
  CustomerComplaintsExport: 'CustomerComplaints.ExportComplaints',

  // CustomerVehicles
  CustomerVehiclesView: 'CustomerVehicles.ViewCustomerVehicles',
  CustomerVehiclesCreate: 'CustomerVehicles.CreateCustomerVehicles',
  CustomerVehiclesEdit: 'CustomerVehicles.EditCustomerVehicles',

  // Vehicles
  VehiclesView: 'Vehicles.ViewVehicles',
  VehiclesCreate: 'Vehicles.CreateVehicles',
  VehiclesEdit: 'Vehicles.EditVehicles',
  VehiclesDelete: 'Vehicles.DeleteVehicles',
  VehiclesExport: 'Vehicles.ExportVehicles',

  // Appointments
  AppointmentsView: 'Appointments.ViewAppointments',
  AppointmentsCreate: 'Appointments.CreateAppointments',
  AppointmentsEdit: 'Appointments.EditAppointments',
  AppointmentsCancel: 'Appointments.CancelAppointments',
  AppointmentsDelete: 'Appointments.DeleteAppointments',
  AppointmentsExport: 'Appointments.ExportAppointments',

  // VehicleCheckIns
  VehicleCheckInsView: 'VehicleCheckIns.ViewCheckIns',
  VehicleCheckInsCreate: 'VehicleCheckIns.CreateCheckIns',
  VehicleCheckInsEdit: 'VehicleCheckIns.EditCheckIns',
  VehicleCheckInsCancel: 'VehicleCheckIns.CancelCheckIns',
  VehicleCheckInsDelete: 'VehicleCheckIns.DeleteCheckIns',
  VehicleCheckInsExport: 'VehicleCheckIns.ExportCheckIns',

  // Inspections
  InspectionsView: 'Inspections.ViewInspections',
  InspectionsCreate: 'Inspections.CreateInspections',
  InspectionsEdit: 'Inspections.EditInspections',
  InspectionsComplete: 'Inspections.CompleteInspections',
  InspectionsDelete: 'Inspections.DeleteInspections',
  InspectionsExport: 'Inspections.ExportInspections',
  InspectionsStatus: 'Inspections.UpdateInspectionStatus',

  // InspectionItems
  InspectionItemsView: 'InspectionItems.ViewInspectionItems',
  InspectionItemsCreate: 'InspectionItems.CreateInspectionItems',
  InspectionItemsEdit: 'InspectionItems.EditInspectionItems',
  InspectionItemsDelete: 'InspectionItems.DeleteInspectionItems',
  InspectionItemsExport: 'InspectionItems.ExportInspectionItems',

  // RepairOrders
  RepairOrdersView: 'RepairOrders.ViewRepairOrders',
  RepairOrdersCreate: 'RepairOrders.CreateRepairOrders',
  RepairOrdersEditCustomerDetails: 'RepairOrders.EditCustomerDetails',
  RepairOrdersEditRepairDescription: 'RepairOrders.EditRepairDescription',
  RepairOrdersManageRepairServices: 'RepairOrders.ManageRepairServices',
  RepairOrdersEditLaborEstimates: 'RepairOrders.EditLaborEstimates',
  RepairOrdersAssignMechanics: 'RepairOrders.AssignMechanics',
  RepairOrdersInternalApproval: 'RepairOrders.InternalApproval',
  RepairOrdersRecordCustomerDecision: 'RepairOrders.RecordCustomerDecision',
  RepairOrdersRequestCancellation: 'RepairOrders.RequestCancellation',
  RepairOrdersCancel: 'RepairOrders.CancelRepairOrder',
  RepairOrdersComplete: 'RepairOrders.CompleteRepairOrder',
  RepairOrdersDelete: 'RepairOrders.DeleteRepairOrder',
  RepairOrdersHistory: 'RepairOrders.ViewRepairHistory',
  RepairOrdersExport: 'RepairOrders.ExportRepairOrders',
  RepairOrdersUpdate: 'RepairOrders.UpdateRepairOrder',
  RepairOrdersStatus: 'RepairOrders.UpdateRepairOrderStatus',
  RepairOrdersAssign: 'RepairOrders.AssignRepairOrder',

  // RepairOrderAmendments
  RepairOrderAmendmentsView: 'RepairOrderAmendments.ViewAmendments',
  RepairOrderAmendmentsCreate: 'RepairOrderAmendments.CreateAmendment',
  RepairOrderAmendmentsEdit: 'RepairOrderAmendments.UpdateAmendment',
  RepairOrderAmendmentsStatus: 'RepairOrderAmendments.UpdateAmendmentStatus',
  RepairOrderAmendmentsAssign: 'RepairOrderAmendments.AssignAmendment',

  // VehicleRepairs
  VehicleRepairsView: 'VehicleRepairs.ViewVehicleRepairs',
  VehicleRepairsStart: 'VehicleRepairs.StartRepair',
  VehicleRepairsProgress: 'VehicleRepairs.UpdateRepairProgress',
  VehicleRepairsComplete: 'VehicleRepairs.CompleteRepair',
  VehicleRepairsTechnicalNotes: 'VehicleRepairs.EditTechnicalNotes',
  VehicleRepairsDelete: 'VehicleRepairs.DeleteVehicleRepair',
  VehicleRepairsExport: 'VehicleRepairs.ExportVehicleRepairs',

  // RepairServices
  ServicesView: 'RepairServices.ViewServiceDefinitions',
  ServicesCreate: 'RepairServices.CreateServiceDefinitions',
  ServicesEdit: 'RepairServices.EditServiceDefinitions',
  ServicesDelete: 'RepairServices.DeleteServiceDefinitions',
  ServicesAssigned: 'RepairServices.ViewAssignedServices',
  ServicesProgress: 'RepairServices.UpdateRepairProgress',
  ServicesExport: 'RepairServices.ExportRepairServices',

  // WorkSessions
  WorkSessionsView: 'WorkSessions.ViewWorkSessions',
  WorkSessionsManage: 'WorkSessions.ManageWorkSessions',
  WorkSessionsStart: 'WorkSessions.StartWorkSession',
  WorkSessionsStop: 'WorkSessions.StopWorkSession',
  WorkSessionsEdit: 'WorkSessions.EditWorkSession',
  WorkSessionsDelete: 'WorkSessions.DeleteWorkSession',
  WorkSessionsExport: 'WorkSessions.ExportWorkSessions',

  // ExtraHoursRequests
  ExtraHoursView: 'ExtraHoursRequests.ViewRequests',
  ExtraHoursCreate: 'ExtraHoursRequests.CreateRequests',
  ExtraHoursApprove: 'ExtraHoursRequests.ApproveRequests',
  ExtraHoursReject: 'ExtraHoursRequests.RejectRequests',
  ExtraHoursExport: 'ExtraHoursRequests.ExportRequests',
  ExtraHoursReview: 'ExtraHoursRequests.ReviewRequests',

  // Invoices
  InvoicesView: 'Invoices.ViewInvoices',
  InvoicesCreate: 'Invoices.CreateInvoices',
  InvoicesEdit: 'Invoices.EditInvoices',
  InvoicesFinalize: 'Invoices.FinalizeInvoices',
  InvoicesDelete: 'Invoices.DeleteInvoices',
  InvoicesExport: 'Invoices.ExportInvoices',

  // CustomerPayments
  RepairOrderPaymentsView: 'CustomerPayments.ViewPayments',
  RepairOrderPaymentsRecord: 'CustomerPayments.RecordPayments',
  CustomerPaymentsEdit: 'CustomerPayments.EditPayments',
  CustomerPaymentsDelete: 'CustomerPayments.DeletePayments',
  CustomerPaymentsRefund: 'CustomerPayments.IssueRefunds',
  CustomerPaymentsHistory: 'CustomerPayments.ViewPaymentHistory',
  CustomerPaymentsExport: 'CustomerPayments.ExportPayments',

  // PartsInventory
  PartsView: 'PartsInventory.ViewParts',
  PartsCreate: 'PartsInventory.CreateParts',
  PartsEdit: 'PartsInventory.EditParts',
  PartsDelete: 'PartsInventory.DeleteParts',
  PartsAdjustStock: 'PartsInventory.AdjustStock',
  PartsExport: 'PartsInventory.ExportInventory',

  // PartBrands
  PartBrandsView: 'PartBrands.ViewPartBrands',
  PartBrandsCreate: 'PartBrands.CreatePartBrands',
  PartBrandsEdit: 'PartBrands.EditPartBrands',
  PartBrandsDelete: 'PartBrands.DeletePartBrands',
  PartBrandsRestore: 'PartBrands.RestorePartBrands',
  PartBrandsExport: 'PartBrands.ExportPartBrands',

  // PartCategories
  PartCategoriesView: 'PartCategories.ViewPartCategories',
  PartCategoriesCreate: 'PartCategories.CreatePartCategories',
  PartCategoriesEdit: 'PartCategories.EditPartCategories',
  PartCategoriesDelete: 'PartCategories.DeletePartCategories',
  PartCategoriesRestore: 'PartCategories.RestorePartCategories',
  PartCategoriesExport: 'PartCategories.ExportPartCategories',

  // SupplierParts
  SupplierPartsView: 'SupplierParts.ViewSupplierParts',
  SupplierPartsCreate: 'SupplierParts.CreateSupplierParts',
  SupplierPartsLink: 'SupplierParts.LinkSupplierParts',
  SupplierPartsEdit: 'SupplierParts.EditSupplierParts',
  SupplierPartsDeactivate: 'SupplierParts.DeactivateSupplierParts',
  SupplierPartsReactivate: 'SupplierParts.ReactivateSupplierParts',
  SupplierPartsExport: 'SupplierParts.ExportSupplierParts',

  // Suppliers
  SuppliersView: 'Suppliers.ViewSuppliers',
  SuppliersCreate: 'Suppliers.CreateSuppliers',
  SuppliersEdit: 'Suppliers.EditSuppliers',
  SuppliersDelete: 'Suppliers.DeleteSuppliers',
  SuppliersExport: 'Suppliers.ExportSuppliers',

  // PartsPurchases
  PartsPurchasesView: 'PartsPurchases.ViewPurchases',
  PartsPurchasesCreate: 'PartsPurchases.CreatePurchases',
  PartsPurchasesEdit: 'PartsPurchases.EditPurchases',
  PartsPurchasesApprove: 'PartsPurchases.ApprovePurchases',
  PartsPurchasesDelete: 'PartsPurchases.DeletePurchases',
  PartsPurchasesExport: 'PartsPurchases.ExportPurchases',

  // StockMovements
  StockMovementsView: 'StockMovements.ViewMovements',
  StockMovementsCreate: 'StockMovements.CreateMovements',
  StockMovementsEdit: 'StockMovements.EditMovements',
  StockMovementsExport: 'StockMovements.ExportStockMovements',

  // StockReservations
  StockReservationsView: 'StockReservations.ViewReservations',
  StockReservationsCreate: 'StockReservations.CreateReservations',
  StockReservationsCancel: 'StockReservations.CancelReservations',
  StockReservationsExport: 'StockReservations.ExportReservations',

  // PaymentMethods
  PaymentMethodsView: 'PaymentMethods.ViewPaymentMethods',
  PaymentMethodsCreate: 'PaymentMethods.CreatePaymentMethods',
  PaymentMethodsEdit: 'PaymentMethods.EditPaymentMethods',
  PaymentMethodsStatus: 'PaymentMethods.UpdatePaymentMethodStatus',

  // Compensation
  CompensationView: 'Compensation.ViewCompensation',
  CompensationCreate: 'Compensation.CreateCompensation',
  CompensationEdit: 'Compensation.EditCompensation',
  CompensationDelete: 'Compensation.DeleteCompensation',
  CompensationExport: 'Compensation.ExportCompensation',

  // Payroll
  PayrollView: 'Payroll.ViewPayroll',
  PayrollGenerate: 'Payroll.GeneratePayroll',
  PayrollEdit: 'Payroll.EditPayroll',
  PayrollApprove: 'Payroll.ApprovePayroll',
  PayrollExport: 'Payroll.ExportPayroll',

  // EmployeePayments
  EmployeePaymentsView: 'EmployeePayments.ViewPayments',
  EmployeePaymentsRecord: 'EmployeePayments.RecordPayments',
  EmployeePaymentsEdit: 'EmployeePayments.EditPayments',
  EmployeePaymentsDelete: 'EmployeePayments.DeletePayments',
  EmployeePaymentsExport: 'EmployeePayments.ExportEmployeePayments',

  // ReportsAnalytics
  ReportsView: 'ReportsAnalytics.ViewOperationalReports',
  ReportsFinancial: 'ReportsAnalytics.ViewFinancialReports',
  ReportsInventory: 'ReportsAnalytics.ViewInventoryReports',
  ReportsMechanicPerformance: 'ReportsAnalytics.ViewMechanicPerformance',
  ReportsExport: 'ReportsAnalytics.ExportOperationalReports',
  ReportsFinancialExport: 'ReportsAnalytics.ExportFinancialReports',
  ReportsInventoryExport: 'ReportsAnalytics.ExportInventoryReports',
  ReportsMechanicPerformanceExport: 'ReportsAnalytics.ExportMechanicPerformanceReports',

  // GeneralSettings
  SettingsView: 'GeneralSettings.ViewSettings',
  SettingsBusinessInformation: 'GeneralSettings.EditBusinessInformation',
  SettingsCurrency: 'GeneralSettings.ChangeCurrency',
  SettingsTimezone: 'GeneralSettings.ChangeTimezoneDateFormat',
  SettingsWorkshop: 'GeneralSettings.ManageWorkshopSettings',
  SettingsExport: 'GeneralSettings.ExportSettings',

  // Account
  AccountViewOwnProfile: 'Account.ViewOwnProfile',
  AccountUpdateOwnProfile: 'Account.UpdateOwnProfile',
  AccountUpdateOwnPassword: 'Account.UpdateOwnPassword',
  AccountLogout: 'Account.Logout',
})

export const ALL_PERMISSIONS = Object.freeze(Object.values(PERMISSIONS))

const ALL = ALL_PERMISSIONS

const MANAGER_EXCLUDED = new Set([
  PERMISSIONS.SettingsWorkshop,
  PERMISSIONS.UsersEdit,
  PERMISSIONS.UsersAssignRoles,
])

const MANAGER_PERMISSIONS = ALL.filter((permission) => !MANAGER_EXCLUDED.has(permission))

export const ROLE_PERMISSIONS = Object.freeze({
  Admin: ALL,
  Manager: Object.freeze(MANAGER_PERMISSIONS),
  Receptionist: Object.freeze([
    PERMISSIONS.DashboardView, PERMISSIONS.DashboardAppointments, PERMISSIONS.CustomersView, PERMISSIONS.CustomersEdit,
    PERMISSIONS.CustomersExport, PERMISSIONS.CustomerComplaintsView, PERMISSIONS.CustomerComplaintsEdit, PERMISSIONS.CustomerComplaintsExport,
    PERMISSIONS.CustomerVehiclesView, PERMISSIONS.CustomerVehiclesEdit, PERMISSIONS.VehiclesView, PERMISSIONS.VehiclesEdit,
    PERMISSIONS.VehiclesExport, PERMISSIONS.AppointmentsView, PERMISSIONS.AppointmentsEdit, PERMISSIONS.AppointmentsExport,
    PERMISSIONS.VehicleCheckInsView, PERMISSIONS.VehicleCheckInsEdit, PERMISSIONS.VehicleCheckInsExport, PERMISSIONS.InspectionsView,
    PERMISSIONS.InspectionItemsView, PERMISSIONS.RepairOrdersView, PERMISSIONS.RepairOrdersCreate, PERMISSIONS.RepairOrdersUpdate,
    PERMISSIONS.RepairOrdersStatus, PERMISSIONS.RepairOrderAmendmentsView, PERMISSIONS.RepairOrderAmendmentsEdit, PERMISSIONS.RepairOrderAmendmentsStatus,
    PERMISSIONS.RepairOrderAmendmentsAssign, PERMISSIONS.VehicleRepairsProgress, PERMISSIONS.ServicesView, PERMISSIONS.InvoicesView,
    PERMISSIONS.InvoicesCreate, PERMISSIONS.RepairOrderPaymentsView, PERMISSIONS.RepairOrderPaymentsRecord, PERMISSIONS.PartsView,
    PERMISSIONS.PartBrandsView, PERMISSIONS.PartCategoriesView, PERMISSIONS.SupplierPartsView, PERMISSIONS.PaymentMethodsView,
    PERMISSIONS.ReportsView, PERMISSIONS.SettingsView,
  ]),
  Mechanic: Object.freeze([
    PERMISSIONS.DashboardView, PERMISSIONS.DashboardView, PERMISSIONS.CustomersView, PERMISSIONS.CustomerComplaintsView,
    PERMISSIONS.CustomerVehiclesView, PERMISSIONS.VehiclesView, PERMISSIONS.AppointmentsView, PERMISSIONS.VehicleCheckInsView,
    PERMISSIONS.InspectionsView, PERMISSIONS.InspectionsEdit, PERMISSIONS.InspectionsStatus, PERMISSIONS.InspectionItemsView,
    PERMISSIONS.RepairOrdersView, PERMISSIONS.RepairOrderAmendmentsView, PERMISSIONS.ServicesView, PERMISSIONS.WorkSessionsView,
    PERMISSIONS.WorkSessionsStart, PERMISSIONS.WorkSessionsStop, PERMISSIONS.WorkSessionsEdit,
    PERMISSIONS.ExtraHoursView, PERMISSIONS.ExtraHoursCreate, PERMISSIONS.PartsView,
    PERMISSIONS.PartBrandsView, PERMISSIONS.PartCategoriesView, PERMISSIONS.SupplierPartsView, PERMISSIONS.StockMovementsView,
    PERMISSIONS.StockReservationsView, PERMISSIONS.EmployeesView, PERMISSIONS.CompensationView, PERMISSIONS.PayrollView,
    PERMISSIONS.EmployeePaymentsView, PERMISSIONS.SettingsView,
  ]),
  Accountant: Object.freeze([
    PERMISSIONS.DashboardView, PERMISSIONS.DashboardRevenue, PERMISSIONS.CustomersView, PERMISSIONS.CustomerComplaintsView,
    PERMISSIONS.CustomerVehiclesView, PERMISSIONS.VehiclesView, PERMISSIONS.RepairOrdersView, PERMISSIONS.RepairOrderAmendmentsView,
    PERMISSIONS.ServicesView, PERMISSIONS.InvoicesView, PERMISSIONS.InvoicesCreate, PERMISSIONS.InvoicesExport,
    PERMISSIONS.RepairOrderPaymentsView, PERMISSIONS.RepairOrderPaymentsRecord, PERMISSIONS.PartsView, PERMISSIONS.PartBrandsView,
    PERMISSIONS.PartCategoriesView, PERMISSIONS.SupplierPartsView, PERMISSIONS.SuppliersView, PERMISSIONS.PartsPurchasesView,
    PERMISSIONS.StockMovementsView, PERMISSIONS.PaymentMethodsView, PERMISSIONS.EmployeesView, PERMISSIONS.CompensationView,
    PERMISSIONS.PayrollView, PERMISSIONS.PayrollEdit, PERMISSIONS.PayrollExport, PERMISSIONS.EmployeePaymentsView,
    PERMISSIONS.EmployeePaymentsEdit, PERMISSIONS.ReportsView, PERMISSIONS.ReportsExport, PERMISSIONS.SettingsView,
  ]),
  Pending: Object.freeze([]),
})

const permissionSets = new Map(
  Object.entries(ROLE_PERMISSIONS).map(([role, permissions]) => [
    role.toLowerCase(),
    new Set(permissions.map((permission) => permission.toLowerCase())),
  ]),
)

export function normalizeRoles(role) {
  const values = Array.isArray(role) ? role : [role]
  return values
    .flatMap((value) => (typeof value === 'string' ? value.split(',') : [value]))
    .map((value) => (typeof value === 'string' ? value.trim() : ''))
    .filter(Boolean)
}

export function getRolePermissions(role) {
  const permissions = new Set()
  for (const value of normalizeRoles(role)) {
    const set = permissionSets.get(value.toLowerCase())
    if (set) {
      for (const permission of set) permissions.add(permission)
    }
  }
  return Array.from(permissions)
}

export function normalizePermissions(value) {
  const values = Array.isArray(value) ? value : [value]
  return values
    .flatMap((item) => (typeof item === 'string' ? item.split(',') : [item]))
    .map((item) => (typeof item === 'string' ? item.trim() : ''))
    .filter(Boolean)
}

// The backend no longer puts permission claims in the JWT. Resolve the
// effective permissions from the role claim using the same role map as
// RolePermissions.cs.
export function resolveEffectivePermissions(claims) {
  return getRolePermissions(claims?.role)
}

function authContextHasPermission(context, permission) {
  if (!permission) return false
  const wanted = String(permission).toLowerCase()
  const permissions = context?.permissions?.length
    ? context.permissions
    : resolveEffectivePermissions(context)
  return permissions.some((value) => String(value).toLowerCase() === wanted)
}

export function hasPermission(permission, context = {}) {
  return authContextHasPermission(context, permission)
}

export function hasAnyPermission(requiredPermissions, context = {}) {
  const list = Array.isArray(requiredPermissions) ? requiredPermissions : [requiredPermissions]
  return list.some((permission) => authContextHasPermission(permission, context))
}

export function hasRole(role, context = {}) {
  const wanted = typeof role === 'string' ? role.trim().toLowerCase() : ''
  if (!wanted) return false
  return normalizeRoles(context?.role).some((value) => value.toLowerCase() === wanted)
}
