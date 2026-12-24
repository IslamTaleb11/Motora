import dashboardOverview from './dashboard-overview.js'
import customersVehicles from './customers-vehicles.js'
import introduction from './introduction.js'
import repairOrders from './repair-orders.js'
import vehicleInspections from './vehicle-inspections.js'
import gettingStarted from './getting-started.js'
import workshopManagement from './workshop-management.js'
import repairManagement from './repair-management.js'
import inventoryManagement from './inventory-management.js'
import employeesPayroll from './employees-payroll.js'
import paymentsReports from './payments-reports.js'
import administration from './administration.js'

export const articleContent = {
  'getting-started/introduction': introduction,
  'getting-started/dashboard-overview': dashboardOverview,
  'workshop-management/customers-and-vehicles': customersVehicles,
  'workshop-management/vehicle-inspections': vehicleInspections,
  'repair-management/repair-orders': repairOrders,
  ...gettingStarted,
  ...workshopManagement,
  ...repairManagement,
  ...inventoryManagement,
  ...employeesPayroll,
  ...paymentsReports,
  ...administration,
}
