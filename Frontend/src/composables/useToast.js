import { reactive } from 'vue'

let nextId = 1

// Global toast store — import { toast } from here and call
// toast.success('...') / toast.error('...') / toast.info('...')
// from anywhere. Rendered by <ToastHost /> (mounted once in App.vue).
const toasts = reactive([])

function push(type, message, { title = '', duration = 4500 } = {}) {
  const id = nextId++
  toasts.push({ id, type, title, message, duration })
  if (duration > 0) {
    setTimeout(() => dismiss(id), duration)
  }
  return id
}

function dismiss(id) {
  const i = toasts.findIndex((t) => t.id === id)
  if (i !== -1) toasts.splice(i, 1)
}

function clear() {
  toasts.splice(0, toasts.length)
}

export const toast = {
  success(message, opts) {
    return push('success', message, opts)
  },
  error(message, opts) {
    return push('error', message, opts)
  },
  info(message, opts) {
    return push('info', message, opts)
  },
  dismiss,
  clear,
}

export function useToasts() {
  return { toasts, toast, dismiss, clear }
}
