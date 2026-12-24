<template>
  <AuthLayout
    badge="Email Verification"
    :title="layoutTitle"
    :subtitle="layoutSubtitle"
  >
    <div class="text-center py-space-lg">
      <div v-if="loading" class="mx-auto w-14 h-14">
        <div class="w-full h-full border-4 border-primary border-t-transparent rounded-full animate-spin"></div>
      </div>
      <div v-else-if="success" class="mx-auto w-14 h-14 rounded-2xl bg-tertiary-fixed text-on-tertiary-fixed flex items-center justify-center mb-space-md">
        <span class="material-symbols-outlined text-[28px]">verified</span>
      </div>
      <div v-else class="mx-auto w-14 h-14 rounded-2xl bg-error-container text-on-error-container flex items-center justify-center mb-space-md">
        <span class="material-symbols-outlined text-[28px]">error</span>
      </div>

      <h2 class="text-headline-md text-on-surface font-semibold">
        {{ loading ? 'Verifying...' : success ? 'Email Verified!' : 'Verification Failed' }}
      </h2>
      <p class="text-body-md text-on-surface-variant mt-space-sm">{{ message }}</p>

      <div v-if="!loading" class="pt-space-xl flex flex-col sm:flex-row items-center justify-center gap-space-sm">
        <RouterLink
          v-if="success"
          to="/login"
          class="inline-flex items-center justify-center gap-1 rounded-xl bg-primary text-on-primary px-space-lg py-3 text-body-md font-semibold hover:brightness-110 transition"
        >
          <span class="material-symbols-outlined text-headline-md">login</span>
          Go to Sign In
        </RouterLink>
        <RouterLink
          v-else
          to="/register"
          class="inline-flex items-center justify-center gap-1 rounded-xl bg-primary text-on-primary px-space-lg py-3 text-body-md font-semibold hover:brightness-110 transition"
        >
          <span class="material-symbols-outlined text-headline-md">person_add</span>
          Create Account
        </RouterLink>
        <RouterLink
          to="/login"
          class="inline-flex items-center justify-center gap-1 rounded-xl px-space-lg py-3 text-body-md font-semibold text-primary hover:bg-surface-container transition"
        >
          Back to Sign In
        </RouterLink>
      </div>
    </div>
  </AuthLayout>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import AuthLayout from '../components/auth/AuthLayout.vue'
import { toErrorMessage, verifyEmail } from '../api/auth.js'
import { getAccessToken, isAuthenticated, persistRefreshedTokens } from '../api/tokens.js'
import { readTokenClaims } from '../composables/useCurrentUser.js'
import { toast } from '../composables/useToast.js'

const route = useRoute()
const loading = ref(true)
const success = ref(false)
const message = ref('')

const layoutTitle = computed(() => {
  if (loading.value) return 'Verifying your email...'
  if (success.value) return 'Email verified'
  return 'Verification needed'
})

const layoutSubtitle = computed(() => {
  if (loading.value) return 'Please wait while we verify your account.'
  if (success.value) return 'Your account is ready to use.'
  return 'The link may have expired. Request a new one below.'
})

onMounted(async () => {
  const token = normalizeQueryValue(route.query.token)
  if (!token) {
    loading.value = false
    success.value = false
    message.value = 'Invalid verification link. No token provided.'
    toast.error(message.value)
    return
  }

  try {
    const data = await verifyEmail(token)
    success.value = true
    message.value = data?.message || 'Your email has been verified successfully!'
    adoptVerifiedSession(data)
    toast.success(message.value, { title: 'Success', duration: 6000 })
  } catch (e) {
    success.value = false
    message.value = toErrorMessage(e, 'Email verification failed. The link may be expired or invalid.')
    toast.error(message.value)
  } finally {
    loading.value = false
  }
})

// POST /auth/verify-email returns fresh tokens that carry the email_verified_at
// claim. When the signed-in user confirms the address they just changed, adopt
// them so the rest of the app sees the verified state immediately. Guests are
// left signed out and still log in explicitly.
function adoptVerifiedSession(data) {
  if (!isAuthenticated() || !data?.accessToken) return
  const currentUserId = readTokenClaims(getAccessToken())?.userId
  const verifiedUserId = readTokenClaims(data.accessToken)?.userId
  if (!currentUserId || currentUserId !== verifiedUserId) return
  persistRefreshedTokens({
    accessToken: data.accessToken,
    refreshToken: data.refreshToken,
  })
  window.dispatchEvent(new Event('auth-changed'))
}

function normalizeQueryValue(value) {
  return Array.isArray(value) ? value[0] || '' : String(value || '')
}
</script>