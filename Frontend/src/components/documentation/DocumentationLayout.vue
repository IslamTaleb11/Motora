<template>
  <div class="min-h-screen bg-background text-on-surface antialiased">
    <div
      v-if="mobileSidebarOpen"
      class="fixed inset-0 z-40 bg-inverse-surface/35 lg:hidden"
      aria-hidden="true"
      @click="mobileSidebarOpen = false"
    ></div>
    <DocumentationSidebar
      :mobile-open="mobileSidebarOpen"
      :current-article-id="currentArticle?.id || ''"
      @close="mobileSidebarOpen = false"
    />

    <div class="min-h-screen lg:pl-72">
      <header class="sticky top-0 z-30 flex h-14 items-center gap-space-sm border-b border-outline-variant/30 bg-surface-container-lowest/95 px-space-md backdrop-blur lg:hidden">
        <button
          type="button"
          class="flex h-9 w-9 items-center justify-center rounded-lg text-secondary hover:bg-surface-container-low"
          aria-label="Open documentation navigation"
          @click="mobileSidebarOpen = true"
        >
          <span class="material-symbols-outlined">menu</span>
        </button>
        <span class="text-body-sm font-semibold text-on-surface">Motora Help Center</span>
      </header>

      <main class="mx-auto grid min-h-screen max-w-[1440px] grid-cols-1 gap-space-xl px-space-md pb-space-2xl pt-space-lg sm:px-space-xl lg:grid-cols-[minmax(0,1fr)_220px] lg:gap-space-2xl lg:px-space-2xl lg:pt-space-2xl">
        <div class="min-w-0">
          <div class="mb-space-lg flex items-start gap-space-sm rounded-lg border border-tertiary/20 bg-tertiary-fixed/30 p-space-md text-body-sm text-on-surface" role="status">
            <span class="material-symbols-outlined shrink-0 text-headline-md text-tertiary" aria-hidden="true">science</span>
            <p class="m-0"><strong class="font-semibold">Motora software is currently in beta.</strong> Payment for purchasing a license is not ready yet.</p>
          </div>

          <template v-if="currentArticle">
            <DocumentationBreadcrumbs :category="currentArticle.category" :title="currentArticle.title" />
            <DocumentationArticle :article="currentArticle" />
            <ArticleNavigation :previous="previousArticle" :next="nextArticle" />
            <RelatedArticles :articles="relatedArticles" />
          </template>

          <template v-else-if="isLandingPage">
            <DocumentationBreadcrumbs />
            <section class="rounded-2xl border border-outline-variant/25 bg-surface-container-lowest p-space-lg shadow-sm sm:p-space-2xl">
              <span class="inline-flex items-center gap-1.5 rounded-full bg-primary-fixed/40 px-2.5 py-1 text-label-md font-semibold text-primary">
                <span class="material-symbols-outlined text-[15px]">auto_stories</span>
                Motora user documentation
              </span>
              <h1 class="mt-space-md max-w-2xl text-headline-xl font-semibold tracking-tight text-on-surface sm:text-[40px] sm:leading-tight">
                Help your workshop run smoothly.
              </h1>
              <p class="mt-space-sm max-w-2xl text-body-lg leading-7 text-on-surface-variant">
                Find practical guides for customer records, inspections, repair orders, inventory, and the rest of your Motora workflow.
              </p>
              <div class="mt-space-xl flex flex-wrap gap-space-sm">
                <RouterLink
                  v-for="article in featuredArticles"
                  :key="article.id"
                  :to="article.path"
                  class="inline-flex items-center gap-1 rounded-lg bg-surface-container-low px-space-md py-2 text-label-lg font-medium text-on-surface transition-colors hover:bg-surface-container"
                >
                  {{ article.title }}
                  <span class="material-symbols-outlined text-[16px]">arrow_forward</span>
                </RouterLink>
              </div>
            </section>

            <section class="mt-space-2xl" aria-labelledby="browse-topics-heading">
              <div class="mb-space-md">
                <p class="text-label-md font-semibold uppercase tracking-wider text-primary">Browse by topic</p>
                <h2 id="browse-topics-heading" class="mt-1 text-headline-lg font-semibold text-on-surface">Explore the Help Center</h2>
              </div>
              <div class="grid gap-space-md sm:grid-cols-2">
                <section
                  v-for="category in documentationCategories"
                  :key="category.slug"
                  class="rounded-xl border border-outline-variant/25 bg-surface-container-lowest p-space-md"
                >
                  <div class="flex items-center gap-space-sm">
                    <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-fixed/35 text-primary">
                      <span class="material-symbols-outlined">{{ category.icon }}</span>
                    </span>
                    <div>
                      <h3 class="text-body-md font-semibold text-on-surface">{{ category.title }}</h3>
                      <p class="text-label-sm text-secondary">{{ category.articles.length }} guides</p>
                    </div>
                  </div>
                  <ul class="mt-space-md space-y-1">
                    <li v-for="article in category.articles.slice(0, 3)" :key="article.slug">
                      <RouterLink
                        :to="`/documentation/${category.slug}/${article.slug}`"
                        class="flex items-center justify-between gap-space-sm rounded-md px-space-sm py-1.5 text-body-sm text-on-surface-variant transition-colors hover:bg-surface-container-low hover:text-primary"
                      >
                        {{ article.title }}
                        <span class="material-symbols-outlined shrink-0 text-[16px]">arrow_forward</span>
                      </RouterLink>
                    </li>
                  </ul>
                </section>
              </div>
            </section>
          </template>

          <section v-else class="rounded-xl border border-outline-variant/30 bg-surface-container-lowest p-space-xl">
            <DocumentationBreadcrumbs />
            <h1 class="text-headline-lg font-semibold text-on-surface">Article not found</h1>
            <p class="mt-space-sm text-body-md text-on-surface-variant">This documentation page does not exist. Browse the Help Center to find an available guide.</p>
            <RouterLink class="mt-space-md inline-flex items-center gap-1 text-label-lg font-semibold text-primary hover:underline" to="/documentation">
              <span class="material-symbols-outlined text-[18px]">arrow_back</span>Browse documentation
            </RouterLink>
          </section>
        </div>

        <aside v-if="currentArticle" class="hidden min-w-0 border-l border-outline-variant/20 pl-space-lg lg:block">
          <DocumentationTableOfContents
            :sections="tableOfContents"
            :active-id="activeSectionId"
            @select="scrollToSection"
          />
        </aside>
      </main>
    </div>
  </div>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import ArticleNavigation from './ArticleNavigation.vue'
