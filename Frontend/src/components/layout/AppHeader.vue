<template>
  <header
    class="w-full bg-surface-container-lowest/80 backdrop-blur-xl shadow-[0_1px_8px_rgba(0,0,0,0.04)] fixed top-0 left-0 right-0 z-50"
  >
    <div class="max-w-7xl mx-auto px-gutter-lg h-16 flex items-center justify-between">
      <RouterLink to="/" class="flex items-center gap-space-md">
        <img
          alt="Motora logo"
          class="h-8 w-8 object-contain"
          src="/favicon.svg"
        />
        <div class="flex items-baseline gap-space-xs">
          <span class="text-headline-sm font-semibold tracking-tight text-on-surface"
            >Motora</span
          >
          <span
            class="text-label-sm uppercase tracking-wider text-primary font-bold px-space-xs py-0.5 rounded bg-surface-container"
            >ERP</span
          >
        </div>
      </RouterLink>
      <div class="flex items-center gap-space-lg">
        <template v-if="authed">
          <RouterLink
            to="/api-test"
            class="text-label-lg text-on-surface-variant hover:text-on-surface transition-colors"
          >
            API test
          </RouterLink>
          <button
            class="text-label-lg text-on-surface-variant hover:text-on-surface transition-colors"
            @click="onLogout"
          >
            Sign out
          </button>
        </template>
        <template v-else>
          <RouterLink
            to="/login"
            class="text-label-lg text-on-surface-variant hover:text-on-surface transition-colors"
          >
            Sign in
          </RouterLink>
          <RouterLink
            to="/register"
            class="text-label-lg text-on-surface-variant hover:text-on-surface transition-colors"
          >
            Register
          </RouterLink>
        </template>
        <a
          class="text-label-lg text-on-surface-variant hover:text-on-surface transition-colors flex items-center gap-space-xs"
          href="#"
        >
          <span class="material-symbols-outlined text-[18px]">help_center</span>
          <span class="hidden md:inline">Support</span>
        </a>
      </div>
    </div>
  </header>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { isAuthenticated, logout } from '../../api/auth.js'
import { toast } from '../../composables/useToast.js'

const router = useRouter()
const authed = ref(isAuthenticated())

function sync() {
  authed.value = isAuthenticated()
}

async function onLogout() {
  try {
    const message = await logout()
    if (message) toast.success(message)
  } catch {
    // Tokens are cleared regardless; don't block sign-out on a failed call.
  } finally {
    sync()
    router.push('/login')
  }
}

onMounted(() => window.addEventListener('auth-changed', sync))
onUnmounted(() => window.removeEventListener('auth-changed', sync))
</script>
