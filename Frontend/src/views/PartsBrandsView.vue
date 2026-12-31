<template>
  <section class="mx-auto w-full max-w-[1680px] p-space-md sm:p-space-xl">
    <div class="mb-space-lg flex flex-col justify-between gap-space-md sm:flex-row sm:items-end">
      <div>
        <nav class="mb-1 flex flex-wrap items-center gap-1.5 text-label-md text-on-surface-variant" aria-label="Breadcrumb">
          <span>Operations</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span>Inventory &amp; Management</span>
          <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
          <span class="font-semibold text-on-surface">Parts Brands</span>
        </nav>
        <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Parts Brands</h1>
      </div>
      <div class="flex shrink-0 items-center gap-space-sm self-start sm:self-auto">
        <button
          v-if="canExport"
          class="flex h-9 items-center gap-1.5 rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low"
          type="button"
          :disabled="exportLoading || !totalCount"
          @click="exportBrands"
        >
          <span class="material-symbols-outlined text-headline-md text-secondary" :class="{ 'animate-spin': exportLoading }">{{ exportLoading ? 'progress_activity' : 'file_download' }}</span>
          {{ exportLoading ? 'Exporting...' : 'Export CSV' }}
        </button>
        <button
          v-if="canCreate"
          class="flex h-9 items-center gap-1.5 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary-container"
          type="button"
          @click="openCreate"
        >
          <span class="material-symbols-outlined text-headline-md">add</span>
          Add New Brand
        </button>
      </div>
    </div>

    <div class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm">
      <div class="flex flex-col justify-between gap-space-md p-space-md md:flex-row md:items-center">
        <div class="relative w-full max-w-xl">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-headline-md text-outline">search</span>
          <input
            ref="searchInput"
            v-model="search"
            class="h-9 w-full rounded-lg bg-surface-container-low pl-10 pr-20 text-body-sm text-on-surface placeholder:text-outline transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
            placeholder="Search brands by name..."
            type="search"
            aria-label="Search brands by name"
          />
          <kbd v-if="!search" class="absolute right-2.5 top-1/2 -translate-y-1/2 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">⌘K</kbd>
          <button
            v-if="search"
            class="absolute right-2.5 top-1/2 -translate-y-1/2 rounded bg-surface-container-low px-1.5 py-1 text-label-sm text-secondary transition-colors hover:text-on-surface"
            type="button"
            aria-label="Clear search"
            @click="clearSearch"
          >
            <span class="material-symbols-outlined block text-[16px]">close</span>
          </button>
        </div>
        <div class="flex items-center justify-between gap-space-sm md:justify-end">
          <div class="flex items-center gap-1.5 rounded-md bg-surface-container-low px-space-sm py-1 text-on-surface-variant">
            <span class="text-label-sm uppercase text-outline">Total:</span>
            <span class="text-label-md font-semibold text-primary">{{ totalCount }}</span>
            <span class="text-label-sm text-outline">active brands</span>
          </div>
          <div class="h-5 w-px bg-outline-variant/60"></div>
          <button
            class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface transition-colors hover:bg-surface-container-high"
            type="button"
            :aria-label="sortAscending ? 'Sort A to Z' : 'Sort Z to A'"
            @click="toggleSort"
          >
            <span class="material-symbols-outlined text-[16px] text-outline">swap_vert</span>
            <span>Sort: {{ sortAscending ? 'A to Z' : 'Z to A' }}</span>
            <span class="material-symbols-outlined text-[16px] text-outline">expand_more</span>
          </button>
        </div>
      </div>

      <div class="flex items-center justify-between gap-space-sm bg-surface-container-low px-space-md py-2 text-label-sm text-on-surface-variant">
        <div class="flex items-center gap-1.5">
          <span class="material-symbols-outlined text-[14px] text-primary">info</span>
          <span>Brands registered here automatically populate parts ingestion forms and inventory search lookups.</span>
        </div>
        <span class="hidden shrink-0 text-outline sm:inline">Reference Table ID: #REF-BRANDS-01</span>
      </div>

      <div v-if="loadError && !brands.length" class="flex flex-col items-center justify-center px-4 py-16 text-center" role="alert">
        <div class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-error-container text-error">
          <span class="material-symbols-outlined text-[24px]">cloud_off</span>
        </div>
        <p class="text-headline-sm text-on-surface">Unable to load part brands</p>
        <p class="mt-1 max-w-sm text-body-sm text-outline">{{ loadError }}</p>
        <button
          class="mt-space-md h-8 rounded-lg bg-primary-container px-space-md text-label-md text-on-primary transition-colors hover:bg-primary disabled:opacity-60"
          type="button"
          :disabled="loading"
          @click="loadBrands"
        >
          Retry
        </button>
      </div>

      <div v-else-if="loading && !brands.length" class="space-y-0 px-space-md py-2" aria-label="Loading part brands" aria-live="polite">
        <div v-for="row in 6" :key="row" class="flex items-center gap-space-md border-b border-outline-variant/20 py-3">
          <div class="h-8 w-8 animate-pulse rounded-lg bg-surface-container"></div>
          <div class="h-4 w-40 animate-pulse rounded bg-surface-container"></div>
        </div>
      </div>

      <ScrollableTable v-else-if="pageBrands.length" scroll-class="w-full">
        <div v-if="loadError" class="flex items-center justify-between gap-space-sm bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
          <span>{{ loadError }}</span>
          <button class="shrink-0 rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadBrands">Retry</button>
        </div>
        <table class="w-full min-w-[480px] border-collapse text-left">
          <thead class="bg-surface-container-low text-label-md text-outline">
            <tr>
              <th class="w-14 px-space-md py-2.5 font-semibold uppercase tracking-wider" scope="col">
                <span class="sr-only">Brand initials</span>
              </th>
              <th class="px-space-md py-2.5 font-semibold uppercase tracking-wider" scope="col">Brand Name</th>
              <th v-if="canManage" class="w-44 px-space-md py-2.5 text-right font-semibold uppercase tracking-wider" scope="col">Actions</th>
            </tr>
          </thead>
          <tbody class="text-body-md">
            <tr
              v-for="brand in pageBrands"
              :key="brand.id"
              class="group transition-colors hover:bg-surface-container-low"
            >
              <td class="px-space-md py-3">
                <div class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-high text-label-md font-semibold text-primary">
                  {{ monogram(brand.name) }}
                </div>
              </td>
              <td class="px-space-md py-3">
                <div class="flex items-center gap-space-xs">
                  <span class="text-headline-sm text-on-surface">{{ brand.name }}</span>
                </div>
              </td>
              <td v-if="canManage" class="px-space-md py-3 text-right">
                <div class="flex items-center justify-end gap-1">
                  <button
                    v-if="canEdit"
                    class="flex h-8 items-center gap-1 rounded-lg px-2.5 text-label-md text-on-surface transition-colors hover:bg-surface-container-highest"
                    type="button"
                    :aria-label="`Edit ${brand.name}`"
                    @click="openEdit(brand)"
                  >
                    <span class="material-symbols-outlined text-[15px] text-outline">edit</span>
                    <span>Edit</span>
                  </button>
                  <button
                    v-if="canDelete"
                    class="flex h-8 w-8 items-center justify-center rounded-lg text-error transition-colors hover:bg-error-container"
                    type="button"
                    :aria-label="`Delete ${brand.name}`"
                    @click="openDelete(brand)"
                  >
                    <span class="material-symbols-outlined text-[16px]">delete</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>

      <div v-else-if="!loadError" class="flex flex-col items-center justify-center px-4 py-16 text-center">
        <div class="mb-space-sm flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-outline">
          <span class="material-symbols-outlined text-[24px]">search_off</span>
        </div>
        <p class="text-headline-sm text-on-surface">No matching brands found</p>
        <p class="mt-1 max-w-sm text-body-sm text-outline">
          No part brand records match your search criteria. Try another keyword or create a new brand.
        </p>
        <button
          v-if="canCreate"
          class="mt-space-md h-8 rounded-lg bg-primary-container px-space-md text-label-md text-on-primary transition-colors hover:bg-primary"
          type="button"
          @click="openCreate"
        >
          + Add New Brand
        </button>
      </div>

      <div class="flex flex-col items-center justify-between gap-space-md bg-surface-container-lowest p-space-md sm:flex-row">
        <div class="flex flex-wrap items-center gap-space-md text-body-sm text-on-surface-variant">
          <span>
            Showing <strong class="font-semibold text-on-surface">{{ rangeStart }}</strong> -
            <strong class="font-semibold text-on-surface">{{ rangeEnd }}</strong> of
            <strong class="font-semibold text-on-surface">{{ totalCount }}</strong> brands
          </span>
          <label class="flex items-center gap-1.5">
            <span class="text-label-sm text-outline">Per page:</span>
            <select
              v-model.number="pageSize"
              class="h-7 rounded-md bg-surface-container-low px-2 text-label-md text-on-surface focus:outline-none focus:ring-1 focus:ring-primary"
              aria-label="Brands per page"
            >
              <option :value="10">10</option>
              <option :value="20">20</option>
              <option :value="50">50</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1">
          <button
            class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-on-surface transition-colors hover:bg-surface-container-high disabled:pointer-events-none disabled:opacity-50"
            type="button"
            aria-label="First brands page"
            :disabled="currentPage === 1"
            @click="currentPage = 1"
          >
            <span class="material-symbols-outlined text-[16px]">first_page</span>
          </button>
          <button
            class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-2.5 text-label-md text-on-surface transition-colors hover:bg-surface-container-high disabled:pointer-events-none disabled:opacity-50"
            type="button"
            :disabled="currentPage === 1"
            @click="currentPage -= 1"
          >
            <span class="material-symbols-outlined text-[16px]">chevron_left</span>
            <span class="hidden sm:inline">Previous</span>
          </button>
          <button
            v-for="page in pageNumbers"
            :key="page"
            class="flex h-8 w-8 items-center justify-center rounded-lg text-label-md transition-colors"
            :class="page === currentPage ? 'bg-primary-container text-on-primary shadow-sm' : 'bg-surface-container-low text-on-surface hover:bg-surface-container-high'"
            type="button"
            :aria-current="page === currentPage ? 'page' : undefined"
            :aria-label="`Page ${page}`"
            @click="currentPage = page"
          >
            {{ page }}
          </button>
          <button
            class="flex h-8 items-center gap-1 rounded-lg bg-surface-container-low px-2.5 text-label-md text-on-surface transition-colors hover:bg-surface-container-high disabled:pointer-events-none disabled:opacity-50"
            type="button"
            :disabled="currentPage === pageCount"
            @click="currentPage += 1"
          >
            <span class="hidden sm:inline">Next</span>
            <span class="material-symbols-outlined text-[16px]">chevron_right</span>
          </button>
          <button
            class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-low text-on-surface transition-colors hover:bg-surface-container-high disabled:pointer-events-none disabled:opacity-50"
            type="button"
            aria-label="Last brands page"
            :disabled="currentPage === pageCount"
            @click="currentPage = pageCount"
          >
            <span class="material-symbols-outlined text-[16px]">last_page</span>
          </button>
        </div>
      </div>
    </div>
  </section>

  <Teleport to="body">
    <div
      v-if="brandDialogOpen && (editingBrand ? canEdit : canCreate)"
      class="fixed inset-0 z-[80] flex items-center justify-center bg-[#0F172A]/20 p-space-md backdrop-blur-[2px]"
      @click.self="closeBrandDialog"
    >
      <section
        class="w-full max-w-md overflow-hidden rounded-xl bg-surface-container-lowest shadow-[0_12px_24px_-4px_rgba(15,23,42,0.12)]"
        role="dialog"
        aria-modal="true"
        aria-labelledby="brand-dialog-title"
      >
        <header class="flex items-center justify-between bg-surface-container-low px-space-lg py-space-md">
          <div class="flex items-center gap-space-xs">
            <span class="material-symbols-outlined text-[20px] text-primary">sell</span>
            <h2 id="brand-dialog-title" class="text-headline-sm text-on-surface">
              {{ editingBrand ? `Edit Brand: ${editingBrand.name}` : 'Add New Brand' }}
            </h2>
          </div>
          <button
            class="flex h-7 w-7 items-center justify-center rounded-lg text-outline transition-colors hover:bg-surface-container-high hover:text-on-surface"
            type="button"
            aria-label="Close dialog"
            :disabled="savingBrand"
            @click="closeBrandDialog"
          >
            <span class="material-symbols-outlined text-[18px]">close</span>
          </button>
        </header>
        <form class="flex flex-col gap-space-md p-space-lg" @submit.prevent="saveBrand">
          <div class="flex flex-col gap-1.5">
            <div class="flex items-center justify-between">
              <label class="text-label-lg text-on-surface" for="brand-name-input">
                Brand Name <span class="text-error">*</span>
              </label>
              <span class="text-label-sm text-outline">{{ brandName.length }} / 60</span>
            </div>
            <input
              id="brand-name-input"
              ref="brandNameField"
              v-model="brandName"
              class="h-10 w-full rounded-lg bg-surface-container-low px-space-md text-body-md text-on-surface placeholder:text-outline transition-colors focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20"
              :class="{ 'ring-2 ring-error/20': validationError }"
              maxlength="60"
              placeholder="Enter brand name (e.g. Bosch, Brembo)"
              required
              type="text"
              :aria-invalid="Boolean(validationError)"
              aria-describedby="brand-name-help"
              :disabled="savingBrand"
              @input="validationError = ''"
            />
            <p v-if="validationError" class="flex items-center gap-1 text-label-sm text-error" role="alert">
              <span class="material-symbols-outlined text-[14px]">warning</span>
              {{ validationError }}
            </p>
            <p id="brand-name-help" class="mt-1 text-body-sm leading-snug text-outline">
              Brand name must be unique. It will be referenced across all spare parts, incoming supplier orders, and work orders.
            </p>
          </div>

          <div class="flex items-center gap-space-sm rounded-lg bg-surface-container-low p-space-sm">
            <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-surface-container-high text-headline-sm font-semibold text-primary">
              {{ brandName.trim() ? monogram(brandName) : '--' }}
            </div>
            <div class="flex min-w-0 flex-col">
              <span class="text-label-sm uppercase tracking-wider text-outline">Preview Monogram</span>
              <span class="truncate text-label-md text-on-surface">{{ brandName.trim() || 'No name entered' }}</span>
            </div>
          </div>

          <div class="mt-space-xs flex items-center justify-end gap-space-sm">
            <button
              class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface transition-colors hover:bg-surface-container-high"
              type="button"
              :disabled="savingBrand"
              @click="closeBrandDialog"
            >
              Cancel
            </button>
            <button
              class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary"
              type="submit"
              :disabled="savingBrand"
            >
              <span class="material-symbols-outlined text-[16px]" :class="{ 'animate-spin': savingBrand }">{{ savingBrand ? 'progress_activity' : 'check' }}</span>
              {{ savingBrand ? 'Saving...' : editingBrand ? 'Save Changes' : 'Create Brand' }}
            </button>
          </div>
        </form>
      </section>
    </div>

    <div
      v-if="brandToDelete && canDelete"
      class="fixed inset-0 z-[80] flex items-center justify-center bg-[#0F172A]/20 p-space-md backdrop-blur-[2px]"
      @click.self="brandToDelete = null"
    >
      <section
        class="flex w-full max-w-sm flex-col gap-space-md rounded-xl bg-surface-container-lowest p-space-lg shadow-[0_12px_24px_-4px_rgba(15,23,42,0.12)]"
        role="dialog"
        aria-modal="true"
        aria-labelledby="delete-dialog-title"
      >
        <div class="flex items-center gap-space-sm">
          <div class="flex h-10 w-10 items-center justify-center rounded-full bg-error-container text-error">
            <span class="material-symbols-outlined text-[20px]">delete</span>
          </div>
          <div class="flex flex-col">
            <h2 id="delete-dialog-title" class="text-headline-sm text-on-surface">Delete Brand</h2>
            <span class="text-label-sm text-outline">Action is permanent</span>
          </div>
        </div>
        <p class="text-body-md text-on-surface-variant">
          Are you sure you want to delete <strong class="font-semibold text-on-surface">“{{ brandToDelete.name }}”</strong>?
          Parts currently referencing this brand will retain the text record, but it will be removed from future selection lookups.
        </p>
        <div class="flex items-center justify-end gap-space-sm pt-space-xs">
          <button
            class="h-8 rounded-lg bg-surface-container-low px-space-md text-label-md text-on-surface transition-colors hover:bg-surface-container-high"
            type="button"
            :disabled="deletingBrand"
            @click="brandToDelete = null"
          >
            Cancel
          </button>
          <button
            class="flex h-8 items-center gap-1 rounded-lg bg-error px-space-md text-label-md text-on-error transition-opacity hover:opacity-90"
            type="button"
            :disabled="deletingBrand"
            @click="confirmDelete"
          >
            {{ deletingBrand ? 'Deleting...' : 'Delete Brand' }}
          </button>
        </div>
      </section>
    </div>
  </Teleport>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, ref, watch } from 'vue'