import DocumentationArticle from './DocumentationArticle.vue'
import DocumentationBreadcrumbs from './DocumentationBreadcrumbs.vue'
import DocumentationSidebar from './DocumentationSidebar.vue'
import DocumentationTableOfContents from './DocumentationTableOfContents.vue'
import RelatedArticles from './RelatedArticles.vue'
import { documentationArticles, documentationCategories, getDocumentationArticle } from '../../documentation/content.js'

const route = useRoute()
const mobileSidebarOpen = ref(false)
const activeSectionId = ref('')
let headingObserver

const currentArticle = computed(() => getDocumentationArticle(route.params.category, route.params.article))
const isLandingPage = computed(() => route.path === '/documentation' || route.path === '/documentation/')
const tableOfContents = computed(() => {
  if (!currentArticle.value) return []
  return currentArticle.value.sections.flatMap((section) => [
    { id: section.id, title: section.title },
    ...section.blocks
      .filter((block) => block.type === 'heading' && block.id)
      .map((block) => ({ id: block.id, title: block.text })),
  ])
})
const currentArticleIndex = computed(() => documentationArticles.findIndex((article) => article.id === currentArticle.value?.id))
const previousArticle = computed(() => currentArticleIndex.value > 0 ? documentationArticles[currentArticleIndex.value - 1] : null)
const nextArticle = computed(() => currentArticleIndex.value >= 0 && currentArticleIndex.value < documentationArticles.length - 1
  ? documentationArticles[currentArticleIndex.value + 1]
  : null)
const relatedArticles = computed(() => (
  currentArticle.value?.related
    .map((id) => documentationArticles.find((article) => article.id === id))
    .filter(Boolean) || []
))
const featuredArticles = computed(() => (
  ['getting-started/introduction', 'getting-started/dashboard-overview', 'workshop-management/customers-and-vehicles', 'workshop-management/vehicle-inspections', 'repair-management/repair-orders']
    .map((id) => documentationArticles.find((article) => article.id === id))
    .filter(Boolean)
))

function observeHeadings() {
  headingObserver?.disconnect()
  if (!currentArticle.value || !('IntersectionObserver' in window)) return

  headingObserver = new IntersectionObserver((entries) => {
    const visible = entries
      .filter((entry) => entry.isIntersecting)
      .sort((a, b) => a.boundingClientRect.top - b.boundingClientRect.top)
    if (visible.length) activeSectionId.value = visible[0].target.id
  }, { rootMargin: '-96px 0px -68% 0px', threshold: 0 })

  tableOfContents.value.forEach(({ id }) => {
    const heading = document.getElementById(id)
    if (heading) headingObserver.observe(heading)
  })
}

function scrollToSection(id) {
  const heading = document.getElementById(id)
  if (!heading) return
  activeSectionId.value = id
  heading.scrollIntoView({ behavior: 'smooth', block: 'start' })
}

watch(() => route.fullPath, async () => {
  mobileSidebarOpen.value = false
  activeSectionId.value = ''
  await nextTick()
  window.scrollTo({ top: 0 })
  if (tableOfContents.value.length) activeSectionId.value = tableOfContents.value[0].id
  observeHeadings()
}, { immediate: true })

onMounted(() => {
  observeHeadings()
})

onBeforeUnmount(() => {
  headingObserver?.disconnect()
})
</script>
