<template>
  <aside
    class="fixed inset-y-0 left-0 z-50 flex w-72 flex-col border-r border-outline-variant/30 bg-surface-container-lowest transition-transform duration-200 lg:translate-x-0"
    :class="mobileOpen ? 'translate-x-0' : '-translate-x-full'"
    aria-label="Documentation navigation"
  >
    <div class="flex h-16 shrink-0 items-center justify-between border-b border-outline-variant/30 px-space-lg">
      <RouterLink to="/documentation" class="flex min-w-0 items-center gap-space-sm" @click="closeMobile">
        <img alt="" class="h-8 w-8 shrink-0 object-contain" src="/favicon.svg" />
        <span class="min-w-0">
          <span class="block text-headline-sm font-semibold leading-none tracking-tight text-on-surface">Motora</span>
          <span class="mt-1 block text-label-sm font-semibold uppercase tracking-widest text-primary">Help Center</span>
        </span>
      </RouterLink>
      <button
        class="flex h-8 w-8 items-center justify-center rounded-lg text-secondary hover:bg-surface-container-low lg:hidden"
        type="button"
        aria-label="Close documentation navigation"
        @click="closeMobile"
      >
        <span class="material-symbols-outlined text-[20px]">close</span>
      </button>
    </div>

    <div class="shrink-0 px-space-md py-space-md">
      <DocumentationSearch @select="openArticle" />
    </div>

    <nav class="min-h-0 flex-1 space-y-space-md overflow-y-auto px-space-sm pb-space-md" aria-label="Help topics">
      <section v-for="category in documentationCategories" :key="category.slug">
        <button
          type="button"
          class="flex w-full items-center justify-between rounded-lg px-space-sm py-2 text-left transition-colors hover:bg-surface-container-low"
          :aria-expanded="Boolean(expandedCategories[category.slug])"
          :aria-controls="`documentation-category-${category.slug}`"
          @click="toggleCategory(category.slug)"
        >
          <span class="flex min-w-0 items-center gap-space-sm">
            <span class="material-symbols-outlined text-[18px] text-secondary">{{ category.icon }}</span>
            <span class="truncate text-label-lg font-semibold text-on-surface">{{ category.title }}</span>
          </span>
          <span class="material-symbols-outlined text-[18px] text-secondary">{{ expandedCategories[category.slug] ? 'expand_less' : 'expand_more' }}</span>
        </button>
        <ul
          v-if="expandedCategories[category.slug]"
          :id="`documentation-category-${category.slug}`"
          class="ml-4 mt-1 space-y-0.5 border-l border-outline-variant/40 pl-2"
        >
          <li v-for="article in category.articles" :key="article.slug">
            <RouterLink
              :to="`/documentation/${category.slug}/${article.slug}`"
              class="block rounded-md px-space-sm py-1.5 text-body-sm leading-5 transition-colors"
              :class="currentArticleId === `${category.slug}/${article.slug}` ? 'bg-primary-fixed/40 font-semibold text-primary' : 'text-secondary hover:bg-surface-container-low hover:text-on-surface'"
              :aria-current="currentArticleId === `${category.slug}/${article.slug}` ? 'page' : undefined"
              @click="closeMobile"
            >
              {{ article.title }}
            </RouterLink>
          </li>
        </ul>
      </section>
    </nav>

    <div class="shrink-0 border-t border-outline-variant/30 p-space-md">
      <RouterLink
        to="/"
        class="flex items-center gap-space-sm rounded-lg px-space-sm py-2 text-label-lg text-secondary transition-colors hover:bg-surface-container-low hover:text-on-surface"
        @click="closeMobile"
      >
        <span class="material-symbols-outlined text-[18px]">arrow_back</span>
        Back to Motora
      </RouterLink>
    </div>
  </aside>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { documentationCategories } from '../../documentation/content.js'
import DocumentationSearch from './DocumentationSearch.vue'

const props = defineProps({
  mobileOpen: { type: Boolean, default: false },
  currentArticleId: { type: String, default: '' },
})
const emit = defineEmits(['close'])
const router = useRouter()
const expandedCategories = ref(Object.fromEntries(
  documentationCategories.map((category, index) => [category.slug, index === 0]),
))

watch(() => props.currentArticleId, (id) => {
  const categorySlug = id.split('/')[0]
  if (categorySlug) expandedCategories.value[categorySlug] = true
}, { immediate: true })

function toggleCategory(slug) {
  expandedCategories.value[slug] = !expandedCategories.value[slug]
}

function closeMobile() {
  emit('close')
}

function openArticle(article) {
  router.push(article.path)
  closeMobile()
}
</script>
