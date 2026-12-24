import { createRouter, createWebHistory } from 'vue-router'
import RegisterView from '../views/RegisterView.vue'
import LoginView from '../views/LoginView.vue'
import ResetPasswordView from '../views/ResetPasswordView.vue'
import ResetPasswordConfirmView from '../views/ResetPasswordConfirmView.vue'
import VerifyEmailView from '../views/VerifyEmailView.vue'
import AboutView from '../views/AboutView.vue'
import ApiTestView from '../views/ApiTestView.vue'
import AccessDeniedView from '../views/AccessDeniedView.vue'
import HomeView from '../views/HomeView.vue'
import CustomersView from '../views/CustomersView.vue'
import CustomerDetailsView from '../views/CustomerDetailsView.vue'
import CustomerComplaintsView from '../views/CustomerComplaintsView.vue'
import VehiclesView from '../views/VehiclesView.vue'
import VehicleDetailsView from '../views/VehicleDetailsView.vue'
import AppointmentsView from '../views/AppointmentsView.vue'
import RepairOrdersView from '../views/RepairOrdersView.vue'
import RepairOrderAssignmentView from '../views/RepairOrderAssignmentView.vue'
import VehicleCheckInsView from '../views/VehicleCheckInsView.vue'
import VehicleCheckInDetailsView from '../views/VehicleCheckInDetailsView.vue'
import InspectionItemsView from '../views/InspectionItemsView.vue'
import VehicleInspectionsView from '../views/VehicleInspectionsView.vue'
import ServicesView from '../views/ServicesView.vue'
import SuppliersView from '../views/SuppliersView.vue'
import PartsBrandsView from '../views/PartsBrandsView.vue'
import PartCategoriesView from '../views/PartCategoriesView.vue'
import PartsPurchaseCreateView from '../views/PartsPurchaseCreateView.vue'
import EmployeesView from '../views/EmployeesView.vue'
import PaymentMethodsView from '../views/PaymentMethodsView.vue'
import MarketingLandingView from '../views/MarketingLandingView.vue'
import GeneralSettingsView from '../views/GeneralSettingsView.vue'
import { isAuthenticated } from '../api/auth.js'
import { readTokenClaims } from '../composables/useCurrentUser.js'
import { PERMISSIONS, hasPermission, resolveEffectivePermissions } from '../permissions.js'
import { isChunkLoadError, reloadOnceForChunkError } from '../utils/chunkReload.js'

const auth = (permission) => ({
  requiresAuth: true,
  ...(permission
    ? { permissions: Array.isArray(permission) ? permission : [permission] }
    : {}),
})

