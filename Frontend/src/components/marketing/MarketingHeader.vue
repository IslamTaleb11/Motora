<template>
  <header class="site-nav">
    <div class="container nav-wrap">
      <RouterLink to="/" class="brand" aria-label="Motora home">
        <img src="/favicon.svg" alt="" width="32" height="32" />
        <span>Motora</span>
      </RouterLink>

      <nav class="nav-float" aria-label="Main navigation">
        <button v-for="item in sectionLinks" :key="item.id" type="button" @click="scrollToSection(item.id)">{{ item.label }}</button>
        <RouterLink to="/documentation">Documentation</RouterLink>
        <RouterLink class="nav-demo" to="/login">Try Demo</RouterLink>
      </nav>

      <RouterLink class="nav-demo nav-demo-mobile" to="/login">Try Demo</RouterLink>
      <button class="nav-demo nav-get-motora" type="button" aria-haspopup="dialog" @click="emit('get-motora')">
        Get Motora
      </button>
      <button
        class="menu-toggle whitespace-nowrap"
        type="button"
        :aria-expanded="menuOpen"
        aria-controls="marketing-mobile-navigation"
        :aria-label="menuOpen ? 'Close navigation menu' : 'Open navigation menu'"
        @click="menuOpen = !menuOpen"
      >
        <span v-if="menuOpen" class="material-symbols-outlined" aria-hidden="true">close</span>
        <span v-else class="material-symbols-outlined" aria-hidden="true">menu</span>
      </button>
    </div>

    <nav v-if="menuOpen" id="marketing-mobile-navigation" class="mobile-nav container" aria-label="Mobile navigation">
      <button v-for="item in sectionLinks" :key="item.id" type="button" @click="scrollToSection(item.id)">{{ item.label }}</button>
      <RouterLink to="/documentation" @click="menuOpen = false">Documentation</RouterLink>
      <RouterLink class="menu-demo" to="/login" @click="menuOpen = false">Try Demo</RouterLink>
    </nav>
  </header>
</template>

<script setup>
import { ref } from 'vue'

const emit = defineEmits(['get-motora'])
const menuOpen = ref(false)
const sectionLinks = [
  { id: 'product', label: 'Product' },
  { id: 'features', label: 'Features' },
  { id: 'workflow', label: 'Workflow' },
  { id: 'pricing', label: 'Pricing' },
]

function scrollToSection(id) {
  menuOpen.value = false
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches
  document.getElementById(id)?.scrollIntoView({ behavior: reducedMotion ? 'auto' : 'smooth' })
}
</script>
