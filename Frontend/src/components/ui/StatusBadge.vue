<template>
  <span class="inline-flex items-center gap-1.5 whitespace-nowrap rounded-full px-2.5 py-1 text-label-sm font-semibold" :class="badgeClass">
    <span v-if="showDot" class="h-1.5 w-1.5 rounded-full" :class="dotClass"></span>
    {{ label || normalizedLabel }}
  </span>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  status: { type: [String, Number], default: '' },
  label: { type: String, default: '' },
  showDot: { type: Boolean, default: true },
})

const normalizedLabel = computed(() => {
  const value = String(props.status ?? '').trim()
  const map = {
    approvalpending: 'Approval Pending',
    inprogress: 'In Progress',
    partiallypaid: 'Partially Paid',
    notstarted: 'Not Started',
    outofstock: 'Out of Stock',
  }
  if (!value) return ''
  return map[value.toLowerCase().replace(/[\s_-]/g, '')] || value
})

const tone = computed(() => {
  const value = normalizedLabel.value.toLowerCase()
  if (value.includes('pending') || value.includes('draft') || value.includes('awaiting')) return 'warning'
  if (value.includes('accepted') || value.includes('active') || value.includes('paid') || value.includes('completed') || value.includes('received') || value.includes('good')) return 'success'
  if (value.includes('rejected') || value.includes('cancelled') || value.includes('canceled') || value.includes('inactive') || value.includes('unpaid') || value.includes('out of stock') || value.includes('needs repair')) return 'danger'
  if (value.includes('paused') || value.includes('partially') || value.includes('needs attention') || value.includes('consumed')) return 'warning'
  if (value.includes('released')) return 'neutral'
  return 'neutral'
})

const badgeClass = computed(() => ({
  success: 'bg-tertiary-fixed/45 text-on-tertiary-fixed-variant',
  warning: 'bg-secondary-container text-on-secondary-fixed',
  danger: 'bg-error-container text-on-error-container',
  neutral: 'bg-surface-container text-on-surface-variant',
})[tone.value])

const dotClass = computed(() => ({
  success: 'bg-tertiary',
  warning: 'bg-secondary',
  danger: 'bg-error',
  neutral: 'bg-outline',
})[tone.value])
</script>