const routes = [
  { path: '/', name: 'landing', component: MarketingLandingView },
  { path: '/dashboard', name: 'home', component: HomeView, meta: auth(PERMISSIONS.DashboardView) },
  {
    path: '/register',
    name: 'register',
    component: RegisterView,
    meta: { guestOnly: true },
  },
  { path: '/login', name: 'login', component: LoginView, meta: { guestOnly: true } },
  {
    path: '/reset-password',
    name: 'reset-password',
    component: ResetPasswordView,
    alias: '/forgot-password',
    meta: { guestOnly: true },
  },
  {
    path: '/reset-password/:token',
    name: 'reset-password-confirm',
    component: ResetPasswordConfirmView,
    meta: { guestOnly: true },
  },
  {
    // Not guestOnly: a signed-in user changing their email opens this link
    // from the email, so it must always load and call POST /auth/verify-email.
    path: '/verify-email',
    name: 'verify-email',
    component: VerifyEmailView,
  },
  { path: '/access-denied', name: 'access-denied', component: AccessDeniedView, meta: auth() },
  { path: '/about', name: 'about', component: AboutView },
  { path: '/api-test', name: 'api-test', component: ApiTestView },
  { path: '/customers', name: 'customers', component: CustomersView, meta: auth(PERMISSIONS.CustomersView) },
  { path: '/customer-complaints', name: 'customer-complaints', component: CustomerComplaintsView, meta: auth(PERMISSIONS.CustomerComplaintsView) },
  { path: '/customers/:id', name: 'customer-details', component: CustomerDetailsView, meta: auth(PERMISSIONS.CustomersView) },
  { path: '/vehicles', name: 'vehicles', component: VehiclesView, meta: auth(PERMISSIONS.VehiclesView) },
  { path: '/vehicles/:id', name: 'vehicle-details', component: VehicleDetailsView, meta: auth(PERMISSIONS.VehiclesView) },
  { path: '/repair-orders', name: 'repair-orders', component: RepairOrdersView, meta: auth(PERMISSIONS.RepairOrdersView) },
  { path: '/repair-orders/:id/assign', name: 'repair-order-assignment', component: RepairOrderAssignmentView, meta: auth(PERMISSIONS.RepairOrdersView) },
  { path: '/repair-orders/:repairOrderId/amendments', name: 'repair-order-amendments', component: () => import('../views/RepairOrderAmendmentsView.vue'), meta: auth(PERMISSIONS.RepairOrderAmendmentsView) },
  { path: '/repair-orders/:repairOrderId/amendment/add', name: 'repair-order-amendment-create', component: () => import('../views/RepairOrderAmendmentCreateView.vue'), meta: auth(PERMISSIONS.RepairOrderAmendmentsManage) },
  { path: '/repair-orders/:repairOrderId/amendment/items', name: 'repair-order-amendment-items', component: () => import('../views/RepairOrderAmendmentItemsView.vue'), meta: auth(PERMISSIONS.RepairOrderAmendmentsManage) },
  { path: '/repair-orders/:repairOrderId/amendment/:amendmentId/edit', name: 'repair-order-amendment-edit', component: () => import('../views/RepairOrderAmendmentItemsView.vue'), meta: auth(PERMISSIONS.RepairOrderAmendmentsManage) },
  { path: '/repair-order-amendments/:id', name: 'repair-order-amendment-details', component: () => import('../views/RepairOrderAmendmentDetailsView.vue'), meta: auth(PERMISSIONS.RepairOrderAmendmentsView) },
  { path: '/appointments', name: 'appointments', component: AppointmentsView, meta: auth(PERMISSIONS.AppointmentsView) },
  { path: '/vehicle-check-ins', name: 'vehicle-check-ins', component: VehicleCheckInsView, meta: auth(PERMISSIONS.VehicleCheckInsView) },
  { path: '/vehicle-check-ins/:id', name: 'vehicle-check-in-details', component: VehicleCheckInDetailsView, meta: auth(PERMISSIONS.VehicleCheckInsView) },
  { path: '/vehicle-inspections', name: 'vehicle-inspections', component: VehicleInspectionsView, meta: auth(PERMISSIONS.InspectionsView) },
  { path: '/inspection-items', name: 'inspection-items', component: InspectionItemsView, meta: auth(PERMISSIONS.InspectionItemsView) },
  { path: '/services', name: 'services', component: ServicesView, meta: auth(PERMISSIONS.ServicesView) },
  { path: '/parts/purchases', name: 'parts-purchases', component: () => import('../views/PartsPurchasesView.vue'), meta: auth(PERMISSIONS.PartsPurchasesView) },
  { path: '/parts/purchases/new', name: 'parts-purchase-create', component: PartsPurchaseCreateView, meta: auth(PERMISSIONS.PartsPurchasesManage) },
  { path: '/parts/stock-movements', name: 'stock-movements', component: () => import('../views/StockMovementsView.vue'), meta: auth(PERMISSIONS.StockMovementsView) },
  { path: '/parts/supplier-parts', name: 'supplier-parts', component: () => import('../views/SupplierPartsView.vue'), meta: auth(PERMISSIONS.SupplierPartsView) },
  { path: '/parts/categories', name: 'part-categories', component: PartCategoriesView, meta: auth(PERMISSIONS.PartCategoriesView) },
  { path: '/parts', name: 'parts', component: PartsBrandsView, meta: auth(PERMISSIONS.PartBrandsView) },
  { path: '/suppliers', name: 'suppliers', component: SuppliersView, meta: auth(PERMISSIONS.SuppliersView) },
  { path: '/employees', name: 'employees', component: EmployeesView, meta: auth(PERMISSIONS.EmployeesView) },
  { path: '/payroll', name: 'payroll', component: () => import('../views/PayrollView.vue'), meta: auth(PERMISSIONS.PayrollView) },
  { path: '/additional-hours', name: 'additional-hours', component: () => import('../views/AdditionalHoursView.vue'), meta: auth(PERMISSIONS.ExtraHoursView) },
  { path: '/payments', name: 'payments', component: () => import('../views/CompletedRepairsPaymentsView.vue'), meta: { ...auth(PERMISSIONS.RepairOrderPaymentsView), title: 'Payments', icon: 'payments' } },
  { path: '/payment-methods', name: 'payment-methods', component: PaymentMethodsView, meta: auth(PERMISSIONS.PaymentMethodsView) },
  {
    path: '/settings',
    name: 'settings',
    component: GeneralSettingsView,
    meta: { ...auth(PERMISSIONS.SettingsView), title: 'Settings', icon: 'settings' },
  },
  { path: '/profile', name: 'profile', component: () => import('../views/ProfileView.vue'), meta: { requiresAuth: true, title: 'My Profile', icon: 'manage_accounts' } },
  { path: '/documentation', name: 'documentation', component: () => import('../components/documentation/DocumentationLayout.vue') },
  { path: '/documentation/:category/:article', name: 'documentation-article', component: () => import('../components/documentation/DocumentationLayout.vue') },
  // Catch-all: redirect to the public landing page.
  { path: '/:pathMatch(.*)*', redirect: '/' },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
})

// If already logged in, keep the user out of login/register;
// otherwise let everyone through (home shows a signed-out state).
router.beforeEach((to) => {
  if (to.path === '/reset-password' && to.query.token) {
    return {
      name: 'reset-password-confirm',
      params: { token: to.query.token },
    }
  }
  if (to.meta.guestOnly && isAuthenticated()) {
    return { name: 'home' }
  }
  const requiresAuth = Boolean(to.meta.requiresAuth || to.meta.permissions?.length)
  if (requiresAuth && !isAuthenticated()) {
    return { name: 'login' }
  }
  if (to.meta.permissions?.length) {
    const claims = readTokenClaims()
    const permissions = resolveEffectivePermissions(claims)
    const context = { role: claims?.role, permissions }
    const allowed = to.meta.permissions.every((permission) => hasPermission(permission, context))
    if (!allowed) return { name: 'access-denied' }
  }
})

// After a new deployment, an already-open tab can try to load a hashed chunk
// that no longer exists. Reload once so the browser fetches the new build.
router.onError((error, to) => {
  if (!isChunkLoadError(error)) return
  reloadOnceForChunkError(to?.fullPath)
})

export default router
