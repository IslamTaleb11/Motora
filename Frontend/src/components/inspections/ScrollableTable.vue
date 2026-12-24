<template>
  <div class="relative w-full">
    <div ref="scrollElement" v-bind="$attrs" class="table-scroll w-full overflow-auto" :class="scrollClass" @scroll.passive="updateScrollState">
      <slot />
    </div>
    <button
      v-show="canScrollLeft"
      class="absolute left-2 top-1/2 z-10 flex h-8 w-8 -translate-y-1/2 items-center justify-center rounded-full bg-surface-container-lowest/95 text-on-surface shadow-md ring-1 ring-outline-variant/40 transition-colors hover:bg-surface-container"
      type="button"
      aria-label="Scroll table left"
      @click="scroll(-1)"
    >
      <span class="material-symbols-outlined text-headline-sm">chevron_left</span>
    </button>
    <button
      v-show="canScrollRight"
      class="absolute right-2 top-1/2 z-10 flex h-8 w-8 -translate-y-1/2 items-center justify-center rounded-full bg-surface-container-lowest/95 text-on-surface shadow-md ring-1 ring-outline-variant/40 transition-colors hover:bg-surface-container"
      type="button"
      aria-label="Scroll table right"
      @click="scroll(1)"
    >
      <span class="material-symbols-outlined text-headline-sm">chevron_right</span>
    </button>
  </div>
</template>

<script setup>
import { nextTick, onBeforeUnmount, onMounted, ref } from 'vue'

defineOptions({ inheritAttrs: false })

defineProps({
  scrollClass: {
    type: String,
    default: '',
  },
})

const scrollElement = ref(null)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)
let resizeObserver

function updateScrollState() {
  const element = scrollElement.value
  if (!element) return
  canScrollLeft.value = element.scrollLeft > 4
  canScrollRight.value = element.scrollLeft + element.clientWidth < element.scrollWidth - 4
}

function scroll(direction) {
  const element = scrollElement.value
  if (!element) return
  element.scrollTo({ left: direction < 0 ? 0 : element.scrollWidth, behavior: 'smooth' })
}

onMounted(async () => {
  await nextTick()
  updateScrollState()
  if (typeof ResizeObserver !== 'undefined' && scrollElement.value) {
    resizeObserver = new ResizeObserver(updateScrollState)
    resizeObserver.observe(scrollElement.value)
    const table = scrollElement.value.querySelector('table')
    if (table) resizeObserver.observe(table)
  } else {
    window.addEventListener('resize', updateScrollState)
  }
})

onBeforeUnmount(() => {
  resizeObserver?.disconnect()
  window.removeEventListener('resize', updateScrollState)
})
</script>
