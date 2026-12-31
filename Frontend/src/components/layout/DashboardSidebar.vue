<template>
  <aside
    class="fixed inset-y-0 left-0 z-50 flex w-64 -translate-x-full flex-col justify-between border-r border-outline-variant/40 bg-surface-container-lowest transition-transform lg:translate-x-0"
    :class="{ 'translate-x-0': mobileOpen }"
  >
    <div class="flex min-h-0 flex-1 flex-col">
      <div class="flex h-16 items-center justify-between border-b border-outline-variant/30 px-space-lg">
        <RouterLink :to="brandTarget" class="flex items-center gap-space-sm" @click="closeMobile">
          <img alt="Motora logo" class="h-8 w-8 object-contain" src="/favicon.svg" />
          <div class="flex flex-col">
            <span class="text-headline-sm font-semibold leading-none tracking-tight text-on-surface">Motora</span>
            <span class="mt-0.5 text-label-sm font-semibold uppercase tracking-widest text-secondary">Workshop ERP</span>
          </div>
        </RouterLink>
        <span class="rounded bg-surface-container px-1.5 py-0.5 text-label-sm font-semibold uppercase tracking-wider text-secondary">Pro</span>
      </div>

      <nav ref="navigationElement" class="flex-1 space-y-0.5 overflow-y-auto px-space-sm py-space-sm" aria-label="Main navigation">
        <template v-for="item in visibleNavigation" :key="item.label">
          <div v-if="item.children" class="space-y-1">
            <button
              :aria-expanded="expandedGroups[item.key]"
              :aria-controls="`${item.key}-submenu`"
              type="button"
              class="group flex items-center justify-between rounded-lg px-space-sm py-2 transition-colors"
              :class="isActive(item) ? 'bg-primary font-medium text-on-primary' : 'text-on-surface-variant hover:bg-surface-container-low hover:text-on-surface'"
              @click="expandedGroups[item.key] = !expandedGroups[item.key]"
            >
              <span class="flex items-center gap-space-md">
                <span class="material-symbols-outlined text-headline-md" :class="isActive(item) ? 'text-on-primary' : 'text-secondary group-hover:text-on-surface'">{{ item.icon }}</span>
                <span class="text-label-lg">{{ item.label }}</span>
              </span>
              <span class="material-symbols-outlined text-headline-sm" :class="isActive(item) ? 'text-on-primary' : 'text-secondary'">
                {{ expandedGroups[item.key] ? 'expand_less' : 'expand_more' }}
              </span>
            </button>

            <div
              v-if="expandedGroups[item.key]"
              :id="`${item.key}-submenu`"
              class="ml-7 space-y-1 border-l border-outline-variant/40 pl-3"
            >
              <RouterLink
                v-for="child in visibleChildren(item)"
                :key="child.label"
                :to="child.to"
                class="flex items-center rounded-md px-space-sm py-1.5 text-label-md transition-colors"
                :class="isSubItemActive(child) ? 'bg-surface-container text-primary' : 'text-secondary hover:bg-surface-container-low hover:text-on-surface'"
                @click="closeMobile"
              >
                {{ child.label }}
              </RouterLink>
            </div>
          </div>

          <RouterLink
            v-else
            :to="item.to"
            class="group flex items-center justify-between rounded-lg px-space-sm py-2 transition-colors"
            :class="isActive(item) ? 'bg-primary font-medium text-on-primary' : 'text-on-surface-variant hover:bg-surface-container-low hover:text-on-surface'"
            @click="closeMobile"
          >
            <span class="flex items-center gap-space-md">
              <span class="material-symbols-outlined text-headline-md" :class="isActive(item) ? 'text-on-primary' : 'text-secondary group-hover:text-on-surface'">{{ item.icon }}</span>
              <span class="text-label-lg">{{ item.label }}</span>
            </span>
          </RouterLink>
        </template>
      </nav>
    </div>

    <div class="space-y-space-md border-t border-outline-variant/30 bg-surface-container-lowest p-space-md">
      <div class="flex items-center justify-between px-1">
        <RouterLink class="flex items-center gap-1.5 text-label-md text-secondary transition-colors hover:text-on-surface" to="/documentation" @click="closeMobile"><span class="material-symbols-outlined text-headline-sm">help</span>Support &amp; Docs</RouterLink>
        <span class="text-label-sm text-outline">v1.0.0</span>
      </div>
    </div>
  </aside>
</template>