import { createPartBrand, deletePartBrand, exportPartBrands, getPartBrands, updatePartBrand } from '../api/partBrands.js'
import { toErrorMessage } from '../api/auth.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { todayDateKey } from '../utils/dateTime.js'

const { hasPermission } = useCurrentUser()
const canCreate = computed(() => hasPermission(PERMISSIONS.PartBrandsCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.PartBrandsEdit))
const canDelete = computed(() => hasPermission(PERMISSIONS.PartBrandsDelete))
const canManage = computed(() => canCreate.value || canEdit.value || canDelete.value)
const canExport = computed(() => hasPermission(PERMISSIONS.PartBrandsExport))
const brands = ref([])
const totalCount = ref(0)
const loading = ref(false)
const loadError = ref('')
const savingBrand = ref(false)
const deletingBrand = ref(false)
const exportLoading = ref(false)
const search = ref('')
const sortAscending = ref(true)
const pageSize = ref(10)
const currentPage = ref(1)
const brandDialogOpen = ref(false)
const brandName = ref('')
const editingBrand = ref(null)
const validationError = ref('')
const brandToDelete = ref(null)
const searchInput = ref(null)
const brandNameField = ref(null)
let brandsRequestId = 0
let searchTimer = null
let searchPending = false

const pageCount = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const pageNumbers = computed(() => Array.from({ length: pageCount.value }, (_, index) => index + 1))
const pageBrands = computed(() => sortAscending.value ? brands.value : brands.value.slice().reverse())
const rangeStart = computed(() => (totalCount.value ? (currentPage.value - 1) * pageSize.value + 1 : 0))
const rangeEnd = computed(() => Math.min(currentPage.value * pageSize.value, totalCount.value))

