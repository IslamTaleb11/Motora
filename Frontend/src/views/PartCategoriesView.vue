<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <nav class="mb-space-sm flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
      <span>Operations</span>
      <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
      <span>Inventory &amp; Management</span>
      <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
      <span class="font-semibold text-on-surface">Part Categories</span>
    </nav>

    <div class="mb-space-lg flex flex-col justify-between gap-space-md md:flex-row md:items-center">
      <div>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Part Categories</h1>
        <p class="mt-0.5 text-body-md text-on-surface-variant">Organize and manage your spare parts categories.</p>
      </div>
      <div class="flex items-center gap-space-sm self-start md:self-auto">
        <button
          v-if="canExport"
          class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container disabled:cursor-not-allowed disabled:opacity-60"
          type="button"
          :disabled="exportLoading || !totalCount"
          @click="exportCategories"
        >
          <span class="material-symbols-outlined text-[18px] text-on-surface-variant" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>
          {{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button
          v-if="canCreate"
          class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary"
          type="button"
          @click="openCreate"
        >
          <span class="material-symbols-outlined text-[18px]">add</span>
          Add Category
        </button>
      </div>
    </div>

    <div class="mb-space-lg flex items-start justify-between gap-space-md rounded-xl bg-surface-container-low p-space-md">
      <div class="flex items-start gap-space-md">
        <div class="mt-0.5 flex h-8 w-8 shrink-0 items-center justify-center rounded-lg bg-surface-container-highest">
          <span class="material-symbols-outlined text-[18px] text-primary">info</span>
        </div>
        <div>
          <p class="font-medium leading-snug text-body-md text-on-surface">
            Part categories structure catalog taxonomy across inventory lookup, work orders, and parts reorder points.
          </p>
          <p class="mt-0.5 text-body-sm text-on-surface-variant">
            Standardized grouping accelerates technician bay checkouts, supplier part ordering, and cost margin reporting.
          </p>
        </div>
      </div>
      <div class="hidden shrink-0 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-sm py-1 text-label-sm text-on-surface-variant shadow-sm sm:flex">
        <span class="text-outline">Taxonomy Master:</span>
        <span class="font-mono font-semibold text-primary">#CAT-TAX-01</span>
      </div>
    </div>

    <div class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col items-stretch justify-between gap-space-md lg:flex-row lg:items-center">
        <div class="relative max-w-lg flex-1">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-outline">search</span>
          <input
            ref="searchInput"
            v-model="search"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-10 pr-20 text-body-sm text-on-surface placeholder:text-outline transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search categories by name..."
            type="search"
            aria-label="Search categories by name"
          />
          <kbd v-if="!search" class="absolute right-2.5 top-1/2 -translate-y-1/2 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">⌘K</kbd>
          <button
            v-if="search"
            class="absolute right-2.5 top-1/2 -translate-y-1/2 rounded bg-surface-container-low px-1.5 py-1 text-secondary transition-colors hover:text-on-surface"
            type="button"
            aria-label="Clear search"
            @click="clearSearch"
          >
            <span class="material-symbols-outlined block text-[16px]">close</span>
          </button>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <div class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface">
            <span class="material-symbols-outlined text-headline-md text-tertiary">check_circle</span>
            Active categories
          </div>
          <label class="relative">
            <span class="sr-only">Sort categories</span>
            <select
              v-model="sortOrder"
              class="h-9 appearance-none rounded-lg bg-surface-container-low pl-3 pr-9 text-label-lg text-on-surface transition-colors hover:bg-surface-container focus:bg-surface-container-lowest focus:outline-none"
            >
              <option value="asc">Sort: A to Z</option>
              <option value="desc">Sort: Z to A</option>
            </select>
            <span class="material-symbols-outlined pointer-events-none absolute right-2 top-1/2 -translate-y-1/2 text-[16px] text-on-surface-variant">swap_vert</span>
          </label>
          <div class="hidden h-5 w-px bg-surface-container-highest sm:block"></div>
          <div class="rounded-lg bg-secondary-container px-space-sm py-1.5 text-label-md text-on-secondary-fixed">
            TOTAL: {{ totalCount }} CATEGORIES
          </div>
        </div>
      </div>
    </div>

    <div class="mb-space-md overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div v-if="loadError && !categories.length" class="flex flex-col items-center justify-center px-4 py-16 text-center" role="alert">
        <div class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-error-container text-error">
          <span class="material-symbols-outlined text-[24px]">cloud_off</span>
        </div>
        <p class="text-headline-sm text-on-surface">Unable to load part categories</p>
        <p class="mt-1 max-w-sm text-body-sm text-outline">{{ loadError }}</p>
        <button
          class="mt-space-md h-8 rounded-lg bg-primary-container px-space-md text-label-md text-on-primary transition-colors hover:bg-primary disabled:opacity-60"
          type="button"
          :disabled="loading"
          @click="loadCategories"
        >
          Retry
        </button>
      </div>

      <div v-else-if="loading && !categories.length" class="space-y-0 px-space-md py-2" aria-label="Loading part categories" aria-live="polite">
        <div v-for="row in 6" :key="row" class="flex items-center gap-space-md border-b border-outline-variant/20 py-3.5">
          <div class="h-8 w-8 animate-pulse rounded-lg bg-surface-container"></div>
          <div class="flex-1 space-y-2">
            <div class="h-4 w-44 animate-pulse rounded bg-surface-container"></div>
            <div class="h-3 w-28 animate-pulse rounded bg-surface-container-low"></div>
          </div>
          <div class="h-5 w-16 animate-pulse rounded-full bg-surface-container"></div>
        </div>
      </div>

      <ScrollableTable v-else-if="pageCategories.length" scroll-class="w-full">
        <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
          <span>{{ loadError }}</span>
          <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadCategories">Retry</button>
        </div>
        <table class="w-full min-w-[680px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-md uppercase tracking-wider text-on-surface-variant">
            <tr>
              <th class="w-12 px-space-lg py-3" scope="col"><span class="sr-only">Category icon</span></th>
              <th class="px-space-md py-3 font-semibold" scope="col">Category Name</th>
              <th class="w-48 px-space-md py-3 font-semibold" scope="col">Status</th>
              <th v-if="canManage" class="w-44 px-space-lg py-3 text-right font-semibold" scope="col">Actions</th>
            </tr>
          </thead>
          <tbody class="text-body-md text-on-surface">
            <tr v-for="category in pageCategories" :key="category.id" class="group transition-colors hover:bg-surface-container-low/70">
              <td class="px-space-lg py-3.5">
                <span
                  class="flex h-8 w-8 items-center justify-center rounded-lg font-mono text-[11px] font-semibold"
                  :class="avatarTone(category.id)"
                >
                  {{ monogram(category.name) }}
                </span>
              </td>
              <td class="px-space-md py-3.5">
                <div class="flex min-w-0 flex-col">
                  <span class="text-headline-sm transition-colors group-hover:text-primary">{{ category.name }}</span>
                  <span class="text-body-sm text-outline">Category ID: {{ category.id }}</span>
                </div>
              </td>
              <td class="px-space-md py-3.5">
                <span class="inline-flex items-center gap-1.5 rounded-full bg-tertiary-fixed px-2.5 py-0.5 text-label-md text-on-tertiary-fixed-variant">
                  <span class="h-1.5 w-1.5 rounded-full bg-tertiary"></span>
                  Active
                </span>
              </td>
              <td v-if="canManage" class="px-space-lg py-3.5 text-right">
                <div class="flex items-center justify-end gap-1">
                  <button
                    v-if="canEdit"
                    class="flex h-8 items-center gap-1 rounded-lg px-2.5 text-label-md text-on-surface-variant transition-colors hover:bg-surface-container hover:text-primary"
                    type="button"
                    :aria-label="`Edit ${category.name}`"
                    @click="openEdit(category)"
                  >
                    <span class="material-symbols-outlined text-[16px]">edit</span>
                    <span>Edit</span>
                  </button>
                  <button
                    v-if="canEdit"
                    class="flex h-8 items-center justify-center rounded-lg px-2 text-outline transition-colors hover:bg-error-container hover:text-on-error-container"
                    type="button"
                    :aria-label="`Deactivate ${category.name}`"
                    :title="`Deactivate ${category.name}`"
                    @click="categoryToDeactivate = category"
                  >
                    <span class="material-symbols-outlined text-[16px]">block</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>

      <div v-else class="flex flex-col items-center justify-center px-4 py-16 text-center">
        <div class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-outline">
          <span class="material-symbols-outlined text-[24px]">category</span>
        </div>
        <p class="text-headline-sm text-on-surface">{{ search ? 'No matching categories found' : 'No categories yet' }}</p>
        <p class="mt-1 max-w-sm text-body-sm text-outline">
          {{ search ? 'Try another search term or create a category.' : 'Create a category to organize parts in your inventory.' }}
        </p>
        <button
          v-if="canCreate"
          class="mt-space-md h-8 rounded-lg bg-primary-container px-space-md text-label-md text-on-primary transition-colors hover:bg-primary"
          type="button"
          @click="openCreate"
        >
          + Add Category
        </button>
      </div>

      <div class="flex flex-col items-center justify-between gap-space-md bg-surface-container-low p-space-md text-body-sm text-on-surface-variant sm:flex-row">
        <div class="flex flex-wrap items-center gap-space-md">
          <span>
            Showing <strong class="font-semibold text-on-surface">{{ rangeStart }} - {{ rangeEnd }}</strong>
            of <strong class="font-semibold text-on-surface">{{ totalCount }}</strong> categories
          </span>
          <label class="flex items-center gap-1.5">
            <span class="text-outline">Per page:</span>
            <select v-model.number="pageSize" class="h-7 rounded bg-surface-container-lowest px-2 text-label-md text-on-surface shadow-sm focus:outline-none" aria-label="Categories per page">
              <option :value="10">10</option>
              <option :value="25">25</option>
              <option :value="50">50</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1">
          <button
            class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-lowest text-on-surface shadow-sm transition-colors hover:bg-surface-container disabled:opacity-50"
            type="button"
            aria-label="First categories page"
            :disabled="currentPage === 1"
            @click="currentPage = 1"
          >
            <span class="material-symbols-outlined text-[14px]">first_page</span>
          </button>
          <button
            class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-lowest px-2.5 text-label-md text-outline shadow-sm transition-colors hover:bg-surface-container hover:text-on-surface disabled:opacity-50"
            type="button"
            :disabled="currentPage === 1"
            @click="currentPage -= 1"
          >
            <span class="material-symbols-outlined text-[14px]">chevron_left</span>
            <span>Previous</span>
          </button>
          <button
            v-for="page in pageNumbers"
            :key="page"
            class="h-8 w-8 rounded-lg text-label-md shadow-sm transition-colors"
            :class="page === currentPage ? 'bg-primary-container text-on-primary' : 'bg-surface-container-lowest text-on-surface hover:bg-surface-container'"
            type="button"
            :aria-current="page === currentPage ? 'page' : undefined"
            :aria-label="`Page ${page}`"
            @click="currentPage = page"
          >
            {{ page }}
          </button>
          <button
            class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-lowest px-2.5 text-label-md text-on-surface shadow-sm transition-colors hover:bg-surface-container disabled:opacity-50"
            type="button"
            :disabled="currentPage === pageCount"
            @click="currentPage += 1"
          >
            <span>Next</span>
            <span class="material-symbols-outlined text-[14px]">chevron_right</span>
          </button>
          <button
            class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-lowest text-on-surface shadow-sm transition-colors hover:bg-surface-container disabled:opacity-50"
            type="button"
            aria-label="Last categories page"
            :disabled="currentPage === pageCount"
            @click="currentPage = pageCount"
          >
            <span class="material-symbols-outlined text-[14px]">last_page</span>
          </button>
        </div>
      </div>
    </div>

    <Teleport to="body">
      <div v-if="drawerOpen && (editingCategory ? canEdit : canCreate)" class="fixed inset-0 z-[80]">
        <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/20 backdrop-blur-[2px]" aria-label="Close category editor" type="button" @click="closeDrawer"></button>
        <section
          class="absolute inset-y-0 right-0 flex w-full max-w-md flex-col justify-between bg-surface-container-lowest shadow-2xl"
          role="dialog"
          aria-modal="true"
          aria-labelledby="category-drawer-title"
        >
          <header class="flex items-center justify-between bg-surface-container-low p-space-lg">
            <div class="flex items-center gap-space-sm">
              <div class="flex h-8 w-8 items-center justify-center rounded-lg bg-primary-container text-on-primary">
                <span class="material-symbols-outlined text-[18px]">category</span>
              </div>
              <div>
                <h2 id="category-drawer-title" class="text-headline-md leading-tight text-on-surface">{{ editingCategory ? 'Edit Category' : 'Add New Category' }}</h2>
                <p class="text-body-sm text-on-surface-variant">Classify workshop inventory taxonomy</p>
              </div>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container" type="button" aria-label="Close editor" :disabled="savingCategory" @click="closeDrawer">
              <span class="material-symbols-outlined text-[20px]">close</span>
            </button>
          </header>

          <form class="flex min-h-0 flex-1 flex-col" @submit.prevent="saveCategory">
            <div class="flex flex-1 flex-col gap-space-lg overflow-y-auto p-space-lg">
              <div>
                <label class="mb-1.5 block text-label-lg text-on-surface" for="category-name-field">
                  Category Name <span class="font-semibold text-error">*</span>
                </label>
                <input
                  id="category-name-field"
                  ref="categoryNameField"
                  v-model="categoryName"
                  class="h-10 w-full rounded-lg bg-surface-container-low px-3 text-body-md text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
                  :class="{ 'ring-2 ring-error/20': validationError }"
                  maxlength="255"
                  placeholder="Enter category name, e.g. Braking System"
                  required
                  type="text"
                  :disabled="savingCategory"
                  :aria-invalid="Boolean(validationError)"
                  aria-describedby="category-name-help"
                  @input="validationError = ''"
                />
                <p v-if="validationError" class="mt-1.5 text-label-sm text-error" role="alert">{{ validationError }}</p>
                <p id="category-name-help" class="mt-1.5 text-body-sm text-outline">Must be unique across the active workshop parts catalog.</p>
              </div>

              <div>
                <p class="mb-1.5 block text-label-lg text-on-surface">Category Tag Monogram</p>
                <div class="flex items-center gap-space-md">
                  <span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary-fixed font-mono text-[13px] font-semibold text-on-primary-fixed">
                    {{ categoryName.trim() ? monogram(categoryName) : 'CA' }}
                  </span>
                  <p class="text-body-sm text-outline">Two-letter visual marker derived automatically from the category name.</p>
                </div>
              </div>

              <div class="mt-auto flex items-start gap-space-sm rounded-xl bg-surface-container-low p-space-md">
                <span class="material-symbols-outlined mt-0.5 text-[18px] text-tertiary">verified_user</span>
                <p class="text-body-sm text-on-surface-variant">
                  Deactivation does not delete past repair order line items, supplier invoices, or historical stock balances.
                </p>
              </div>
            </div>

            <footer class="flex items-center justify-end gap-space-sm bg-surface-container-low p-space-lg">
              <button class="h-9 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container disabled:opacity-60" type="button" :disabled="savingCategory" @click="closeDrawer">
                Cancel
              </button>
              <button class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary transition-colors hover:bg-primary disabled:opacity-60" type="submit" :disabled="savingCategory">
                <span class="material-symbols-outlined text-[16px]" :class="{ 'animate-spin': savingCategory }">{{ savingCategory ? 'progress_activity' : 'check' }}</span>
                {{ savingCategory ? 'Saving...' : editingCategory ? 'Save Changes' : 'Create Category' }}
              </button>
            </footer>
          </form>
        </section>
      </div>

      <div v-if="categoryToDeactivate && canEdit" class="fixed inset-0 z-[90] flex items-center justify-center p-space-md">
        <button class="absolute inset-0 h-full w-full cursor-default bg-on-surface/30 backdrop-blur-[2px]" aria-label="Cancel deactivation" type="button" @click="categoryToDeactivate = null"></button>
        <section class="relative flex w-full max-w-md flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-xl shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="deactivate-dialog-title">
          <div class="flex items-start gap-space-md">
            <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-error-container text-on-error-container">
              <span class="material-symbols-outlined text-[22px]">warning</span>
            </div>
            <div>
              <h2 id="deactivate-dialog-title" class="text-headline-md leading-tight text-on-surface">Deactivate Category?</h2>
              <p class="mt-1 text-body-sm text-on-surface-variant">
                <span v-if="categoryToDeactivate">Category <strong class="font-semibold text-on-surface">“{{ categoryToDeactivate.name }}”</strong> will be hidden from new part entries and repair estimates.</span>
              </p>
            </div>
          </div>
          <div class="flex items-start gap-space-xs rounded-lg bg-surface-container-low p-space-sm text-body-sm text-on-surface-variant">
            <span class="material-symbols-outlined mt-0.5 text-[16px] text-outline">info</span>
            <span>Existing parts and historical repair orders remain fully unaffected.</span>
          </div>
          <div class="flex items-center justify-end gap-space-sm pt-space-xs">
            <button class="h-9 rounded-lg bg-surface-container px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-60" type="button" :disabled="deactivating" @click="categoryToDeactivate = null">
              Cancel
            </button>
            <button class="h-9 rounded-lg bg-error px-space-md text-label-lg text-on-error shadow-sm transition-colors hover:opacity-90 disabled:opacity-60" type="button" :disabled="deactivating" @click="deactivateCategory">
              {{ deactivating ? 'Deactivating...' : 'Deactivate Category' }}
            </button>
          </div>
        </section>
      </div>
    </Teleport>
  </section>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, ref, watch } from 'vue'
import { createPartCategory, deactivatePartCategory, getPartCategories, updatePartCategory } from '../api/partCategories.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.PartCategoriesCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.PartCategoriesEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canExport = computed(() => hasPermission(PERMISSIONS.PartCategoriesExport))
const categories = ref([])
const totalCount = ref(0)
const loading = ref(false)
const loadError = ref('')
const savingCategory = ref(false)
const deactivating = ref(false)
const exportLoading = ref(false)
const search = ref('')
const sortOrder = ref('asc')
const pageSize = ref(10)
const currentPage = ref(1)
const drawerOpen = ref(false)
const categoryName = ref('')
const editingCategory = ref(null)
const validationError = ref('')
const categoryToDeactivate = ref(null)
const searchInput = ref(null)
const categoryNameField = ref(null)
let requestId = 0
let searchTimer = null
let searchPending = false

const pageCount = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const pageNumbers = computed(() => Array.from({ length: pageCount.value }, (_, index) => index + 1))
const pageCategories = computed(() => sortOrder.value === 'asc' ? categories.value : categories.value.slice().reverse())
const rangeStart = computed(() => totalCount.value ? (currentPage.value - 1) * pageSize.value + 1 : 0)
const rangeEnd = computed(() => Math.min(currentPage.value * pageSize.value, totalCount.value))

watch([search, pageSize, currentPage, sortOrder], ([term], [previousTerm]) => {
  if (term !== previousTerm) {
    searchPending = true
    if (currentPage.value !== 1) currentPage.value = 1
    if (searchTimer) clearTimeout(searchTimer)
    searchTimer = setTimeout(() => {
      searchPending = false
      loadCategories()
    }, 350)
    return
  }
  if (!searchPending) loadCategories()
})

watch(pageCount, (count) => {
  if (currentPage.value > count) currentPage.value = count
})

function monogram(name) {
  const words = String(name || '').trim().split(/[\s-]+/).filter(Boolean)
  if (words.length > 1) return `${words[0][0]}${words[1][0]}`.toUpperCase()
  return words[0]?.slice(0, 2).toUpperCase() || '--'
}

const avatarTones = [
  'bg-primary-fixed text-on-primary-fixed',
  'bg-surface-container text-on-surface-variant',
  'bg-tertiary-fixed text-on-tertiary-fixed-variant',
  'bg-secondary-container text-on-secondary-fixed',
]

function avatarTone(id) {
  return avatarTones[Math.abs(Number(id) || 0) % avatarTones.length]
}

function clearSearch() {
  search.value = ''
  searchInput.value?.focus()
}

async function openCreate() {
  if (!canCreate.value) return
  editingCategory.value = null
  categoryName.value = ''
  validationError.value = ''
  drawerOpen.value = true
  await nextTick()
  categoryNameField.value?.focus()
}

async function openEdit(category) {
  if (!canEdit.value) return
  editingCategory.value = { id: category.id, name: category.name }
  categoryName.value = category.name
  validationError.value = ''
  drawerOpen.value = true
  await nextTick()
  categoryNameField.value?.focus()
}

function closeDrawer() {
  if (savingCategory.value) return
  drawerOpen.value = false
  validationError.value = ''
}

async function saveCategory() {
  if (!(editingCategory.value ? canEdit.value : canCreate.value)) return
  const name = categoryName.value.trim()
  if (!name) {
    validationError.value = 'Category name cannot be blank.'
    return
  }
  if (savingCategory.value) return

  savingCategory.value = true
  validationError.value = ''
  try {
    if (editingCategory.value) {
      await updatePartCategory(editingCategory.value.id, name)
      toast.success(`Category updated to "${name}".`)
    } else {
      await createPartCategory(name)
      toast.success(`Category "${name}" created successfully.`)
    }
    drawerOpen.value = false
    await loadCategories()
  } catch (error) {
    if (error?.response?.status === 400 || error?.response?.status === 409) {
      validationError.value = toErrorMessage(error, 'The category name could not be saved.')
    } else {
      toast.error(toErrorMessage(error, 'Unable to save the part category.'))
    }
  } finally {
    savingCategory.value = false
  }
}

async function deactivateCategory() {
  const category = categoryToDeactivate.value
  if (!canEdit.value || !category || deactivating.value) return
  deactivating.value = true
  try {
    await deactivatePartCategory(category.id)
    categoryToDeactivate.value = null
    toast.success(`Category "${category.name}" deactivated.`)
    await loadCategories()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to deactivate the part category.'))
  } finally {
    deactivating.value = false
  }
}

async function loadCategories() {
  const currentRequestId = ++requestId
  loading.value = true
  loadError.value = ''
  try {
    const params = {
      PageNumber: sortOrder.value === 'asc' ? currentPage.value : 1,
      PageSize: pageSize.value,
    }
    const term = search.value.trim()
    if (term) params.SearchTerm = term

    let response = await getPartCategories(params)
    let records = response?.data ?? response?.Data
    const total = Number(response?.totalCount ?? response?.TotalCount)
    if (!Array.isArray(records) || !Number.isFinite(total)) {
      throw new Error('The part categories endpoint returned an invalid response.')
    }
    if (currentRequestId !== requestId) return

    totalCount.value = total
    const lastPage = Math.max(1, Math.ceil(total / pageSize.value))
    if (currentPage.value > lastPage) {
      currentPage.value = lastPage
      return
    }

    if (sortOrder.value === 'desc') {
      const backendPage = lastPage - currentPage.value + 1
      if (backendPage !== 1) {
        response = await getPartCategories({ ...params, PageNumber: backendPage })
        records = response?.data ?? response?.Data
        if (!Array.isArray(records)) throw new Error('The part categories endpoint returned an invalid response.')
        if (currentRequestId !== requestId) return
      }
      records = records.slice().reverse()
    }
    categories.value = records
  } catch (error) {
    if (currentRequestId !== requestId) return
    categories.value = []
    totalCount.value = 0
    loadError.value = toErrorMessage(error, 'Unable to load part categories.')
  } finally {
    if (currentRequestId === requestId) loading.value = false
  }
}

async function exportCategories() {
  if (!canExport.value || exportLoading.value || !totalCount.value) return
  exportLoading.value = true
  try {
    await downloadCsv('/part-categories/export/csv', csvFileName('part-categories'))
    toast.success('Part categories exported successfully.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export part categories.'))
  } finally {
    exportLoading.value = false
  }
}

function handleKeydown(event) {
  if ((event.metaKey || event.ctrlKey) && event.key.toLowerCase() === 'k') {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if (event.key === 'Escape') {
    if (drawerOpen.value) closeDrawer()
    if (categoryToDeactivate.value && !deactivating.value) categoryToDeactivate.value = null
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
  loadCategories()
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
  if (searchTimer) clearTimeout(searchTimer)
  requestId += 1
})
</script>
