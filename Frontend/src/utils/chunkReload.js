const RELOAD_GUARD_KEY = 'motora:chunk-reload'
const RELOAD_COOLDOWN_MS = 10000

export function isChunkLoadError(error) {
  const message = String(error?.message || error || '')
  return /Failed to fetch dynamically imported module|Importing a module script failed|error loading dynamically imported module|Loading chunk .* failed|Unable to preload CSS/i.test(message)
}

export function reloadOnceForChunkError(targetUrl) {
  const now = Date.now()
  try {
    const lastReload = Number(sessionStorage.getItem(RELOAD_GUARD_KEY) || 0)
    if (lastReload && now - lastReload < RELOAD_COOLDOWN_MS) return false
    sessionStorage.setItem(RELOAD_GUARD_KEY, String(now))
  } catch {
    // sessionStorage can be unavailable in privacy modes; still attempt a single reload.
  }

  const destination = targetUrl || `${window.location.pathname}${window.location.search}${window.location.hash}`
  window.location.assign(destination)
  return true
}