watch([search, pageSize, currentPage, sortAscending], ([term], [previousTerm]) => {
  if (term !== previousTerm) {
    searchPending = true
    if (currentPage.value !== 1) currentPage.value = 1
    if (searchTimer) clearTimeout(searchTimer)
    searchTimer = setTimeout(() => {
      searchPending = false
      loadBrands()
    }, 350)
    return
  }
  if (searchPending) return
  loadBrands()
})

watch(pageCount, (count) => {
  if (currentPage.value > count) currentPage.value = count
})

function monogram(name) {
  const parts = name.trim().split(/[\s-]+/).filter(Boolean)
  if (parts.length > 1) return `${parts[0][0]}${parts[1][0]}`.toUpperCase()
  return name.trim().slice(0, 2).toUpperCase() || '--'
}

function clearSearch() {
  search.value = ''
  searchInput.value?.focus()
}

function toggleSort() {
  sortAscending.value = !sortAscending.value
  currentPage.value = 1
}

async function openCreate() {
  if (!canCreate.value) return
  editingBrand.value = null
  brandName.value = ''
  validationError.value = ''
  brandDialogOpen.value = true
  await nextTick()
  brandNameField.value?.focus()
}

async function openEdit(brand) {
  if (!canEdit.value) return
  editingBrand.value = { id: brand.id, name: brand.name }
  brandName.value = brand.name
  validationError.value = ''
  brandDialogOpen.value = true
  await nextTick()
  brandNameField.value?.focus()
}

