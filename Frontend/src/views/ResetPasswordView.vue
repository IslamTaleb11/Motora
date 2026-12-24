<template>
  <AuthLayout
    badge="Account recovery"
    title="Reset your password"
    subtitle="Enter your account email and we'll send you a reset link."
  >
    <form class="space-y-space-xl" @submit.prevent="handleReset">
      <div class="pb-space-md">
        <h2 class="text-headline-md text-on-surface font-semibold">Forgot password?</h2>
        <p class="text-body-sm text-on-surface-variant mt-0.5">
          No worries — it happens to the best of us.
        </p>
      </div>

      <div class="space-y-space-md">
        <FormField id="email" label="Email Address" icon="mail" type="email" placeholder="you@workshop.com" required autocomplete="email" v-model="form.email" />
      </div>

      <div class="pt-space-xs">
        <SubmitButton
          :label="submitLabel"
          loading-text="Sending…"
          :loading="loading"
          :disabled="cooldownSeconds > 0"
          icon="mail"
        />
      </div>

      <p v-if="cooldownSeconds > 0" class="text-body-sm text-on-surface-variant text-center">
        You can request another reset link in {{ cooldownDisplay }}.
      </p>

      <div class="text-center pt-space-xs flex items-center justify-center gap-space-md">
        <RouterLink to="/login" class="text-headline-sm text-primary hover:underline font-semibold inline-flex items-center gap-0.5">
          <span class="material-symbols-outlined text-[14px]">chevron_left</span> Back to Sign In
        </RouterLink>
        <span class="text-outline-variant">•</span>
        <RouterLink to="/register" class="text-headline-sm text-primary hover:underline font-semibold">
          Create account
        </RouterLink>
      </div>
    </form>
  </AuthLayout>
</template>

<script setup>
import { computed, onBeforeUnmount, reactive, ref } from 'vue'
import AuthLayout from '../components/auth/AuthLayout.vue'
import FormField from '../components/ui/FormField.vue'
import SubmitButton from '../components/ui/SubmitButton.vue'
import { requestPasswordReset, toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'

const form = reactive({ email: '' })
const loading = ref(false)
const cooldownSeconds = ref(0)
let cooldownTimer = null

const cooldownDisplay = computed(() => {
  const minutes = Math.floor(cooldownSeconds.value / 60)
  const seconds = cooldownSeconds.value % 60
  return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`
})

const submitLabel = computed(() => {
  if (cooldownSeconds.value > 0) return `Resend available in ${cooldownDisplay.value}`
  return 'Send reset link'
})

async function handleReset() {
  loading.value = true
  try {
    const data = await requestPasswordReset(form.email)
    toast.success(data?.message || 'Reset link sent. Check your email.')
    startCooldown()
  } catch (e) {
    toast.error(toErrorMessage(e, 'Could not send reset link. Please try again.'))
  } finally {
    loading.value = false
  }
}

function startCooldown() {
  clearCooldownTimer()
  cooldownSeconds.value = 60
  cooldownTimer = setInterval(() => {
    if (cooldownSeconds.value <= 1) {
      cooldownSeconds.value = 0
      clearCooldownTimer()
      return
    }
    cooldownSeconds.value -= 1
  }, 1000)
}

function clearCooldownTimer() {
  if (cooldownTimer) {
    clearInterval(cooldownTimer)
    cooldownTimer = null
  }
}

onBeforeUnmount(clearCooldownTimer)
</script>
