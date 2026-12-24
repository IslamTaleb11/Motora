<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div class="mb-space-xl flex flex-col gap-space-sm">
      <nav class="flex items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <RouterLink class="flex items-center gap-1 transition-colors hover:text-primary" to="/dashboard">
          <span class="material-symbols-outlined text-[15px]">home</span>
          Dashboard
        </RouterLink>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span>Administration</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">My Profile</span>
      </nav>

      <div class="flex flex-col justify-between gap-space-md md:flex-row md:items-center">
        <div>
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">My Profile</h1>
          <p class="mt-0.5 max-w-3xl text-body-md text-on-surface-variant">
            Manage your personal information and account security.
          </p>
        </div>
        <button
          class="flex h-9 items-center gap-space-xs self-start rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-60 md:self-auto"
          type="button"
          :disabled="loading"
          @click="load(true)"
        >
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': loading }">{{ loading ? 'progress_activity' : 'refresh' }}</span>
          {{ loading ? 'Loading…' : 'Refresh' }}
        </button>
      </div>
    </div>

    <p v-if="error" class="mb-space-lg flex flex-wrap items-center justify-between gap-space-sm rounded-xl bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span class="flex items-start gap-space-sm">
        <span class="material-symbols-outlined mt-0.5 text-[18px]">error</span>
        {{ error }}
      </span>
      <button class="shrink-0 font-semibold underline" type="button" :disabled="loading" @click="load(true)">Retry</button>
    </p>

    <div
      v-if="needsEmailVerification"
      class="mb-space-lg flex flex-wrap items-start justify-between gap-space-sm rounded-xl px-space-md py-space-sm text-body-sm"
      :class="verificationNotice?.sent ? 'bg-emerald-50 text-emerald-800' : verificationNotice ? 'bg-amber-50 text-amber-800' : 'bg-secondary-container text-on-secondary-container'"
      role="status"
    >
      <span class="flex items-start gap-space-sm">
        <span class="material-symbols-outlined mt-0.5 text-[18px]" aria-hidden="true">{{ verificationNotice?.sent ? 'mark_email_unread' : 'forward_to_inbox' }}</span>
        <span>
          <template v-if="verificationNotice?.sent">
            Your profile was updated. A verification link was sent to
            <strong class="font-semibold">{{ verificationTarget }}</strong>, and the account stays unverified until you confirm the new address.
          </template>
          <template v-else-if="verificationNotice">
            Your profile was updated, but the verification email to
            <strong class="font-semibold">{{ verificationTarget }}</strong> could not be sent.
          </template>
          <template v-else>
            <strong class="font-semibold">{{ verificationTarget || 'Your email address' }}</strong> is not verified yet. Confirm the link in your inbox, or send a new verification email.
          </template>
        </span>
      </span>
      <button
        class="flex shrink-0 items-center gap-1 rounded-lg bg-surface-container-lowest px-space-sm py-1 font-semibold shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-50"
        type="button"
        :disabled="resendingVerification"
        @click="resendProfileVerification()"
      >
        <span class="material-symbols-outlined text-[16px]" :class="{ 'animate-spin': resendingVerification }" aria-hidden="true">{{ resendingVerification ? 'progress_activity' : 'send' }}</span>
        {{ resendButtonLabel }}
      </button>
    </div>

    <div class="grid grid-cols-1 gap-space-lg xl:grid-cols-12">
      <!-- Personal information -->
      <section class="rounded-xl bg-surface-container-lowest shadow-sm xl:col-span-7" aria-labelledby="personal-title">
        <header class="flex items-center gap-space-sm border-b border-outline-variant/20 bg-surface-container-low p-space-md">
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
            <span class="material-symbols-outlined text-[18px]" aria-hidden="true">badge</span>
          </span>
          <div>
            <h2 id="personal-title" class="text-headline-sm font-semibold text-on-surface">Personal Information</h2>
            <p class="text-label-sm text-outline">Your name and the email address on the account.</p>
          </div>
        </header>

        <form class="flex flex-col gap-space-md p-space-lg" novalidate @submit.prevent="saveProfile">
          <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
            <label v-for="field in personalFields" :key="field.key" class="block text-label-md font-semibold text-on-surface" :class="{ 'sm:col-span-2': field.key === 'email' }">
              {{ field.label }}
              <input
                v-model.trim="personalForm[field.key]"
                class="mt-1 h-9 w-full rounded-lg bg-surface-container-low px-space-sm text-body-sm font-normal text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
                :type="field.type"
                :maxlength="255"
                :autocomplete="field.autocomplete"
                :placeholder="field.placeholder"
                :aria-invalid="Boolean(touchedPersonal[field.key] && personalErrors[field.key])"
                :aria-describedby="touchedPersonal[field.key] && personalErrors[field.key] ? `profile-${field.key}-error` : undefined"
                @blur="touchedPersonal[field.key] = true"
              />
              <span v-if="touchedPersonal[field.key] && personalErrors[field.key]" :id="`profile-${field.key}-error`" class="mt-1 block text-label-sm font-normal text-error">{{ personalErrors[field.key] }}</span>
            </label>
          </div>

          <div class="flex flex-wrap items-center justify-between gap-space-sm">
            <p class="text-label-sm text-outline">Changing your email sends a verification link to the new address.</p>
            <div class="flex shrink-0 items-center gap-space-sm">
              <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:cursor-not-allowed disabled:opacity-50" type="button" :disabled="saving" @click="resetPersonalForm">
                Cancel
              </button>
              <button
                class="flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
                type="submit"
                :disabled="saving || loading"
              >
                <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': saving }" aria-hidden="true">{{ saving ? 'progress_activity' : 'save' }}</span>
                {{ saving ? 'Saving…' : 'Save Changes' }}
              </button>
            </div>
          </div>
        </form>
      </section>

      <!-- Change password -->
      <section class="rounded-xl bg-surface-container-lowest shadow-sm xl:col-span-5" aria-labelledby="password-title">
        <header class="flex items-center gap-space-sm border-b border-outline-variant/20 bg-surface-container-low p-space-md">
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
            <span class="material-symbols-outlined text-[18px]" aria-hidden="true">lock</span>
          </span>
          <div>
            <h2 id="password-title" class="text-headline-sm font-semibold text-on-surface">Change Password</h2>
            <p class="text-label-sm text-outline">Use your current password to set a new one.</p>
          </div>
        </header>

        <form class="flex flex-col gap-space-md p-space-lg" novalidate @submit.prevent="savePassword">
          <label v-for="field in passwordFields" :key="field.key" class="block text-label-md font-semibold text-on-surface">
            {{ field.label }}
            <span class="relative mt-1 block">
              <input
                v-model="passwordForm[field.key]"
                class="h-9 w-full rounded-lg bg-surface-container-low pl-space-sm pr-10 text-body-sm font-normal text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary-container/20"
                :type="passwordVisible[field.key] ? 'text' : 'password'"
                :autocomplete="field.autocomplete"
                :placeholder="field.placeholder"
                :aria-invalid="Boolean(touchedPassword[field.key] && passwordErrors[field.key])"
                :aria-describedby="touchedPassword[field.key] && passwordErrors[field.key] ? `password-${field.key}-error` : undefined"
                @blur="touchedPassword[field.key] = true"
              />
              <button
                class="absolute right-1 top-1/2 flex h-7 w-7 -translate-y-1/2 items-center justify-center rounded text-secondary transition-colors hover:bg-surface-container hover:text-on-surface"
                type="button"
                :aria-label="passwordVisible[field.key] ? `Hide ${field.label.toLowerCase()}` : `Show ${field.label.toLowerCase()}`"
                :aria-pressed="passwordVisible[field.key]"
                @click="passwordVisible[field.key] = !passwordVisible[field.key]"
              >
                <span class="material-symbols-outlined text-[18px]" aria-hidden="true">{{ passwordVisible[field.key] ? 'visibility_off' : 'visibility' }}</span>
              </button>
            </span>
            <span v-if="touchedPassword[field.key] && passwordErrors[field.key]" :id="`password-${field.key}-error`" class="mt-1 block text-label-sm font-normal text-error">{{ passwordErrors[field.key] }}</span>
          </label>

          <ul class="rounded-lg bg-surface-container-low p-space-sm text-label-sm text-on-surface-variant" aria-label="Password requirements">
            <li v-for="rule in passwordRules" :key="rule.label" class="flex items-center gap-1.5">
              <span class="material-symbols-outlined text-[14px]" :class="rule.met ? 'text-tertiary' : 'text-outline'" aria-hidden="true">{{ rule.met ? 'check_circle' : 'radio_button_unchecked' }}</span>
              {{ rule.label }}
            </li>
          </ul>

          <button
            class="flex h-9 items-center justify-center gap-1.5 rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-50"
            type="submit"
            :disabled="changingPassword"
          >
            <span class="material-symbols-outlined text-[18px]" :class="{ 'animate-spin': changingPassword }" aria-hidden="true">{{ changingPassword ? 'progress_activity' : 'lock_reset' }}</span>
            {{ changingPassword ? 'Updating…' : 'Update Password' }}
          </button>
        </form>
      </section>

      <!-- Account information -->
      <section class="rounded-xl bg-surface-container-lowest shadow-sm xl:col-span-12" aria-labelledby="account-title">
        <header class="flex items-center gap-space-sm border-b border-outline-variant/20 bg-surface-container-low p-space-md">
          <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-fixed text-primary-container">
            <span class="material-symbols-outlined text-[18px]" aria-hidden="true">manage_accounts</span>
          </span>
          <div>
            <h2 id="account-title" class="text-headline-sm font-semibold text-on-surface">Account Information</h2>
            <p class="text-label-sm text-outline">Read-only details about this account.</p>
          </div>
        </header>
        <dl class="grid grid-cols-1 gap-space-md p-space-lg sm:grid-cols-2">
          <div v-for="field in accountFields" :key="field.label" class="rounded-lg bg-surface-container-low p-space-md">
            <dt class="text-label-sm uppercase tracking-wider text-outline">{{ field.label }}</dt>
            <dd class="mt-1 text-body-md font-semibold text-on-surface">
              <span v-if="loading" class="inline-block h-4 w-24 animate-pulse rounded bg-surface-container-high" aria-hidden="true"></span>
              <template v-else>{{ field.value || '—' }}</template>
            </dd>
          </div>
        </dl>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { updateCurrentUserPassword, updateCurrentUserProfile } from '../api/users.js'
