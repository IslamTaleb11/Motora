<template>
  <section class="mx-auto flex min-h-[calc(100vh-8rem)] w-full max-w-2xl items-center justify-center p-space-md sm:p-space-xl">
    <div class="w-full rounded-2xl bg-surface-container-lowest p-space-xl text-center shadow-sm">
      <span class="mx-auto mb-space-md flex h-16 w-16 items-center justify-center rounded-full bg-error-container text-error">
        <span class="material-symbols-outlined text-[32px]" aria-hidden="true">lock</span>
      </span>
      <p class="text-label-sm font-semibold uppercase tracking-widest text-secondary">Error 403</p>
      <h1 class="mt-1 text-headline-xl font-semibold tracking-tight text-on-surface">Access denied</h1>
      <p class="mx-auto mt-space-sm max-w-md text-body-md text-on-surface-variant">
        Your account does not have permission to open this page. If you believe this is a mistake, contact your workshop administrator.
      </p>
      <div class="mt-space-lg flex flex-wrap items-center justify-center gap-space-sm">
        <RouterLink
          v-if="hasPermission(PERMISSIONS.DashboardView)"
          :to="{ name: 'home' }"
          class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary transition-colors hover:bg-primary-container"
        >
          <span class="material-symbols-outlined text-[18px]" aria-hidden="true">dashboard</span>
          Go to Dashboard
        </RouterLink>
        <RouterLink
          :to="{ name: 'profile' }"
          class="inline-flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low px-space-md text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container"
        >
          <span class="material-symbols-outlined text-[18px]" aria-hidden="true">person</span>
          My Profile
        </RouterLink>
      </div>
    </div>
  </section>
</template>

<script setup>
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'

const { hasPermission } = useCurrentUser()
</script>
