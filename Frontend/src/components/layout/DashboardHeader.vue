<template>
  <header class="fixed inset-x-0 top-0 z-40 flex h-16 items-center justify-between gap-space-md border-b border-outline-variant/40 bg-surface-container-lowest px-space-md sm:px-space-xl lg:left-64">
    <button class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg text-secondary hover:bg-surface-container-low hover:text-on-surface lg:hidden" type="button" aria-label="Open navigation" @click="$emit('open-menu')">
      <span class="material-symbols-outlined text-headline-md">menu</span>
    </button>
    <div class="ml-auto flex shrink-0 items-center gap-space-sm sm:gap-space-md">
      <RouterLink
        v-if="canViewProfile"
        class="flex items-center gap-space-sm rounded-lg border-l border-outline-variant/40 py-1 pl-2 pr-1 transition-colors hover:bg-surface-container-low"
        to="/profile"
        aria-label="Open my profile"
      >
        <span class="flex h-8 w-8 items-center justify-center rounded-full border border-primary/20 bg-primary/10">
          <span class="material-symbols-outlined text-headline-md text-primary" aria-hidden="true">person</span>
        </span>
        <span class="hidden text-left md:block">
          <span class="block text-label-lg font-medium leading-none text-on-surface">{{ displayName }}</span>
          <span v-if="role" class="mt-0.5 block text-label-sm text-secondary">{{ role }}</span>
        </span>
        <span class="material-symbols-outlined text-headline-md text-secondary" aria-hidden="true">chevron_right</span>
      </RouterLink>

      <button
        v-if="canLogout"
        ref="logoutButton"
        class="flex h-9 w-9 items-center justify-center rounded-lg text-secondary transition-colors hover:bg-error-container hover:text-error"
        type="button"
        aria-label="Log out"
        aria-haspopup="dialog"
        :aria-expanded="logoutModalOpen"
        @click="openLogoutModal"
      >
        <span class="material-symbols-outlined text-headline-md" aria-hidden="true">logout</span>
      </button>
    </div>

    <Teleport to="body">
      <div
        v-if="logoutModalOpen"
        class="fixed inset-0 z-[100] flex items-center justify-center bg-inverse-surface/40 p-space-md backdrop-blur-[2px]"
        @click.self="closeLogoutModal"
        @keydown.esc.stop.prevent="closeLogoutModal"
      >
        <section
          class="w-full max-w-md rounded-xl bg-surface-container-lowest shadow-2xl"
          role="alertdialog"
          aria-modal="true"
          aria-labelledby="logout-modal-title"
          aria-describedby="logout-modal-description"
        >
          <header class="flex items-start justify-between border-b border-outline-variant/30 p-space-lg">
            <div class="flex items-start gap-space-sm">
              <span class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg bg-error-container text-on-error-container">
                <span class="material-symbols-outlined text-[20px]" aria-hidden="true">logout</span>
              </span>
              <div>
                <h2 id="logout-modal-title" class="text-headline-md font-semibold text-on-surface">Log out?</h2>
                <p id="logout-modal-description" class="mt-1 text-body-sm text-on-surface-variant">
                  You will be returned to the sign-in page.
                </p>
              </div>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low" type="button" aria-label="Close" :disabled="loggingOut" @click="closeLogoutModal">
              <span class="material-symbols-outlined" aria-hidden="true">close</span>
            </button>
          </header>
          <div class="flex justify-end gap-space-sm p-space-lg">
            <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="loggingOut" @click="closeLogoutModal">
              Cancel
            </button>
            <button
              ref="logoutConfirm"
              class="flex h-9 items-center gap-1.5 rounded-lg bg-error px-space-md text-label-lg text-on-error shadow-sm transition-colors hover:bg-on-error-container disabled:cursor-not-allowed disabled:opacity-50"
              type="button"
              :disabled="loggingOut"
              @click="confirmLogout"
            >
              <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': loggingOut }" aria-hidden="true">{{ loggingOut ? 'progress_activity' : 'logout' }}</span>
              {{ loggingOut ? 'Logging out…' : 'Log out' }}
            </button>
          </div>
        </section>
      </div>
    </Teleport>
  </header>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useCurrentUser } from '../../composables/useCurrentUser.js'
import { logout } from '../../api/auth.js'
import { toast } from '../../composables/useToast.js'
import { PERMISSIONS } from '../../permissions.js'

defineEmits(['open-menu'])

const router = useRouter()
// The header never requests /users/me; it shows the shared state once the
// profile page has loaded it, with the role read straight from the token.
const { fullName, role, hasPermission } = useCurrentUser()
const displayName = computed(() => fullName.value || 'My Profile')
const canViewProfile = computed(() => hasPermission(PERMISSIONS.AccountViewOwnProfile))
const canLogout = computed(() => hasPermission(PERMISSIONS.AccountLogout))

const logoutModalOpen = ref(false)
const loggingOut = ref(false)
const logoutButton = ref(null)
const logoutConfirm = ref(null)

async function openLogoutModal() {
  logoutModalOpen.value = true
  await nextTick()
  logoutConfirm.value?.focus()
}

function closeLogoutModal() {
  if (loggingOut.value) return
  logoutModalOpen.value = false
  logoutButton.value?.focus()
}

async function confirmLogout() {
  if (!canLogout.value || loggingOut.value) return
  loggingOut.value = true
  try {
    const message = await logout()
    if (message) toast.success(message)
  } catch {
    // Tokens are cleared even when the revoke call fails; sign-out continues.
  } finally {
    loggingOut.value = false
    logoutModalOpen.value = false
    router.push('/login')
  }
}

onBeforeUnmount(() => {
  logoutModalOpen.value = false
})
</script>
