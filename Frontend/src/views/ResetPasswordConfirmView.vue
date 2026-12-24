<template>
  <AuthLayout
    badge="Account recovery"
    title="Create a new password"
    subtitle="Choose a strong password to secure your Motora account."
  >
    <form class="space-y-space-xl" @submit.prevent="handleResetPassword">
      <div class="pb-space-md">
        <h2 class="text-headline-md text-on-surface font-semibold">New password</h2>
        <p class="text-body-sm text-on-surface-variant mt-0.5">
          Enter your new password below, then confirm it to finish resetting your account.
        </p>
      </div>

      <div class="space-y-space-md">
        <FormField
          id="password"
          label="New Password"
          icon="lock"
          type="password"
          placeholder="At least 8 characters"
          required
          autocomplete="new-password"
          v-model="form.password"
          :error="passwordError"
        />
        <FormField
          id="confirmPassword"
          label="Confirm New Password"
          icon="lock_reset"
          type="password"
          placeholder="Re-enter your password"
          required
          autocomplete="new-password"
          v-model="form.confirmPassword"
        />
      </div>

      <div class="pt-space-xs">
        <SubmitButton label="Update password" loading-text="Updating…" :loading="loading" icon="lock_reset" />
      </div>

      <div class="text-center pt-space-xs">
        <RouterLink to="/login" class="text-headline-sm text-primary hover:underline font-semibold inline-flex items-center gap-0.5">
          <span class="material-symbols-outlined text-[14px]">chevron_left</span> Back to Sign In
        </RouterLink>
      </div>
    </form>
  </AuthLayout>
</template>

<script setup>
import { computed, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AuthLayout from '../components/auth/AuthLayout.vue'
import FormField from '../components/ui/FormField.vue'
import SubmitButton from '../components/ui/SubmitButton.vue'
import { resetPassword, toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'

const route = useRoute()
const router = useRouter()
const form = reactive({ password: '', confirmPassword: '' })
const loading = ref(false)

const passwordError = computed(() => {
  if (form.confirmPassword && form.password !== form.confirmPassword) {
    return 'Passwords do not match.'
  }
  return ''
})

async function handleResetPassword() {
  if (!route.params.token) {
    toast.error('This reset link is missing its token. Please request a new one.')
    return
  }
  if (passwordError.value) {
    toast.error('Passwords do not match.')
    return
  }

  loading.value = true
  try {
    const data = await resetPassword({
      token: route.params.token,
      password: form.password,
    })
    toast.success(data?.message || 'Password reset successful. You can now sign in.')
    router.push('/login')
  } catch (e) {
    toast.error(toErrorMessage(e, 'Could not reset your password. Please request a new link.'))
  } finally {
    loading.value = false
  }
}
</script>
