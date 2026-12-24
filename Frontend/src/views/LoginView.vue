<template>
  <AuthLayout
    badge="Welcome back"
    title="Sign in to Motora"
    subtitle="Access your repair orders, dispatch board, and inspections."
  >
    <form class="space-y-space-xl" @submit.prevent="handleLogin">
      <div class="pb-space-md">
        <h2 class="text-headline-md text-on-surface font-semibold">Login</h2>
        <p class="text-body-sm text-on-surface-variant mt-0.5">
          Enter your credentials to continue.
        </p>
        <p class="text-body-sm text-on-surface-variant mt-2">
          Demo account credentials are prefilled for testing.
        </p>
      </div>

      <div class="space-y-space-md">
        <FormField id="email" label="Email Address" icon="mail" type="email" placeholder="you@workshop.com" required autocomplete="email" v-model="form.email" />
        <FormField id="password" label="Password" icon="lock" type="password" placeholder="Your password" required autocomplete="current-password" v-model="form.password" />
        <div class="flex items-center justify-between">
          <label class="flex items-center gap-space-xs text-body-md text-on-surface-variant cursor-pointer">
            <input type="checkbox" v-model="form.remember" class="accent-[#004ac6]" />
            Remember me
          </label>
          <RouterLink to="/reset-password" class="text-headline-sm text-primary hover:underline font-semibold">
            Forgot password?
          </RouterLink>
        </div>
      </div>

      <div class="pt-space-xs">
        <SubmitButton label="Sign In" loading-text="Signing in…" :loading="loading" icon="login" />
      </div>

      <div class="text-center pt-space-xs">
        <span class="text-body-md text-on-surface-variant">Don't have an account?</span>
        <RouterLink to="/register" class="text-headline-sm text-primary hover:underline font-semibold ml-1 inline-flex items-center gap-0.5">
          Create one <span class="material-symbols-outlined text-[14px]">chevron_right</span>
        </RouterLink>
      </div>
    </form>
  </AuthLayout>
</template>

<script setup>
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import AuthLayout from '../components/auth/AuthLayout.vue'
import FormField from '../components/ui/FormField.vue'
import SubmitButton from '../components/ui/SubmitButton.vue'
import { login, toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'

const router = useRouter()

const form = reactive({
  email: 'admin@motora.com',
  password: 'MotoraDemo@2026!',
  remember: true,
})
const loading = ref(false)

async function handleLogin() {
  loading.value = true
  try {
    const data = await login({ email: form.email, password: form.password, remember: form.remember })
    toast.success(data?.message || 'Login successful')
    router.push({ name: 'home' })
  } catch (e) {
    toast.error(toErrorMessage(e, 'Invalid email or password.'))
  } finally {
    loading.value = false
  }
}
</script>