function closeBrandDialog() {
  brandDialogOpen.value = false
  validationError.value = ''
}

async function saveBrand() {
  if (!(editingBrand.value ? canEdit.value : canCreate.value)) return
  const name = brandName.value.trim()
  if (!name) {
    validationError.value = 'Brand name cannot be blank.'
    return
  }

  if (savingBrand.value) return
  savingBrand.value = true
  validationError.value = ''
  try {
    if (editingBrand.value) {
      await updatePartBrand(editingBrand.value.id, name)
      toast.success(`Brand updated to "${name}".`)
    } else {
      await createPartBrand(name)
      toast.success(`Brand "${name}" created successfully.`)
    }
    closeBrandDialog()
    await loadBrands()
  } catch (error) {
    if (error?.response?.status === 409 || error?.response?.status === 400) {
      validationError.value = toErrorMessage(error, 'The brand name could not be saved.')
    } else {
      toast.error(toErrorMessage(error, 'Unable to save the part brand.'))
    }
  } finally {
    savingBrand.value = false
  }
}

function openDelete(brand) {
  if (!canDelete.value) return
  brandToDelete.value = brand
}

async function confirmDelete() {
  const target = brandToDelete.value
  if (!canDelete.value || !target || deletingBrand.value) return
  deletingBrand.value = true
  try {
    await deletePartBrand(target.id)
    brandToDelete.value = null
    toast.success(`Brand "${target.name}" was removed.`)
    await loadBrands()
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to delete the part brand.'))
  } finally {
    deletingBrand.value = false
  }
}