import { resendVerification, toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'

const {
  loading,
  error,
  firstName,
  lastName,
  userId,
  email,
  role,
  isActive,
  isEmailVerified,
  load,
} = useCurrentUser()

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
// Matches UserProfileUpdateDTO: letters, with single spaces, apostrophes or hyphens.
const NAME_PATTERN = /^[\p{L}]+(?:[ '\-][\p{L}]+)*$/u

const personalFields = [
  { key: 'firstName', label: 'First Name', type: 'text', autocomplete: 'given-name', placeholder: '' },
  { key: 'lastName', label: 'Last Name', type: 'text', autocomplete: 'family-name', placeholder: '' },
  { key: 'email', label: 'Email Address', type: 'email', autocomplete: 'email', placeholder: 'name@example.com' },
]

const personalForm = reactive({ firstName: '', lastName: '', email: '' })
const personalOriginal = reactive({ firstName: '', lastName: '', email: '' })
const touchedPersonal = reactive({ firstName: false, lastName: false, email: false })
const saving = ref(false)

// Set when the email address is changed here. The access token still carries the
// old email_verified_at claim, so the verification state is overridden until the
// user confirms the new address and signs in again.
const emailVerificationPending = ref(false)
const verificationNotice = ref(null)
const resendingVerification = ref(false)

const resendButtonLabel = computed(() =>
  resendingVerification.value ? 'Sending…' : 'Resend verification email')

// Where the verification link goes: the pending new address when it was just
// changed here, otherwise the address currently stored on the account.
const verificationTarget = computed(() =>
  verificationNotice.value?.email
  || (emailVerificationPending.value ? personalForm.email.trim() : '')
  || email.value)

// The resend action stays available for as long as the account is unverified.
const needsEmailVerification = computed(() =>
  emailVerificationPending.value || !isEmailVerified.value)

const passwordForm = reactive({ current: '', next: '', confirm: '' })
const passwordVisible = reactive({ current: false, next: false, confirm: false })
const touchedPassword = reactive({ current: false, next: false, confirm: false })
const changingPassword = ref(false)

const passwordFields = [
  { key: 'current', label: 'Current Password', autocomplete: 'current-password', placeholder: '' },
  { key: 'next', label: 'New Password', autocomplete: 'new-password', placeholder: 'At least 8 characters' },
  { key: 'confirm', label: 'Confirm New Password', autocomplete: 'new-password', placeholder: 'Re-enter the new password' },
]

// Mirrors UserPasswordUpdateDTO: at least 8 characters with an upper-case
// letter, a lower-case letter, a digit and a special character.
const passwordChecks = computed(() => ({
  length: passwordForm.next.length >= 8,
  upper: /[A-Z]/.test(passwordForm.next),
  lower: /[a-z]/.test(passwordForm.next),
  digit: /\d/.test(passwordForm.next),
  special: /[^A-Za-z0-9]/.test(passwordForm.next),
}))
const passwordRules = computed(() => [
  { label: 'At least 8 characters', met: passwordChecks.value.length },
  { label: 'Upper and lower case letters', met: passwordChecks.value.upper && passwordChecks.value.lower },
  { label: 'At least one number', met: passwordChecks.value.digit },
  { label: 'At least one special character', met: passwordChecks.value.special },
])

const personalErrors = computed(() => {
  const errors = {}
  if (!personalForm.firstName) errors.firstName = 'First name is required.'
  else if (!NAME_PATTERN.test(personalForm.firstName)) errors.firstName = 'Use letters, spaces, apostrophes or hyphens only.'
  if (!personalForm.lastName) errors.lastName = 'Last name is required.'
  else if (!NAME_PATTERN.test(personalForm.lastName)) errors.lastName = 'Use letters, spaces, apostrophes or hyphens only.'
  if (!personalForm.email) errors.email = 'Email address is required.'
  else if (!EMAIL_PATTERN.test(personalForm.email)) errors.email = 'Enter a valid email address.'
  return errors
})

const passwordErrors = computed(() => {
  const errors = {}
  if (!passwordForm.current) errors.current = 'Current password is required.'
  if (!passwordForm.next) errors.next = 'New password is required.'
  else if (!passwordChecks.value.length) errors.next = 'Use at least 8 characters.'
  else if (!passwordChecks.value.upper || !passwordChecks.value.lower || !passwordChecks.value.digit || !passwordChecks.value.special) {
    errors.next = 'Include upper and lower case letters, a number and a special character.'
  } else if (passwordForm.current && passwordForm.next === passwordForm.current) {
    errors.next = 'The new password must differ from the current one.'
  }
  if (!passwordForm.confirm) errors.confirm = 'Confirm the new password.'
  else if (passwordForm.confirm !== passwordForm.next) errors.confirm = 'Passwords do not match.'
  return errors
})

const accountFields = computed(() => [
  { label: 'User Role', value: role.value },
  {
    label: 'Account Status',
    value: isActive.value === null ? '' : isActive.value ? 'Active' : 'Inactive',
  },
])

function syncPersonalForm() {
  personalOriginal.firstName = firstName.value
  personalOriginal.lastName = lastName.value
  personalOriginal.email = email.value
  personalForm.firstName = firstName.value
  personalForm.lastName = lastName.value
  personalForm.email = email.value
}

function resetPersonalForm() {
  Object.assign(personalForm, personalOriginal)
  Object.keys(touchedPersonal).forEach((key) => { touchedPersonal[key] = false })
}

async function saveProfile() {
  Object.keys(touchedPersonal).forEach((key) => { touchedPersonal[key] = true })
  if (Object.keys(personalErrors.value).length) {
    toast.error('Fix the highlighted fields before saving.')
    return
  }

  // PUT /users/profile only sends a verification email when the address changes.
  const submitted = {
    firstName: personalForm.firstName.trim(),
    lastName: personalForm.lastName.trim(),
    email: personalForm.email.trim(),
  }
  const emailChanged = submitted.email.toLowerCase() !== personalOriginal.email.trim().toLowerCase()

  saving.value = true
  try {
    const response = await updateCurrentUserProfile(submitted)
    const message = response?.message || ''
    // The backend answers 200 even when the account was saved but the
    // verification email could not be delivered, so surface that as a warning.
    const verificationFailed = emailChanged && /verification email could not be sent/i.test(message)

    if (emailChanged) {
      emailVerificationPending.value = true
      verificationNotice.value = { email: submitted.email, sent: !verificationFailed }
      if (verificationFailed) {
        // Do not retry automatically: the user has to trigger the resend
        // endpoint themselves from the notice below.
        toast.error(message || 'Profile updated, but the verification email could not be sent. Please resend it.')
      } else {
        toast.success(`Profile updated. Check ${submitted.email} for the verification link.`)
      }
    } else {
      toast.success(message || 'Profile updated.')
    }

    Object.keys(touchedPersonal).forEach((key) => { touchedPersonal[key] = false })
    await load(true)
    if (error.value) {
      // Keep the saved values in the form if the refresh could not be loaded.
      Object.assign(personalOriginal, submitted)
    } else {
      syncPersonalForm()
    }
  } catch (e) {
    toast.error(toErrorMessage(e, 'Unable to update your profile.'))
  } finally {
    saving.value = false
  }
}

async function resendProfileVerification(targetEmail = '') {
  const target = targetEmail || verificationNotice.value?.email || verificationTarget.value || email.value
  if (!target) return false
  resendingVerification.value = true
  try {
    const response = await resendVerification(target)
    toast.success(response?.message || `Verification email sent to ${target}.`)
    if (verificationNotice.value) {
      verificationNotice.value = { ...verificationNotice.value, email: target, sent: true }
    }
    return true
  } catch (e) {
    toast.error(toErrorMessage(e, 'Could not resend the verification email. Please try again.'))
    return false
  } finally {
    resendingVerification.value = false
  }
}

async function savePassword() {
  Object.keys(touchedPassword).forEach((key) => { touchedPassword[key] = true })
  if (Object.keys(passwordErrors.value).length) {
    toast.error('Fix the highlighted fields before updating your password.')
    return
  }
  changingPassword.value = true
  try {
    const response = await updateCurrentUserPassword({
      oldPassword: passwordForm.current,
      newPassword: passwordForm.next,
      confirmPassword: passwordForm.confirm,
    })
    toast.success(response?.message || 'Password updated.')
    Object.keys(passwordForm).forEach((key) => { passwordForm[key] = '' })
    Object.keys(touchedPassword).forEach((key) => { touchedPassword[key] = false })
    Object.keys(passwordVisible).forEach((key) => { passwordVisible[key] = false })
  } catch (e) {
    toast.error(toErrorMessage(e, 'Unable to update your password.'))
  } finally {
    changingPassword.value = false
  }
}

onMounted(async () => {
  await load()
  syncPersonalForm()
})

// Keep the form in step when the shared user state reloads (header, refresh).
watch([firstName, lastName, email], syncPersonalForm)
</script>
