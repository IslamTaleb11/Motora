// Centralized permission definitions and role mapping.
// Keep PERMISSIONS values and ROLE_PERMISSIONS in sync with the backend
// BusinessLayer/Authorization/Permissions.cs and RolePermissions.cs.

export const PERMISSIONS = Object.freeze({
  // Dashboard
  DashboardView: 'dashboard.view',
  DashboardFull: 'dashboard.full',
  DashboardReception: 'dashboard.reception',
  DashboardOwn: 'dashboard.own',
  DashboardFinancial: 'dashboard.financial',

  // Customers
  CustomersView: 'customers.view',
  CustomersManage: 'customers.manage',
  CustomersExport: 'customers.export',

  // Customer complaints
  CustomerComplaintsView: 'customer-complaints.view',
  CustomerComplaintsManage: 'customer-complaints.manage',
  CustomerComplaintsExport: 'customer-complaints.export',

  // Customer vehicles
  CustomerVehiclesView: 'customer-vehicles.view',
  CustomerVehiclesManage: 'customer-vehicles.manage',

  // Vehicles
  VehiclesView: 'vehicles.view',
  VehiclesManage: 'vehicles.manage',
  VehiclesExport: 'vehicles.export',

  // Appointments
  AppointmentsView: 'appointments.view',
  AppointmentsManage: 'appointments.manage',
  AppointmentsExport: 'appointments.export',

  // Vehicle check-ins
  VehicleCheckInsView: 'vehicle-checkins.view',
  VehicleCheckInsManage: 'vehicle-checkins.manage',
  VehicleCheckInsExport: 'vehicle-checkins.export',

  // Inspections
  InspectionsView: 'inspections.view',
  InspectionsManage: 'inspections.manage',
  InspectionsStatus: 'inspections.status',
  InspectionsExport: 'inspections.export',

  // Inspection items
  InspectionItemsView: 'inspection-items.view',
  InspectionItemsManage: 'inspection-items.manage',
  InspectionItemsExport: 'inspection-items.export',

  // Repair orders
  RepairOrdersView: 'repair-orders.view',
  RepairOrdersCreate: 'repair-orders.create',
  RepairOrdersUpdate: 'repair-orders.update',
  RepairOrdersStatus: 'repair-orders.status',
  RepairOrdersAssign: 'repair-orders.assign',
  RepairOrdersExport: 'repair-orders.export',

  // Repair order amendments
  RepairOrderAmendmentsView: 'repair-order-amendments.view',
  RepairOrderAmendmentsManage: 'repair-order-amendments.manage',
  RepairOrderAmendmentsStatus: 'repair-order-amendments.status',
  RepairOrderAmendmentsAssign: 'repair-order-amendments.assign',

  // Vehicle repairs workflow
  VehicleRepairsManage: 'vehicle-repairs.manage',

  // Repair services
  ServicesView: 'services.view',
  ServicesManage: 'services.manage',
  ServicesExport: 'services.export',

  // Work sessions
  WorkSessionsView: 'work-sessions.view',
  WorkSessionsManage: 'work-sessions.manage',

  // Extra hours
  ExtraHoursView: 'extra-hours.view',
  ExtraHoursCreate: 'extra-hours.create',
  ExtraHoursReview: 'extra-hours.review',

  // Invoices
  InvoicesView: 'invoices.view',
  InvoicesCreate: 'invoices.create',
  InvoicesExport: 'invoices.export',

  // Customer payments
  RepairOrderPaymentsView: 'repair-order-payments.view',
  RepairOrderPaymentsRecord: 'repair-order-payments.record',

  // Parts & inventory
  PartsView: 'parts.view',
  PartsManage: 'parts.manage',
  PartsExport: 'parts.export',

  PartBrandsView: 'part-brands.view',
  PartBrandsManage: 'part-brands.manage',
  PartBrandsExport: 'part-brands.export',

  PartCategoriesView: 'part-categories.view',
  PartCategoriesManage: 'part-categories.manage',
  PartCategoriesExport: 'part-categories.export',

  SupplierPartsView: 'supplier-parts.view',
  SupplierPartsManage: 'supplier-parts.manage',
  SupplierPartsExport: 'supplier-parts.export',

  SuppliersView: 'suppliers.view',
  SuppliersManage: 'suppliers.manage',
  SuppliersExport: 'suppliers.export',

  PartsPurchasesView: 'parts-purchases.view',
  PartsPurchasesManage: 'parts-purchases.manage',
  PartsPurchasesExport: 'parts-purchases.export',

  StockMovementsView: 'stock-movements.view',
  StockMovementsExport: 'stock-movements.export',

  StockReservationsView: 'stock-reservations.view',

  PaymentMethodsView: 'payment-methods.view',
  PaymentMethodsManage: 'payment-methods.manage',

  // Employees & compensation
  EmployeesView: 'employees.view',
  EmployeesManage: 'employees.manage',
  EmployeesExport: 'employees.export',
  CompensationView: 'compensation.view',

  // Payroll
  PayrollView: 'payroll.view',
  PayrollManage: 'payroll.manage',
  PayrollExport: 'payroll.export',

  // Employee payments
  EmployeePaymentsView: 'employee-payments.view',
  EmployeePaymentsManage: 'employee-payments.manage',

  // Reports
  ReportsView: 'reports.view',
  ReportsExport: 'reports.export',

  // General settings
  SettingsView: 'settings.view',
  SettingsManage: 'settings.manage',
  SettingsDisplay: 'settings.display',

  // Users & roles
  UsersView: 'users.view',
  UsersManage: 'users.manage',
  RolesView: 'roles.view',
  RolesManage: 'roles.manage',
})

