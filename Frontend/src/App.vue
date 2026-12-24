<template>
  <div v-if="isDocumentationRoute" class="min-h-screen bg-background text-on-surface antialiased">
    <RouterView />
  </div>
  <div v-else-if="isDashboardRoute" class="min-h-screen bg-background text-on-surface antialiased">
    <DashboardSidebar :mobile-open="mobileMenuOpen" @close="mobileMenuOpen = false" />
    <div v-if="mobileMenuOpen" class="fixed inset-0 z-40 bg-inverse-surface/30 lg:hidden" @click="mobileMenuOpen = false"></div>
    <DashboardHeader @open-menu="mobileMenuOpen = true" />
    <main class="min-h-screen pt-16 lg:pl-64">
      <RouterView />
    </main>
    <ToastHost />
  </div>
  <div v-else-if="isMarketingRoute" class="min-h-screen bg-background text-on-surface antialiased">
    <RouterView />
  </div>
  <div v-else class="flex min-h-screen flex-col justify-between bg-background text-on-surface antialiased">
    <AppHeader />
    <main class="flex w-full flex-1 flex-col bg-background pt-16">
      <RouterView />
    </main>
    <AppFooter />
    <ToastHost />
  </div>
</template>

<script setup>
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppHeader from './components/layout/AppHeader.vue'
import AppFooter from './components/layout/AppFooter.vue'
import DashboardHeader from './components/layout/DashboardHeader.vue'
import DashboardSidebar from './components/layout/DashboardSidebar.vue'
import ToastHost from './components/ui/ToastHost.vue'
import { isAuthenticated } from './api/tokens.js'

const route = useRoute()
const router = useRouter()
const mobileMenuOpen = ref(false)

function handleForbidden() {
  if (!isAuthenticated()) return
  if (route.name === 'access-denied' || route.meta.guestOnly) return
  router.push({ name: 'access-denied' })
}

onMounted(() => window.addEventListener('api-forbidden', handleForbidden))
onUnmounted(() => window.removeEventListener('api-forbidden', handleForbidden))
const isDocumentationRoute = computed(() => route.path.startsWith('/documentation'))
const isMarketingRoute = computed(() => route.name === 'landing')
const isDashboardRoute = computed(() => (
  route.path === '/dashboard'
  || route.path.startsWith('/customers')
  || route.path.startsWith('/customer-complaints')
  || route.path.startsWith('/vehicles')
  || route.path.startsWith('/vehicle-check-ins')
  || route.path.startsWith('/vehicle-inspections')
  || route.path.startsWith('/inspection-items')
  || route.path.startsWith('/services')
  || route.path.startsWith('/parts')
  || route.path.startsWith('/repair-orders')
  || route.path.startsWith('/repair-order-amendments')
  || route.path.startsWith('/additional-hours')
  || ['/appointments', '/suppliers', '/employees', '/payroll', '/payments', '/payment-methods', '/settings', '/profile'].includes(route.path)
))
</script>
