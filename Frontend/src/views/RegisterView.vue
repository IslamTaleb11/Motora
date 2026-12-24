<template>
  <AuthLayout
    badge="Workshop Management Platform"
    title="Create your Motora account"
    subtitle="Create an account to manage repair orders, inspections, and workshop operations."
  >
    <div v-if="verificationSent" class="text-center py-space-lg">
      <div class="mx-auto w-14 h-14 rounded-2xl bg-tertiary-fixed text-on-tertiary-fixed flex items-center justify-center mb-space-md">
        <span class="material-symbols-outlined text-[28px]">mark_email_read</span>
      </div>
      <h2 class="text-headline-md text-on-surface font-semibold">Check your email</h2>
      <p class="text-body-md text-on-surface-variant mt-space-sm">
        Email verification was sent to your email
        <span v-if="registeredEmail" class="font-semibold text-on-surface break-all">{{ registeredEmail }}</span>.
        Please check your inbox and follow the link to verify your account.
      </p>
      <p v-if="serverMessage" class="text-body-sm text-on-surface-variant mt-space-xs">
        {{ serverMessage }}
      </p>
      <div class="mt-space-2xl text-left border-t border-outline-variant/40 pt-space-xl max-w-lg mx-auto">
        <h3 class="text-headline-sm text-on-surface font-semibold">Need another verification link?</h3>
        <p class="text-body-sm text-on-surface-variant mt-1">
          Tap resend to send a new verification email to
          <span v-if="registeredEmail" class="font-semibold text-on-surface break-all">{{ registeredEmail }}</span>.
          You can request a new link once every minute.
        </p>

        <div class="mt-space-md space-y-space-md">
          <button
            type="button"
            class="w-full inline-flex items-center justify-center gap-2 rounded-lg bg-primary-container hover:bg-primary text-on-primary text-headline-sm font-semibold shadow-md hover:shadow-lg transition-all disabled:opacity-70 disabled:cursor-not-allowed px-space-lg py-3"
            :disabled="resendLoading || cooldownSeconds > 0"
            @click="handleResendVerification"
          >
            <span v-if="resendLoading" class="material-symbols-outlined animate-spin text-headline-md">progress_activity</span>
            <span>{{ resendButtonLabel }}</span>
            <span v-if="!resendLoading" class="material-symbols-outlined text-headline-md">mail</span>
          </button>

          <p class="text-body-sm text-on-surface-variant text-center">
            <span v-if="cooldownSeconds > 0">You can request another link in {{ cooldownDisplay }}.</span>
            <span v-else>Tap resend to receive a new verification email.</span>
          </p>
        </div>
      </div>
      <div class="pt-space-xl flex flex-col sm:flex-row items-center justify-center gap-space-sm">
        <RouterLink
          to="/login"
          class="inline-flex items-center justify-center gap-1 rounded-xl bg-primary text-on-primary px-space-lg py-3 text-body-md font-semibold hover:brightness-110 transition"
        >
          <span class="material-symbols-outlined text-headline-md">login</span>
          Go to Sign In
        </RouterLink>
        <button
          type="button"
          class="inline-flex items-center justify-center gap-1 rounded-xl px-space-lg py-3 text-body-md font-semibold text-primary hover:bg-surface-container transition"
          @click="resetForm"
        >
          Register another account
        </button>
      </div>
    </div>

    <form v-else class="space-y-space-xl" @submit.prevent="handleRegister">
      <div class="pb-space-md">
        <h2 class="text-headline-md text-on-surface font-semibold">Account Information</h2>
        <p class="text-body-sm text-on-surface-variant mt-0.5">
          Please provide your details below to register.
        </p>
      </div>

      <div class="space-y-space-md">
        <div class="grid grid-cols-1 sm:grid-cols-2 gap-space-md">
          <FormField id="firstName" label="First Name" icon="person" placeholder="David" required autocomplete="given-name" v-model="form.firstName" />
          <FormField id="lastName" label="Last Name" icon="person" placeholder="Miller" required autocomplete="family-name" v-model="form.lastName" />
        </div>

        <div class="grid grid-cols-1 sm:grid-cols-2 gap-space-md">
          <FormField id="birthDate" label="Birth Date" type="date" required autocomplete="bday" v-model="form.birthDate" />
          <FormField id="phone" label="Phone Number" icon="call" type="tel" placeholder="+1 (555) 438-9201" required autocomplete="tel" mono v-model="form.phone" />
        </div>

        <FormField id="email" label="Email Address" icon="mail" type="email" placeholder="david.miller@example.com" required autocomplete="email" v-model="form.email" />

        <FormField id="address" label="Address" icon="home_pin" placeholder="742 Industrial Pkwy, Suite 100, Austin, TX 78701" required autocomplete="street-address" v-model="form.address" />

        <div class="grid grid-cols-1 sm:grid-cols-2 gap-space-md">
          <FormField id="password" label="Password" icon="lock" type="password" placeholder="At least 8 characters" required autocomplete="new-password" v-model="form.password" :error="passwordError" />
          <FormField id="confirmPassword" label="Confirm Password" icon="lock_reset" type="password" placeholder="Re-enter password" required autocomplete="new-password" v-model="form.confirmPassword" />
        </div>
      </div>

      <div class="pt-space-xs">
        <SubmitButton label="Create Account" loading-text="Setting up shop floor…" :loading="loading" />
      </div>

      <div class="text-center pt-space-xs">
        <span class="text-body-md text-on-surface-variant">Already have an account?</span>
        <RouterLink to="/login" class="text-headline-sm text-primary hover:underline font-semibold ml-1 inline-flex items-center gap-0.5">
          Sign In <span class="material-symbols-outlined text-[14px]">chevron_right</span>
        </RouterLink>
      </div>
    </form>
  </AuthLayout>
