<template>
  <div class="relative">
    <label class="sr-only" for="documentation-search">Search documentation</label>
    <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[18px] text-secondary">search</span>
    <input
      id="documentation-search"
      v-model="query"
      class="h-10 w-full rounded-lg border border-outline-variant/30 bg-surface-container-low pl-9 pr-9 text-body-sm text-on-surface placeholder:text-secondary focus:border-primary/50 focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/15"
      type="search"
      placeholder="Search guides..."
      autocomplete="off"
      role="combobox"
      aria-autocomplete="list"
      :aria-expanded="Boolean(query.trim())"
      aria-controls="documentation-search-results"
      @keydown="onKeydown"
    />
    <button
      v-if="query"
      type="button"
      class="absolute right-2 top-1/2 flex h-6 w-6 -translate-y-1/2 items-center justify-center rounded text-secondary hover:bg-surface-container hover:text-on-surface"
      aria-label="Clear documentation search"
      @click="query = ''"
    >
      <span class="material-symbols-outlined text-[16px]">close</span>
    </button>

    <div
      v-if="query.trim()"
      id="documentation-search-results"
      class="absolute left-0 right-0 top-full z-30 mt-2 max-h-[min(60vh,28rem)] overflow-y-auto rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-1.5 shadow-xl"
      role="listbox"
      aria-label="Documentation search results"
    >
      <p v-if="!results.length" class="px-space-sm py-space-md text-body-sm text-secondary" role="status">
        No articles found for “{{ query.trim() }}”.
      </p>
      <button
        v-for="(article, index) in results"
        :key="article.id"
        type="button"
        class="block w-full rounded-lg px-space-sm py-2 text-left transition-colors"
        :class="activeIndex === index ? 'bg-surface-container-low' : 'hover:bg-surface-container-low'"
        role="option"
        :aria-selected="activeIndex === index"
        @mouseenter="activeIndex = index"
        @mousedown.prevent
        @click="selectArticle(article)"
      >
        <span class="block text-body-sm font-semibold text-on-surface">{{ article.title }}</span>
        <span class="mt-0.5 block text-label-sm text-primary">{{ article.category }}</span>
        <span class="mt-1 line-clamp-2 block text-label-sm leading-5 text-secondary">{{ article.description }}</span>
      </button>
      <p v-if="results.length" class="border-t border-outline-variant/20 px-space-sm pt-2 text-label-sm text-outline">
        Use ↑ ↓ to navigate, Enter to open, Esc to clear
      </p>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, watch } from 'vue'
import { documentationArticles, getArticleSearchText } from '../../documentation/content.js'

const emit = defineEmits(['select'])
const query = ref('')
const activeIndex = ref(0)

const results = computed(() => {
  const term = query.value.trim().toLocaleLowerCase()
  if (!term) return []
  return documentationArticles.filter((article) => getArticleSearchText(article).includes(term))
})

watch(query, () => {
  activeIndex.value = 0
})

watch(results, (matches) => {
  if (activeIndex.value >= matches.length) activeIndex.value = Math.max(0, matches.length - 1)
})

function selectArticle(article) {
  emit('select', article)
  query.value = ''
}

function onKeydown(event) {
  if (event.key === 'Escape') {
    query.value = ''
    return
  }
  if (!results.value.length) return

  if (event.key === 'ArrowDown') {
    event.preventDefault()
    activeIndex.value = (activeIndex.value + 1) % results.value.length
  } else if (event.key === 'ArrowUp') {
    event.preventDefault()
    activeIndex.value = (activeIndex.value - 1 + results.value.length) % results.value.length
  } else if (event.key === 'Enter') {
    event.preventDefault()
    selectArticle(results.value[activeIndex.value])
  }
}
</script>
