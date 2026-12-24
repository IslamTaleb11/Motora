<template>
  <Teleport to="body">
    <div
      class="fixed top-20 right-4 sm:right-6 z-[100] flex flex-col gap-space-sm w-[calc(100vw-2rem)] max-w-sm pointer-events-none"
      aria-live="polite"
    >
      <TransitionGroup name="toast">
        <div
          v-for="t in toasts"
          :key="t.id"
          role="alert"
          class="pointer-events-auto relative flex items-start gap-space-sm bg-surface-container-lowest border border-outline-variant/60 shadow-[0_12px_32px_rgba(11,28,48,0.16)] rounded-2xl pl-3 pr-2 py-3 overflow-hidden"
        >
          <span
            class="shrink-0 w-9 h-9 rounded-xl flex items-center justify-center"
            :class="iconBoxClass(t.type)"
          >
            <span class="material-symbols-outlined text-[20px]">{{ iconName(t.type) }}</span>
          </span>
          <div class="flex-1 min-w-0 pt-0.5">
            <p v-if="t.title" class="text-headline-sm font-semibold text-on-surface leading-tight">
              {{ t.title }}
            </p>
            <p class="text-body-md text-on-surface-variant leading-snug break-words">
              {{ t.message }}
            </p>
          </div>
          <button
            class="shrink-0 w-7 h-7 rounded-lg flex items-center justify-center text-on-surface-variant hover:bg-surface-container-high transition-colors"
            aria-label="Dismiss notification"
            @click="dismiss(t.id)"
          >
            <span class="material-symbols-outlined text-[16px]">close</span>
          </button>
          <span
            class="absolute bottom-0 left-0 h-0.5 toast-progress"
            :class="barClass(t.type)"
            :style="{ animationDuration: `${t.duration}ms` }"
          />
        </div>
      </TransitionGroup>
    </div>
  </Teleport>
</template>

<script setup>
import { useToasts } from '../../composables/useToast.js'

const { toasts, dismiss } = useToasts()

function iconName(type) {
  if (type === 'success') return 'check_circle'
  if (type === 'error') return 'error'
  return 'info'
}

function iconBoxClass(type) {
  if (type === 'success') return 'bg-tertiary-fixed text-on-tertiary-fixed'
  if (type === 'error') return 'bg-error-container text-on-error-container'
  return 'bg-surface-container text-primary'
}

function barClass(type) {
  if (type === 'success') return 'bg-tertiary-container'
  if (type === 'error') return 'bg-error'
  return 'bg-primary'
}
</script>

<style scoped>
.toast-enter-active,
.toast-leave-active {
  transition:
    transform 0.28s cubic-bezier(0.21, 1.02, 0.73, 1),
    opacity 0.22s ease;
}
.toast-enter-from {
  transform: translateX(110%);
  opacity: 0;
}
.toast-leave-to {
  transform: translateX(40%);
  opacity: 0;
}
.toast-move {
  transition: transform 0.25s ease;
}

@keyframes toast-progress-shrink {
  from {
    width: 100%;
  }
  to {
    width: 0%;
  }
}
.toast-progress {
  animation-name: toast-progress-shrink;
  animation-timing-function: linear;
  animation-fill-mode: forwards;
}
</style>