</template>

<script setup>
import { reactive, ref, computed, onBeforeUnmount } from 'vue'
import AuthLayout from '../components/auth/AuthLayout.vue'
import FormField from '../components/ui/FormField.vue'
import SubmitButton from '../components/ui/SubmitButton.vue'
import { register, resendVerification, toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'

const form = reactive({
  firstName: '',
  lastName: '',
  birthDate: '',
  phone: '',
  email: '',
  address: '',
  password: '',
  confirmPassword: '',
})

const loading = ref(false)
const verificationSent = ref(false)
const registeredEmail = ref('')
const serverMessage = ref('')
const resendLoading = ref(false)
const cooldownSeconds = ref(0)
let cooldownTimer = null

const resendButtonLabel = computed(() => {
  if (resendLoading.value) return 'Sending…'
  if (cooldownSeconds.value > 0) return `Resend available in ${cooldownDisplay.value}`
  return 'Resend verification link'
})

const cooldownDisplay = computed(() => {
  const minutes = Math.floor(cooldownSeconds.value / 60)
  const seconds = cooldownSeconds.value % 60
  return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`
})

const passwordError = computed(() => {
  if (form.confirmPassword && form.password !== form.confirmPassword) {
    return 'Passwords do not match.'
  }
  return ''
})

async function handleRegister() {
  if (passwordError.value) {
    toast.error('Passwords do not match.')
    return
  }
  loading.value = true
  try {
    const data = await register({
      firstName: form.firstName,
      lastName: form.lastName,
      email: form.email,
      password: form.password,
      birthDate: form.birthDate,
      address: form.address,
      phone: form.phone,
    })
    registeredEmail.value = form.email
    serverMessage.value = data?.message || ''
    verificationSent.value = true
    toast.success(
      data?.message || `Email verification was sent to ${form.email}`,
      { title: 'Check your email', duration: 6000 },
    )
  } catch (e) {
    toast.error(toErrorMessage(e, 'Registration failed. Please try again.'))
  } finally {
    loading.value = false
  }
}

onBeforeUnmount(() => {
  clearCooldownTimer()
})

function clearCooldownTimer() {
  if (cooldownTimer) {
    clearInterval(cooldownTimer)
    cooldownTimer = null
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

async function handleResendVerification() {
  if (!registeredEmail.value) {
    toast.error('Missing registration email. Please register again.')
    return
  }

  resendLoading.value = true
  try {
    const res = await resendVerification(registeredEmail.value)
    toast.success(res?.message || 'Verification email sent.', {
      title: 'Check your email',
      duration: 6000,
    })
    startCooldown()
  } catch (e) {
    toast.error(toErrorMessage(e, 'Could not resend verification email. Please try again.'))
  } finally {
    resendLoading.value = false
  }
}

function resetForm() {
  clearCooldownTimer()
  verificationSent.value = false
  registeredEmail.value = ''
  serverMessage.value = ''
  resendLoading.value = false
  cooldownSeconds.value = 0
  form.firstName = ''
  form.lastName = ''
  form.birthDate = ''
  form.phone = ''
  form.email = ''
  form.address = ''
  form.password = ''
  form.confirmPassword = ''
}
</script>