async function loadBrands() {
  const requestId = ++brandsRequestId
  loading.value = true
  loadError.value = ''
  try {
    const params = { PageNumber: sortAscending.value ? currentPage.value : 1, PageSize: pageSize.value }
    const term = search.value.trim()
    if (term) params.SearchTerm = term

    let response = await getPartBrands(params)
    let records = response?.data ?? response?.Data
    const total = Number(response?.totalCount ?? response?.TotalCount)
    if (!Array.isArray(records) || !Number.isFinite(total)) {
      throw new Error('The parts brands endpoint returned an invalid response.')
    }
    if (requestId !== brandsRequestId) return

    totalCount.value = total
    const lastPage = Math.max(1, Math.ceil(total / pageSize.value))
    if (currentPage.value > lastPage) {
      currentPage.value = lastPage
      return
    }

    if (!sortAscending.value) {
      const backendPage = lastPage - currentPage.value + 1
      if (backendPage !== 1) {
        response = await getPartBrands({ ...params, PageNumber: backendPage })
        records = response?.data ?? response?.Data
        if (!Array.isArray(records)) {
          throw new Error('The parts brands endpoint returned an invalid response.')
        }
        if (requestId !== brandsRequestId) return
      }
      records = records.slice().reverse()
    }
    brands.value = records
  } catch (error) {
    if (requestId !== brandsRequestId) return
    brands.value = []
    totalCount.value = 0
    loadError.value = toErrorMessage(error, 'Unable to load part brands.')
  } finally {
    if (requestId === brandsRequestId) loading.value = false
  }
}

async function exportBrands() {
  if (!canExport.value || exportLoading.value || !totalCount.value) return
  exportLoading.value = true
  try {
    const term = search.value.trim()
    const params = term ? { searchTerm: term } : {}
    const response = await exportPartBrands(params)
    const blob = new Blob([response.data], { type: 'text/csv;charset=utf-8;' })
    const url = URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = `parts-brands-${todayDateKey()}.csv`
    document.body.appendChild(link)
    link.click()
    link.remove()
    URL.revokeObjectURL(url)
    toast.success('Parts brands exported successfully.')
  } catch (error) {
    toast.error(toErrorMessage(error, 'Unable to export part brands.'))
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
    if (brandDialogOpen.value) closeBrandDialog()
    if (brandToDelete.value) brandToDelete.value = null
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
  loadBrands()
})
onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
  if (searchTimer) clearTimeout(searchTimer)
  brandsRequestId += 1
})
</script>