export const ALL_PERMISSIONS = Object.freeze(Object.values(PERMISSIONS))

const ALL = ALL_PERMISSIONS

const MANAGER_EXCLUDED = new Set([
  PERMISSIONS.SettingsManage,
  PERMISSIONS.UsersManage,
  PERMISSIONS.RolesManage,
])

export const ROLE_PERMISSIONS = Object.freeze({
  Admin: ALL,
  Manager: Object.freeze(ALL.filter((permission) => !MANAGER_EXCLUDED.has(permission))),
  Receptionist: Object.freeze([
    PERMISSIONS.DashboardView, PERMISSIONS.DashboardReception,
    PERMISSIONS.CustomersView, PERMISSIONS.CustomersManage, PERMISSIONS.CustomersExport,
    PERMISSIONS.CustomerComplaintsView, PERMISSIONS.CustomerComplaintsManage, PERMISSIONS.CustomerComplaintsExport,
    PERMISSIONS.CustomerVehiclesView, PERMISSIONS.CustomerVehiclesManage,
    PERMISSIONS.VehiclesView, PERMISSIONS.VehiclesManage, PERMISSIONS.VehiclesExport,
    PERMISSIONS.AppointmentsView, PERMISSIONS.AppointmentsManage, PERMISSIONS.AppointmentsExport,
    PERMISSIONS.VehicleCheckInsView, PERMISSIONS.VehicleCheckInsManage, PERMISSIONS.VehicleCheckInsExport,
    PERMISSIONS.InspectionsView, PERMISSIONS.InspectionItemsView,
    PERMISSIONS.RepairOrdersView, PERMISSIONS.RepairOrdersCreate, PERMISSIONS.RepairOrdersUpdate, PERMISSIONS.RepairOrdersStatus,
    PERMISSIONS.RepairOrderAmendmentsView, PERMISSIONS.RepairOrderAmendmentsManage, PERMISSIONS.RepairOrderAmendmentsStatus, PERMISSIONS.RepairOrderAmendmentsAssign,
    PERMISSIONS.VehicleRepairsManage,
    PERMISSIONS.ServicesView,
    PERMISSIONS.InvoicesView, PERMISSIONS.InvoicesCreate,
    PERMISSIONS.RepairOrderPaymentsView, PERMISSIONS.RepairOrderPaymentsRecord,
    PERMISSIONS.PartsView, PERMISSIONS.PartBrandsView, PERMISSIONS.PartCategoriesView, PERMISSIONS.SupplierPartsView,
    PERMISSIONS.PaymentMethodsView,
    PERMISSIONS.ReportsView,
    PERMISSIONS.SettingsDisplay,
  ]),
  Mechanic: Object.freeze([
    PERMISSIONS.DashboardView, PERMISSIONS.DashboardOwn,
    PERMISSIONS.CustomersView,
    PERMISSIONS.CustomerComplaintsView,
    PERMISSIONS.CustomerVehiclesView,
    PERMISSIONS.VehiclesView,
    PERMISSIONS.AppointmentsView,
    PERMISSIONS.VehicleCheckInsView,
    PERMISSIONS.InspectionsView, PERMISSIONS.InspectionsManage, PERMISSIONS.InspectionsStatus,
    PERMISSIONS.InspectionItemsView,
    PERMISSIONS.RepairOrdersView,
    PERMISSIONS.RepairOrderAmendmentsView,
    PERMISSIONS.ServicesView,
    PERMISSIONS.WorkSessionsView, PERMISSIONS.WorkSessionsManage,
    PERMISSIONS.ExtraHoursView, PERMISSIONS.ExtraHoursCreate,
    PERMISSIONS.PartsView, PERMISSIONS.PartBrandsView, PERMISSIONS.PartCategoriesView, PERMISSIONS.SupplierPartsView,
    PERMISSIONS.StockMovementsView,
    PERMISSIONS.StockReservationsView,
    PERMISSIONS.EmployeesView, PERMISSIONS.CompensationView,
    PERMISSIONS.PayrollView,
    PERMISSIONS.EmployeePaymentsView,
    PERMISSIONS.SettingsDisplay,
  ]),
  Accountant: Object.freeze([
    PERMISSIONS.DashboardView, PERMISSIONS.DashboardFinancial,
    PERMISSIONS.CustomersView,
    PERMISSIONS.CustomerComplaintsView,
    PERMISSIONS.CustomerVehiclesView,
    PERMISSIONS.VehiclesView,
    PERMISSIONS.RepairOrdersView,
    PERMISSIONS.RepairOrderAmendmentsView,
    PERMISSIONS.ServicesView,
    PERMISSIONS.InvoicesView, PERMISSIONS.InvoicesCreate, PERMISSIONS.InvoicesExport,
    PERMISSIONS.RepairOrderPaymentsView, PERMISSIONS.RepairOrderPaymentsRecord,
    PERMISSIONS.PartsView, PERMISSIONS.PartBrandsView, PERMISSIONS.PartCategoriesView, PERMISSIONS.SupplierPartsView,
    PERMISSIONS.SuppliersView,
    PERMISSIONS.PartsPurchasesView,
    PERMISSIONS.StockMovementsView,
    PERMISSIONS.PaymentMethodsView,
    PERMISSIONS.EmployeesView, PERMISSIONS.CompensationView,
    PERMISSIONS.PayrollView, PERMISSIONS.PayrollManage, PERMISSIONS.PayrollExport,
    PERMISSIONS.EmployeePaymentsView, PERMISSIONS.EmployeePaymentsManage,
    PERMISSIONS.ReportsView, PERMISSIONS.ReportsExport,
    PERMISSIONS.SettingsDisplay,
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

// Effective permissions follow the backend: use the token's permission claims
// when present, otherwise fall back to the centralized role mapping so older
// tokens keep working.
export function resolveEffectivePermissions(claims) {
  const claimPermissions = normalizePermissions(claims?.permissions)
  if (claimPermissions.length > 0) return claimPermissions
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
  return list.some((permission) => authContextHasPermission(context, permission))
}

export function hasRole(role, context = {}) {
  const wanted = typeof role === 'string' ? role.trim().toLowerCase() : ''
  if (!wanted) return false
  return normalizeRoles(context?.role).some((value) => value.toLowerCase() === wanted)
}