<script setup>
import { computed, nextTick, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { useCurrentUser } from '../../composables/useCurrentUser.js'
import { PERMISSIONS } from '../../permissions.js'

defineProps({ mobileOpen: Boolean })
const emit = defineEmits(['close'])
const route = useRoute()
const { hasPermission } = useCurrentUser()
const navigationElement = ref(null)
const brandTarget = computed(() => {
  if (hasPermission(PERMISSIONS.DashboardView)) return '/dashboard'
  if (hasPermission(PERMISSIONS.AccountViewOwnProfile)) return '/profile'
  return '/access-denied'
})

const navigation = [
  { label: 'Dashboard', icon: 'dashboard', to: '/dashboard', permission: PERMISSIONS.DashboardView },
  {
    key: 'customers',
    label: 'Customers',
    icon: 'group',
    children: [
      { label: 'Customers', to: '/customers', matchChildren: true, permission: PERMISSIONS.CustomersView },
      { label: 'Customer Complaints', to: '/customer-complaints', permission: PERMISSIONS.CustomerComplaintsView },
    ],
  },
  {
    key: 'vehicles',
    label: 'Vehicles',
    icon: 'directions_car',
    children: [
      { label: 'Vehicles', to: '/vehicles', matchChildren: true, permission: PERMISSIONS.VehiclesView },
      { label: 'Vehicle Check-Ins', to: '/vehicle-check-ins', matchChildren: true, permission: PERMISSIONS.VehicleCheckInsView },
      { label: 'Vehicle Inspections', to: '/vehicle-inspections', permission: PERMISSIONS.InspectionsView },
      { label: 'Inspection Items', to: '/inspection-items', permission: PERMISSIONS.InspectionItemsView },
    ],
  },
  {
    key: 'workshop',
    label: 'Workshop',
    icon: 'build_circle',
    children: [
      { label: 'Appointments', to: '/appointments', permission: PERMISSIONS.AppointmentsView },
      { label: 'Repair Orders', to: '/repair-orders', matchChildren: true, permission: PERMISSIONS.RepairOrdersView },
      { label: 'Additional Hours', to: '/additional-hours', permission: PERMISSIONS.ExtraHoursView },
      { label: 'Services', to: '/services', permission: PERMISSIONS.ServicesView },
    ],
  },
  {
    key: 'inventory',
    label: 'Inventory',
    icon: 'inventory_2',
    children: [
      { label: 'Part Brands', to: '/parts', permission: PERMISSIONS.PartBrandsView },
      { label: 'Part Categories', to: '/parts/categories', permission: PERMISSIONS.PartCategoriesView },
      { label: 'Supplier Parts', to: '/parts/supplier-parts', permission: PERMISSIONS.SupplierPartsView },
      { label: 'Stock Movements', to: '/parts/stock-movements', permission: PERMISSIONS.StockMovementsView },
      { label: 'Part Purchases', to: '/parts/purchases', permission: PERMISSIONS.PartsPurchasesView },
      { label: 'New Part Purchase', to: '/parts/purchases/new', permission: PERMISSIONS.PartsPurchasesCreate },
      { label: 'Suppliers', to: '/suppliers', permission: PERMISSIONS.SuppliersView },
    ],
  },
  {
    key: 'finance',
    label: 'Finance',
    icon: 'payments',
    children: [
      { label: 'Completed Repairs & Payments', to: '/payments', permission: PERMISSIONS.RepairOrderPaymentsView },
      { label: 'Payment Methods', to: '/payment-methods', permission: PERMISSIONS.PaymentMethodsView },
    ],
  },
  {
    key: 'administration',
    label: 'Administration',
    icon: 'admin_panel_settings',
    children: [
      { label: 'My Profile', to: '/profile', permission: PERMISSIONS.AccountViewOwnProfile },
      { label: 'Employees', to: '/employees', permission: PERMISSIONS.EmployeesView },
      { label: 'Employee Payroll', to: '/payroll', permission: PERMISSIONS.PayrollView },
      { label: 'Settings', to: '/settings', permission: PERMISSIONS.SettingsView },
    ],
  },
]

const visibleNavigation = computed(() => navigation
  .map((item) => {
    if (!item.children) {
      return !item.permission || hasPermission(item.permission) ? item : null
    }
    const children = visibleChildren(item)
    return children.length ? { ...item, children } : null
  })
  .filter(Boolean))

const expandedGroups = ref(Object.fromEntries(
  navigation
    .filter((item) => item.children)
    .map((item) => [item.key, true]),
))

function isActive(item) {
  if (!item) return false

  if (item.children) {
    return item.children.some(isSubItemActive)
  }

  return route.path === item.to || (item.matchChildren && route.path.startsWith(`${item.to}/`))
}

function isSubItemActive(item) {
  return route.path === item.to || (item.matchChildren && route.path.startsWith(`${item.to}/`))
}

function visibleChildren(item) {
  return item.children.filter((child) => !child.permission || hasPermission(child.permission))
}

watch(() => route.path, async () => {
  const activeGroup = visibleNavigation.value.find((item) => item.children && isActive(item))
  if (activeGroup) expandedGroups.value[activeGroup.key] = true

  await nextTick()
  const nav = navigationElement.value
  const activeLink = nav?.querySelector('[aria-current="page"]')
  if (!nav || !activeLink) return

  const navBounds = nav.getBoundingClientRect()
  const linkBounds = activeLink.getBoundingClientRect()
  if (linkBounds.top < navBounds.top) {
    nav.scrollTop -= navBounds.top - linkBounds.top
  } else if (linkBounds.bottom > navBounds.bottom) {
    nav.scrollTop += linkBounds.bottom - navBounds.bottom
  }
}, { immediate: true, flush: 'post' })

function closeMobile() {
  emit('close')
}
</script>
