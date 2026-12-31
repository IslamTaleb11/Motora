<template>
  <section class="mx-auto w-full max-w-[1680px] px-space-md pb-space-2xl pt-space-md sm:px-space-xl">
    <header class="mb-space-lg flex flex-col gap-space-sm">
      <nav class="flex flex-wrap items-center gap-space-xs text-label-md text-on-surface-variant" aria-label="Breadcrumb">
        <span>Operations</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span>Inventory &amp; Management</span>
        <span class="material-symbols-outlined text-[14px] text-outline">chevron_right</span>
        <span class="font-semibold text-on-surface">Supplier Parts</span>
      </nav>
      <div class="flex flex-col justify-between gap-space-md md:flex-row md:items-center">
        <div>
          <h1 class="text-headline-xl font-semibold tracking-tight text-on-surface">Supplier Parts</h1>
          <p class="mt-1 max-w-3xl text-body-sm text-on-surface-variant">Manage supplier links, internal part SKUs, and vendor part numbers.</p>
        </div>
        <div class="flex flex-wrap items-center gap-space-sm">
          <button v-if="canExport" class="flex h-9 items-center gap-space-xs rounded-lg bg-surface-container-lowest px-space-md text-label-lg text-on-surface shadow-sm transition-colors hover:bg-surface-container-low disabled:opacity-50" type="button" :disabled="!links.length" title="Export the current page" @click="exportLinks">
            <span class="material-symbols-outlined text-[18px] text-secondary">file_download</span>
            Export Mappings
          </button>
          <button v-if="canCreatePartAndLink || canLinkExisting" class="flex h-9 items-center gap-space-xs rounded-lg bg-primary-container px-space-md text-label-lg font-medium text-on-primary shadow-sm transition-colors hover:bg-primary" type="button" @click="openCreate">
            <span class="material-symbols-outlined text-[18px]">add</span>
            Link Part to Supplier
          </button>
        </div>
      </div>
    </header>

    <div v-if="loadError" class="mb-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ loadError }}</span>
      <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" @click="loadLinks">Retry</button>
    </div>

    <section class="mb-space-lg grid grid-cols-1 gap-space-md sm:grid-cols-2 lg:grid-cols-4" aria-label="Supplier-part link statistics">
      <article v-for="card in summaryCards" :key="card.label" class="rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="flex items-center justify-between gap-space-sm">
          <span class="text-label-sm font-semibold uppercase tracking-wider text-on-surface-variant">{{ card.label }}</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg" :class="card.iconClass"><span class="material-symbols-outlined text-[18px]">{{ card.icon }}</span></span>
        </div>
        <div class="mt-space-md flex items-baseline justify-between gap-space-sm">
          <span class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ card.value }}</span>
          <span class="rounded-full bg-surface-container-high px-2 py-0.5 text-label-sm text-on-surface-variant">This page</span>
        </div>
      </article>
    </section>

    <section class="mb-space-md rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
      <div class="flex flex-col gap-space-md lg:flex-row lg:items-center lg:justify-between">
        <label class="relative min-w-[260px] flex-1 lg:max-w-lg">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
          <input v-model="search" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search supplier, part, SKU, or vendor part #..." type="search" aria-label="Search supplier part links" />
        </label>
        <div class="flex flex-wrap items-center gap-space-sm">
          <select v-model="filters.supplierId" class="h-9 min-w-40 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by supplier">
            <option value="">All suppliers</option>
            <option v-for="supplier in suppliers" :key="supplier.id" :value="String(supplier.id)">{{ supplier.name }}</option>
          </select>
          <select v-model="filters.status" class="h-9 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by link status">
            <option value="0">All statuses</option>
            <option value="1">Active</option>
            <option value="2">Inactive</option>
          </select>
          <select v-model="filters.categoryId" class="h-9 min-w-40 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by category">
            <option value="">All categories</option>
            <option v-for="category in categories" :key="category.id" :value="String(category.id)">{{ category.name }}</option>
          </select>
          <button class="flex h-9 items-center gap-1 rounded-lg bg-surface-container-low px-space-sm text-label-lg text-on-surface-variant transition-colors hover:bg-surface-container-high hover:text-on-surface" type="button" @click="clearFilters">
            <span class="material-symbols-outlined text-[16px]">filter_alt_off</span>
            Clear
          </button>
        </div>
      </div>
      <div class="mt-space-sm flex flex-wrap items-center justify-between gap-space-sm border-t border-outline-variant/20 pt-space-sm text-label-sm text-outline">
        <span>Showing <strong class="text-on-surface">{{ links.length }}</strong> of <strong class="text-on-surface">{{ totalCount }}</strong> matching links</span>
        <span v-if="lastUpdated">Updated {{ formatConfiguredTime(lastUpdated) }}</span>
      </div>
    </section>

    <section class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm" aria-label="Supplier-part links">
      <div v-if="loading && !links.length" class="flex items-center justify-center gap-space-sm px-space-md py-16 text-body-sm text-on-surface-variant">
        <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading supplier-part links...
      </div>
      <div v-else-if="loadError && !links.length" class="px-space-md py-16 text-center text-body-sm text-on-error-container">{{ loadError }}</div>
      <ScrollableTable v-else-if="links.length" scroll-class="supplier-parts-scroll w-full" role="region" aria-label="Supplier-part links table; scroll horizontally to see all columns" tabindex="0">
        <table class="w-full min-w-[1000px] border-collapse text-left">
          <thead>
            <tr class="bg-surface-container-low text-[11px] font-semibold uppercase tracking-wider text-on-surface-variant">
              <th class="whitespace-nowrap px-space-md py-3">Supplier</th>
              <th class="whitespace-nowrap px-space-md py-3">Part</th>
              <th class="whitespace-nowrap px-space-md py-3">Motora SKU</th>
              <th class="whitespace-nowrap px-space-md py-3">Supplier Part #</th>
              <th class="whitespace-nowrap px-space-md py-3">Category</th>
              <th class="whitespace-nowrap px-space-md py-3">Brand</th>
              <th class="whitespace-nowrap px-space-md py-3 text-right">Cost Price</th>
              <th class="whitespace-nowrap px-space-md py-3 text-right">Selling Price</th>
              <th class="whitespace-nowrap px-space-md py-3">Status</th>
              <th class="whitespace-nowrap px-space-md py-3">Linked Date</th>
              <th class="whitespace-nowrap px-space-md py-3 text-right">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-outline-variant/20 text-body-sm text-on-surface">
            <tr v-for="link in links" :key="link.supplierPartId" class="group transition-colors hover:bg-surface-container-low/70">
              <td class="whitespace-nowrap px-space-md py-3">
                <div class="flex items-center gap-space-sm">
                  <span class="flex h-8 w-8 items-center justify-center rounded-lg bg-surface-container-high text-[12px] font-bold text-primary">{{ initials(link.supplierName) }}</span>
                  <span class="flex flex-col">
                    <span class="font-medium text-on-surface">{{ link.supplierName }}</span>
                    <span class="text-label-sm text-outline">Supplier #{{ link.supplierId }}</span>
                  </span>
                </div>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 font-medium">{{ link.partName }}</td>
              <td class="whitespace-nowrap px-space-md py-3"><span class="rounded bg-surface-container-high px-2 py-0.5 font-mono text-[11px] font-semibold text-primary">{{ link.sku }}</span></td>
              <td class="whitespace-nowrap px-space-md py-3"><span class="rounded bg-surface-container px-2 py-0.5 font-mono text-[11px] text-on-surface">{{ link.supplierPartNumber || '—' }}</span></td>
              <td class="whitespace-nowrap px-space-md py-3"><span class="rounded-full bg-secondary-container px-2 py-0.5 text-label-sm text-on-secondary-fixed">{{ link.categoryName }}</span></td>
              <td class="whitespace-nowrap px-space-md py-3 text-on-surface-variant">{{ link.brandName }}</td>
              <td class="whitespace-nowrap px-space-md py-3 text-right font-mono text-secondary">{{ currency(link.costPrice) }}</td>
              <td class="whitespace-nowrap px-space-md py-3 text-right font-mono font-medium text-on-surface">{{ currency(link.sellingPrice) }}</td>
              <td class="whitespace-nowrap px-space-md py-3">
                <span class="inline-flex items-center gap-1.5 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="link.isActive ? 'bg-tertiary-fixed/40 text-on-tertiary-fixed-variant' : 'bg-surface-container text-on-surface-variant'">
                  <span class="h-1.5 w-1.5 rounded-full" :class="link.isActive ? 'bg-tertiary' : 'bg-outline'"></span>{{ link.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td class="whitespace-nowrap px-space-md py-3 text-on-surface-variant">{{ formatDate(link.createdAt) }}</td>
              <td class="whitespace-nowrap px-space-md py-3 text-right">
                <div class="flex items-center justify-end gap-1">
                  <button class="flex h-8 w-8 items-center justify-center rounded text-on-surface-variant transition-colors hover:bg-surface-container-highest hover:text-on-surface" type="button" title="View details" :aria-label="`View ${link.partName} link details`" @click="openDetails(link)">
                    <span class="material-symbols-outlined text-[17px]">visibility</span>
                  </button>
                  <button v-if="canEdit" class="flex h-8 w-8 items-center justify-center rounded text-on-surface-variant transition-colors hover:bg-surface-container-highest hover:text-primary" type="button" title="Edit supplier part number" :aria-label="`Edit supplier part number for ${link.partName}`" @click="openEdit(link)">
                    <span class="material-symbols-outlined text-[17px]">edit</span>
                  </button>
                  <button v-if="canDeactivate && link.isActive" class="flex h-8 w-8 items-center justify-center rounded text-on-surface-variant transition-colors hover:bg-error-container hover:text-error" type="button" title="Deactivate link" :aria-label="`Deactivate ${link.partName} supplier link`" @click="confirmStatusChange(link, false)">
                    <span class="material-symbols-outlined text-[17px]">block</span>
                  </button>
                  <button v-else-if="canReactivate" class="flex h-8 w-8 items-center justify-center rounded text-on-surface-variant transition-colors hover:bg-tertiary-fixed/40 hover:text-tertiary" type="button" title="Reactivate link" :aria-label="`Reactivate ${link.partName} supplier link`" @click="confirmStatusChange(link, true)">
                    <span class="material-symbols-outlined text-[17px]">refresh</span>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <div v-else class="flex flex-col items-center justify-center px-4 py-16 text-center">
        <span class="material-symbols-outlined mb-space-md flex h-12 w-12 items-center justify-center rounded-full bg-surface-container-low text-[24px] text-outline">hub</span>
        <h2 class="text-headline-md font-semibold text-on-surface">{{ hasFilters ? 'No supplier links match these filters' : 'No supplier links yet' }}</h2>
        <p class="mt-1 max-w-md text-body-sm text-on-surface-variant">Link an existing catalog part to a supplier, or create a part and link it in one step.</p>
        <button v-if="canCreatePartAndLink || canLinkExisting" class="mt-space-md flex h-9 items-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg text-on-primary transition-colors hover:bg-primary" type="button" @click="openCreate">
          <span class="material-symbols-outlined text-[18px]">add</span>Link Part to Supplier
        </button>
      </div>

      <footer v-if="totalCount" class="flex flex-col items-center justify-between gap-space-sm border-t border-outline-variant/20 px-space-md py-space-md sm:flex-row">
        <div class="flex items-center gap-space-md text-label-sm text-on-surface-variant">
          <span>Showing <strong>{{ rangeStart }}–{{ rangeEnd }}</strong> of <strong>{{ totalCount }}</strong> links</span>
          <label class="flex items-center gap-1.5 text-outline">Per page
            <select v-model.number="pageSize" class="h-8 rounded-lg bg-surface-container-low px-2 text-label-sm text-on-surface" @change="changePageSize">
              <option :value="10">10</option><option :value="20">20</option><option :value="50">50</option><option :value="100">100</option>
            </select>
          </label>
        </div>
        <div class="flex items-center gap-1">
          <button class="h-8 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:opacity-50" type="button" aria-label="First supplier parts page" :disabled="pageNumber <= 1 || loading" @click="changePage(1)">
            <span class="material-symbols-outlined text-[18px]">first_page</span>
          </button>
          <button class="h-8 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:opacity-50" type="button" :disabled="pageNumber <= 1 || loading" @click="changePage(pageNumber - 1)">Previous</button>
          <span class="px-space-sm text-label-sm text-outline">Page {{ pageNumber }} of {{ totalPages }}</span>
          <button class="h-8 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:opacity-50" type="button" :disabled="pageNumber >= totalPages || loading" @click="changePage(pageNumber + 1)">Next</button>
          <button class="h-8 rounded-lg bg-surface-container-low px-space-sm text-label-md text-on-surface disabled:opacity-50" type="button" aria-label="Last supplier parts page" :disabled="pageNumber >= totalPages || loading" @click="changePage(totalPages)">
            <span class="material-symbols-outlined text-[18px]">last_page</span>
          </button>
        </div>
      </footer>
    </section>

    <div v-if="formOpen && canManage" class="fixed inset-0 z-[70] flex justify-end bg-on-surface/35" role="presentation" @click.self="closeForm">
      <form class="flex h-full w-full max-w-2xl flex-col bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="supplier-part-form-title" @submit.prevent="saveForm">
        <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 px-space-lg py-space-md">
          <div>
            <p class="text-label-sm font-semibold uppercase tracking-wider text-primary">{{ formMode === 'edit' ? 'Update supplier catalog code' : 'Supplier catalog relationship' }}</p>
            <h2 id="supplier-part-form-title" class="mt-1 text-headline-lg font-semibold text-on-surface">{{ formMode === 'edit' ? 'Edit Supplier Link' : 'Link Part to Supplier' }}</h2>
            <p class="mt-0.5 text-body-sm text-on-surface-variant">{{ formMode === 'edit' ? 'Update the supplier’s part number for this relationship.' : 'Link an existing internal part or create a new part and link it.' }}</p>
          </div>
          <button class="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low hover:text-on-surface" type="button" aria-label="Close form" :disabled="saving" @click="closeForm"><span class="material-symbols-outlined">close</span></button>
        </header>

        <div class="flex-1 space-y-space-lg overflow-y-auto p-space-lg">
          <p v-if="formError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ formError }}</p>
          <p v-if="lookupError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ lookupError }}</p>

          <template v-if="formMode === 'edit'">
            <div class="rounded-xl bg-surface-container-low p-space-md">
              <p class="text-label-sm font-semibold uppercase tracking-wide text-outline">Supplier and part</p>
              <p class="mt-1 font-semibold text-on-surface">{{ form.supplierName }}</p>
              <p class="text-body-sm text-on-surface-variant">{{ form.partName }} · {{ form.sku }}</p>
            </div>
            <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Supplier Part Number / Vendor SKU
              <input v-model.trim="form.supplierPartNumber" class="h-10 rounded-lg bg-surface-container-low px-space-md font-mono text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="text" maxlength="255" placeholder="Vendor catalog reference" />
            </label>
          </template>

          <template v-else>
            <section class="space-y-space-sm">
              <h3 class="flex items-center gap-space-sm text-headline-sm font-semibold text-on-surface"><span class="flex h-6 w-6 items-center justify-center rounded-full bg-primary-container text-label-sm text-on-primary">1</span><span>Select Supplier <span class="font-bold text-error">*</span></span></h3>
              <select v-model.number="form.supplierId" class="h-10 w-full rounded-lg bg-surface-container-low px-space-md text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" required>
                <option :value="0" disabled>Select active supplier</option>
                <option v-for="supplier in activeSuppliers" :key="supplier.id" :value="supplier.id">{{ supplier.name }}</option>
              </select>
              <p v-if="!activeSuppliers.length" class="text-body-sm text-outline">No active suppliers are available.</p>
            </section>

            <section class="space-y-space-sm">
              <div class="flex items-center justify-between gap-space-sm">
                <h3 class="flex items-center gap-space-sm text-headline-sm font-semibold text-on-surface"><span class="flex h-6 w-6 items-center justify-center rounded-full bg-primary-container text-label-sm text-on-primary">2</span><span>Find or Create Part <span class="font-bold text-error">*</span></span></h3>
              </div>
              <div class="grid grid-cols-2 gap-1 rounded-lg bg-surface-container-low p-1">
                <button class="flex items-center justify-center gap-1.5 rounded-md py-2 text-label-lg transition-colors" :class="partMode === 'existing' ? 'bg-surface-container-lowest font-semibold text-primary shadow-sm' : 'text-on-surface-variant hover:text-on-surface'" type="button" @click="partMode = 'existing'">
                  <span class="material-symbols-outlined text-[16px]">manage_search</span>Find Existing
                </button>
                <button class="flex items-center justify-center gap-1.5 rounded-md py-2 text-label-lg transition-colors" :class="partMode === 'new' ? 'bg-surface-container-lowest font-semibold text-primary shadow-sm' : 'text-on-surface-variant hover:text-on-surface'" type="button" @click="partMode = 'new'">
                  <span class="material-symbols-outlined text-[16px]">add_box</span>Create New
                </button>
              </div>

              <template v-if="partMode === 'existing'">
                <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Part category <span class="font-bold text-error">*</span></span>
                  <select v-model.number="availableCategoryId" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20">
                    <option :value="0" disabled>Select category before searching</option>
                    <option v-for="category in categories" :key="category.id" :value="category.id">{{ category.name }}</option>
                  </select>
                </label>
                <label class="relative block">
                  <span class="material-symbols-outlined pointer-events-none absolute left-3 top-2.5 text-[18px] text-outline">search</span>
                  <input v-model="availableSearch" class="h-10 w-full rounded-lg bg-surface-container-low pl-9 pr-space-md text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20 disabled:opacity-60" type="search" :disabled="!form.supplierId || !availableCategoryId" placeholder="Search parts by name, SKU, or barcode..." />
                </label>
                <p v-if="!availableCategoryId" class="text-label-sm text-outline">Choose a category to search the catalog.</p>
                <div v-if="availableLoading" class="flex items-center gap-space-sm py-space-sm text-body-sm text-on-surface-variant"><span class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>Searching catalog...</div>
                <div v-else-if="availableSearch.trim() && availableParts.length" class="max-h-56 space-y-1 overflow-y-auto rounded-lg border border-outline-variant/30 p-1">
                  <button v-for="part in availableParts" :key="part.partId" class="flex w-full items-center justify-between gap-space-sm rounded-lg p-space-sm text-left transition-colors" :class="selectedPart?.partId === part.partId ? 'bg-primary/10 ring-1 ring-primary/30' : 'hover:bg-surface-container-low'" type="button" :disabled="part.alreadyLinked" @click="selectPart(part)">
                    <span class="min-w-0">
                      <span class="block truncate text-label-lg font-semibold text-on-surface">{{ part.partName }}</span>
                      <span class="block font-mono text-label-sm text-outline">{{ part.sku }} · {{ part.categoryName }} · {{ part.brandName }}</span>
                    </span>
                    <span v-if="part.alreadyLinked" class="shrink-0 text-label-sm text-outline">Already linked</span>
                    <span v-else-if="selectedPart?.partId === part.partId" class="material-symbols-outlined shrink-0 text-tertiary">check_circle</span>
                  </button>
                </div>
                <p v-else-if="availableSearch.trim() && !availableLoading" class="rounded-lg bg-surface-container-low p-space-sm text-body-sm text-outline">No unlinked parts match this search.</p>
                <div v-if="selectedPart" class="rounded-xl bg-surface-container-low p-space-md">
                  <p class="font-semibold text-on-surface">{{ selectedPart.partName }}</p>
                  <p class="font-mono text-label-sm text-primary">{{ selectedPart.sku }}</p>
                  <p class="mt-1 text-label-sm text-on-surface-variant">{{ selectedPart.categoryName }} · {{ selectedPart.brandName }} · In stock: {{ selectedPart.quantityInStock }}</p>
                </div>
              </template>

              <template v-else>
                <div class="grid grid-cols-1 gap-space-sm sm:grid-cols-2">
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Part name <span class="font-bold text-error">*</span></span>
                    <input v-model.trim="form.name" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="text" required maxlength="255" />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Internal SKU <span class="font-bold text-error">*</span></span>
                    <input v-model.trim="form.sku" class="h-10 rounded-lg bg-surface-container-low px-space-md font-mono text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="text" required maxlength="255" />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Category <span class="font-bold text-error">*</span></span>
                    <select v-model.number="form.categoryId" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" required>
                      <option :value="0" disabled>Select category</option>
                      <option v-for="category in categories" :key="category.id" :value="category.id">{{ category.name }}</option>
                    </select>
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Brand <span class="font-bold text-error">*</span></span>
                    <select v-model.number="form.brandId" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" required>
                      <option :value="0" disabled>Select brand</option>
                      <option v-for="brand in brands" :key="brand.id" :value="brand.id">{{ brand.name }}</option>
                    </select>
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Cost price <span class="font-bold text-error">*</span></span>
                    <input v-model.number="form.costPrice" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0" step="0.01" required />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Selling price <span class="font-bold text-error">*</span></span>
                    <input v-model.number="form.sellingPrice" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0" step="0.01" required />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface"><span>Minimum stock <span class="font-bold text-error">*</span></span>
                    <input v-model.number="form.minimumStock" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="number" min="0" step="1" required />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Location
                    <input v-model.trim="form.location" class="h-10 rounded-lg bg-surface-container-low px-space-md text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="text" maxlength="255" />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface sm:col-span-2">Barcode
                    <input v-model.trim="form.barcode" class="h-10 rounded-lg bg-surface-container-low px-space-md font-mono text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" type="text" maxlength="255" />
                  </label>
                  <label class="flex flex-col gap-1.5 text-label-lg text-on-surface sm:col-span-2">Description
                    <textarea v-model.trim="form.description" class="min-h-20 rounded-lg bg-surface-container-low px-space-md py-space-sm text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20"></textarea>
                  </label>
                </div>
              </template>
            </section>

            <section class="space-y-space-sm">
              <h3 class="flex items-center gap-space-sm text-headline-sm font-semibold text-on-surface"><span class="flex h-6 w-6 items-center justify-center rounded-full bg-primary-container text-label-sm text-on-primary">3</span>Supplier Part Information</h3>
              <label class="flex flex-col gap-1.5 text-label-lg text-on-surface">Supplier Part Number / Vendor SKU
                <input v-model.trim="form.supplierPartNumber" class="h-10 rounded-lg bg-surface-container-low px-space-md font-mono text-body-sm focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" type="text" maxlength="255" placeholder="e.g. BOS-0986494012" />
              </label>
            </section>
          </template>
        </div>

        <footer class="flex items-center justify-end gap-space-sm border-t border-outline-variant/30 bg-surface-container-low px-space-lg py-space-md">
          <button class="h-10 rounded-lg bg-surface-container px-space-lg text-label-lg text-on-surface transition-colors hover:bg-surface-container-high disabled:opacity-50" type="button" :disabled="saving" @click="closeForm">Cancel</button>
          <button class="flex h-10 items-center gap-space-xs rounded-lg bg-primary-container px-space-lg text-label-lg text-on-primary shadow-sm transition-colors hover:bg-primary disabled:opacity-50" type="submit" :disabled="!canSave || saving || !(formMode === 'edit' ? canEdit : partMode === 'existing' ? canLinkExisting : canCreatePartAndLink)">
            <span class="material-symbols-outlined text-[18px]">{{ saving ? 'progress_activity' : formMode === 'edit' ? 'save' : 'link' }}</span>
            {{ saving ? 'Saving...' : formMode === 'edit' ? 'Save changes' : partMode === 'new' ? 'Create Part & Link' : 'Link Part' }}
          </button>
        </footer>
      </form>
    </div>

    <div v-if="detailsOpen" class="fixed inset-0 z-[80] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="detailsOpen = false">
      <section class="max-h-[90vh] w-full max-w-xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="supplier-part-details-title">
        <header class="flex items-start justify-between gap-space-md border-b border-outline-variant/30 px-space-lg py-space-md">
          <div><p class="text-label-sm font-semibold uppercase tracking-wide text-outline">Supplier-part link</p><h2 id="supplier-part-details-title" class="mt-1 text-headline-lg font-semibold text-on-surface">{{ detailLoading ? 'Loading details...' : detail?.partName || 'Link details' }}</h2></div>
          <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low hover:text-on-surface" type="button" aria-label="Close details" @click="detailsOpen = false"><span class="material-symbols-outlined">close</span></button>
        </header>
        <div class="max-h-[65vh] space-y-space-md overflow-y-auto p-space-lg">
          <p v-if="detailError" class="rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ detailError }}</p>
          <div v-if="detail" class="grid grid-cols-1 gap-space-sm sm:grid-cols-2">
            <div v-for="item in detailRows" :key="item.label" class="rounded-lg bg-surface-container-low p-space-sm">
              <p class="text-label-sm uppercase tracking-wide text-outline">{{ item.label }}</p>
              <p class="mt-1 break-words text-body-sm font-medium text-on-surface">{{ item.value }}</p>
            </div>
          </div>
        </div>
        <footer class="flex justify-end border-t border-outline-variant/30 px-space-lg py-space-md">
          <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface hover:bg-surface-container-high" type="button" @click="detailsOpen = false">Close</button>
        </footer>
      </section>
    </div>

    <div v-if="statusTarget && (statusTarget.active ? canReactivate : canDeactivate)" class="fixed inset-0 z-[80] flex items-center justify-center bg-on-surface/40 p-4" role="presentation" @click.self="statusTarget = null">
      <section class="w-full max-w-md rounded-xl bg-surface-container-lowest p-space-lg shadow-2xl" role="alertdialog" aria-modal="true" aria-labelledby="supplier-part-status-title">
        <h2 id="supplier-part-status-title" class="text-headline-md font-semibold text-on-surface">{{ statusTarget.active ? 'Reactivate this supplier link?' : 'Deactivate this supplier link?' }}</h2>
        <p class="mt-space-sm text-body-sm text-on-surface-variant">{{ statusTarget.link.partName }} · {{ statusTarget.link.supplierName }}</p>
        <p v-if="statusError" class="mt-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">{{ statusError }}</p>
        <footer class="mt-space-lg flex justify-end gap-space-sm">
          <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg text-on-surface" type="button" :disabled="statusSaving" @click="statusTarget = null">Cancel</button>
          <button class="h-9 rounded-lg px-space-md text-label-lg text-on-primary disabled:opacity-50" :class="statusTarget.active ? 'bg-tertiary-container' : 'bg-error'" type="button" :disabled="statusSaving" @click="saveStatusChange">
            {{ statusSaving ? 'Saving...' : statusTarget.active ? 'Reactivate' : 'Deactivate' }}
          </button>
        </footer>
      </section>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import {
  createPartAndLinkSupplier,
  deactivateSupplierPart,
  getSupplierPart,
  getSupplierParts,
  linkExistingSupplierPart,
  reactivateSupplierPart,
  searchAvailableSupplierParts,
  searchSupplierParts,
  updateSupplierPart,
} from '../api/supplierParts.js'
import { getSuppliers } from '../api/suppliers.js'
import { getPartBrands } from '../api/partBrands.js'
import { getPartCategories } from '../api/partCategories.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import {
  formatDate as formatConfiguredDate,
  formatTime as formatConfiguredTime,
} from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'

const { hasPermission } = useCurrentUser()
const canCreatePartAndLink = computed(() => hasPermission(PERMISSIONS.SupplierPartsCreate))
const canLinkExisting = computed(() => hasPermission(PERMISSIONS.SupplierPartsLink))
const canEdit = computed(() => hasPermission(PERMISSIONS.SupplierPartsEdit))
const canDeactivate = computed(() => hasPermission(PERMISSIONS.SupplierPartsDeactivate))
const canReactivate = computed(() => hasPermission(PERMISSIONS.SupplierPartsReactivate))
const canManage = computed(() => canCreatePartAndLink.value || canLinkExisting.value
  || canEdit.value || canDeactivate.value || canReactivate.value)
const canExport = computed(() => hasPermission(PERMISSIONS.SupplierPartsExport))
const canViewSuppliers = computed(() => hasPermission(PERMISSIONS.SuppliersView))
const canViewCategories = computed(() => hasPermission(PERMISSIONS.PartCategoriesView))
const canViewBrands = computed(() => hasPermission(PERMISSIONS.PartBrandsView))
const links = ref([])
const suppliers = ref([])
const activeSuppliers = ref([])
const categories = ref([])
const brands = ref([])
const search = ref('')
const filters = reactive({ supplierId: '', status: '1', categoryId: '' })
const pageNumber = ref(1)
const pageSize = ref(10)
const totalCount = ref(0)
const totalPages = ref(0)
const loading = ref(false)
const loadError = ref('')
const lastUpdated = ref(null)
const formOpen = ref(false)
const formMode = ref('create')
const partMode = ref('existing')
const saving = ref(false)
const formError = ref('')
const lookupError = ref('')
const availableSearch = ref('')
const availableCategoryId = ref(0)
const availableParts = ref([])
const availableLoading = ref(false)
const selectedPart = ref(null)
const detailsOpen = ref(false)
const detail = ref(null)
const detailLoading = ref(false)
const detailError = ref('')
const statusTarget = ref(null)
const statusSaving = ref(false)
const statusError = ref('')

const form = reactive({
  id: 0,
  supplierId: 0,
  supplierName: '',
  partId: 0,
  partName: '',
  sku: '',
  supplierPartNumber: '',
  name: '',
  categoryId: 0,
  brandId: 0,
  costPrice: 0,
  sellingPrice: 0,
  minimumStock: 0,
  location: '',
  barcode: '',
  description: '',
})

const summaryCards = computed(() => [
  { label: 'Matching Supplier Links', value: totalCount.value.toLocaleString(), icon: 'hub', iconClass: 'bg-surface-container text-primary' },
  { label: 'Active Links', value: links.value.filter((link) => link.isActive).length, icon: 'link', iconClass: 'bg-tertiary-fixed/40 text-tertiary' },
  { label: 'Suppliers', value: new Set(links.value.map((link) => link.supplierId)).size, icon: 'local_shipping', iconClass: 'bg-primary-fixed text-primary' },
  { label: 'Categories', value: new Set(links.value.map((link) => link.categoryId)).size, icon: 'category', iconClass: 'bg-secondary-container text-on-secondary-fixed' },
])

const hasFilters = computed(() => Boolean(search.value.trim() || filters.supplierId || filters.categoryId || filters.status !== '0'))
const rangeStart = computed(() => totalCount.value ? ((pageNumber.value - 1) * pageSize.value) + 1 : 0)
const rangeEnd = computed(() => Math.min(pageNumber.value * pageSize.value, totalCount.value))
const canSave = computed(() => {
  if (saving.value) return false
  if (formMode.value === 'edit') return Boolean(form.id)
  if (!form.supplierId) return false
  if (partMode.value === 'existing') return Boolean(selectedPart.value && !selectedPart.value.alreadyLinked)
  return Boolean(
    form.name.trim()
    && form.sku.trim()
    && form.categoryId
    && form.brandId
    && Number(form.costPrice) >= 0
    && Number(form.sellingPrice) >= 0
    && Number.isInteger(Number(form.minimumStock))
    && Number(form.minimumStock) >= 0,
  )
})

const detailRows = computed(() => {
  if (!detail.value) return []
  return [
    { label: 'Supplier', value: detail.value.supplierName },
    { label: 'Supplier part number', value: detail.value.supplierPartNumber || '—' },
    { label: 'Part ID', value: detail.value.partId },
    { label: 'SKU', value: detail.value.sku },
    { label: 'Category', value: detail.value.categoryName },
    { label: 'Brand', value: detail.value.brandName },
    { label: 'Status', value: detail.value.isActive ? 'Active' : 'Inactive' },
    { label: 'In stock', value: detail.value.quantityInStock },
    { label: 'Minimum stock', value: detail.value.minimumStock },
    { label: 'Cost price', value: currency(detail.value.costPrice) },
    { label: 'Selling price', value: currency(detail.value.sellingPrice) },
    { label: 'Barcode', value: detail.value.barcode || '—' },
    { label: 'Location', value: detail.value.location || '—' },
    { label: 'Created', value: formatDate(detail.value.createdAt) },
    { label: 'Updated', value: formatDate(detail.value.updatedAt) },
    { label: 'Description', value: detail.value.description || '—' },
  ]
})

let listRequestId = 0
let detailRequestId = 0
let availableRequestId = 0
let searchTimer = null
let availableTimer = null

function valueFrom(record, camelName, pascalName) {
  return record?.[camelName] ?? record?.[pascalName]
}

function recordsFrom(response) {
  const records = valueFrom(response, 'items', 'Items')
    ?? valueFrom(response, 'data', 'Data')
  if (!Array.isArray(records)) throw new Error('The server returned an invalid list response.')
  return records
}

function normalizeSupplier(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    name: String(valueFrom(record, 'name', 'Name') || 'Unknown supplier'),
    isActive: Boolean(valueFrom(record, 'isActive', 'IsActive')),
  }
}

function normalizeCategory(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    name: String(valueFrom(record, 'name', 'Name') || ''),
  }
}

function normalizeBrand(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    name: String(valueFrom(record, 'name', 'Name') || ''),
  }
}

function normalizeLink(record) {
  return {
    supplierPartId: Number(valueFrom(record, 'supplierPartId', 'SupplierPartId')),
    supplierId: Number(valueFrom(record, 'supplierId', 'SupplierId')),
    supplierName: String(valueFrom(record, 'supplierName', 'SupplierName') || 'Unknown supplier'),
    partId: Number(valueFrom(record, 'partId', 'PartId')),
    partName: String(valueFrom(record, 'partName', 'PartName') || 'Unknown part'),
    sku: String(valueFrom(record, 'sku', 'SKU') || '—'),
    supplierPartNumber: String(valueFrom(record, 'supplierPartNumber', 'SupplierPartNumber') || ''),
    categoryId: Number(valueFrom(record, 'categoryId', 'CategoryId')),
    categoryName: String(valueFrom(record, 'categoryName', 'CategoryName') || '—'),
    brandId: Number(valueFrom(record, 'brandId', 'BrandId')),
    brandName: String(valueFrom(record, 'brandName', 'BrandName') || '—'),
    costPrice: Number(valueFrom(record, 'costPrice', 'CostPrice')) || 0,
    sellingPrice: Number(valueFrom(record, 'sellingPrice', 'SellingPrice')) || 0,
    isActive: Boolean(valueFrom(record, 'isActive', 'IsActive')),
    createdAt: valueFrom(record, 'createdAt', 'CreatedAt'),
  }
}

function normalizeAvailablePart(record) {
  return {
    partId: Number(valueFrom(record, 'partId', 'PartId')),
    partName: String(valueFrom(record, 'partName', 'PartName') || ''),
    sku: String(valueFrom(record, 'sku', 'SKU') || ''),
    categoryId: Number(valueFrom(record, 'categoryId', 'CategoryId')),
    categoryName: String(valueFrom(record, 'categoryName', 'CategoryName') || ''),
    brandId: Number(valueFrom(record, 'brandId', 'BrandId')),
    brandName: String(valueFrom(record, 'brandName', 'BrandName') || ''),
    quantityInStock: Number(valueFrom(record, 'quantityInStock', 'QuantityInStock')) || 0,
    costPrice: Number(valueFrom(record, 'costPrice', 'CostPrice')) || 0,
    sellingPrice: Number(valueFrom(record, 'sellingPrice', 'SellingPrice')) || 0,
    alreadyLinked: Boolean(valueFrom(record, 'alreadyLinked', 'AlreadyLinked')),
  }
}

function errorMessage(error, fallback) {
  return error?.response?.data?.message
    || error?.response?.data?.Message
    || error?.message
    || fallback
}

async function loadLookupPages(fetchPage, pageItems) {
  const allRecords = []
  let page = 1
  let totalPages = 1
  do {
    const response = await fetchPage(page)
    const records = pageItems(response)
    allRecords.push(...records)
    const pageSizeValue = Number(valueFrom(response, 'pageSize', 'PageSize')) || 100
    const explicitTotalPages = Number(valueFrom(response, 'totalPages', 'TotalPages'))
    const total = Number(valueFrom(response, 'totalCount', 'TotalCount'))
    totalPages = explicitTotalPages || Math.ceil(total / pageSizeValue) || 1
    page += 1
  } while (page <= totalPages)
  return allRecords
}

async function loadLookups() {
  lookupError.value = ''
  try {
    const [allSuppliers, availableSuppliers, categoryRecords, brandRecords] = await Promise.all([
      canViewSuppliers.value ? loadLookupPages((pageNumber) => getSuppliers({ pageNumber, pageSize: 100 }), recordsFrom) : Promise.resolve([]),
      canViewSuppliers.value ? loadLookupPages((pageNumber) => getSuppliers({ pageNumber, pageSize: 100, status: 'Active' }), recordsFrom) : Promise.resolve([]),
      canViewCategories.value ? loadLookupPages((PageNumber) => getPartCategories({ PageNumber, PageSize: 100 }), recordsFrom) : Promise.resolve([]),
      canViewBrands.value ? loadLookupPages((PageNumber) => getPartBrands({ PageNumber, PageSize: 100 }), recordsFrom) : Promise.resolve([]),
    ])
    suppliers.value = allSuppliers.map(normalizeSupplier)
    activeSuppliers.value = availableSuppliers.map(normalizeSupplier).filter((supplier) => supplier.isActive)
    categories.value = categoryRecords.map(normalizeCategory)
    brands.value = brandRecords.map(normalizeBrand)
  } catch (error) {
    lookupError.value = errorMessage(error, 'Unable to load supplier, category, or brand options.')
  }
}

function queryParams() {
  const params = { PageNumber: pageNumber.value, PageSize: pageSize.value, Status: Number(filters.status) }
  if (filters.supplierId) params.SupplierId = Number(filters.supplierId)
  if (filters.categoryId) params.CategoryId = Number(filters.categoryId)
  return params
}

async function loadLinks() {
  const requestId = ++listRequestId
  loadError.value = ''
  loading.value = true
  try {
    const params = queryParams()
    const term = search.value.trim()
    const response = term
      ? await searchSupplierParts({ ...params, SearchTerm: term })
      : await getSupplierParts(params)
    if (requestId !== listRequestId) return
    links.value = recordsFrom(response).map(normalizeLink)
    totalCount.value = Number(valueFrom(response, 'totalCount', 'TotalCount')) || 0
    totalPages.value = Number(valueFrom(response, 'totalPages', 'TotalPages')) || 0
    pageNumber.value = Number(valueFrom(response, 'pageNumber', 'PageNumber')) || pageNumber.value
    lastUpdated.value = new Date()
  } catch (error) {
    if (requestId === listRequestId) {
      links.value = []
      totalCount.value = 0
      totalPages.value = 0
      loadError.value = errorMessage(error, 'Unable to load supplier-part links.')
    }
  } finally {
    if (requestId === listRequestId) loading.value = false
  }
}

function scheduleLoad() {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    pageNumber.value = 1
    loadLinks()
  }, 300)
}

watch([search, () => filters.supplierId, () => filters.status, () => filters.categoryId], scheduleLoad)

watch([availableSearch, availableCategoryId, () => form.supplierId, partMode], () => {
  clearTimeout(availableTimer)
  const requestId = ++availableRequestId
  availableParts.value = []
  availableLoading.value = false
  availableTimer = setTimeout(() => loadAvailableParts(requestId), 250)
})

watch([availableCategoryId, () => form.supplierId], () => {
  selectedPart.value = null
})

async function loadAvailableParts(requestId) {
  const term = availableSearch.value.trim()
  if (formMode.value !== 'create' || partMode.value !== 'existing' || !term || !form.supplierId || !availableCategoryId.value) {
    return
  }
  availableLoading.value = true
  try {
    const response = await searchAvailableSupplierParts({
      SearchTerm: term,
      SupplierId: form.supplierId,
      CategoryId: availableCategoryId.value,
      PageNumber: 1,
      PageSize: 20,
    })
    if (requestId === availableRequestId) {
      availableParts.value = recordsFrom(response).map(normalizeAvailablePart)
    }
  } catch (error) {
    if (requestId === availableRequestId) {
      formError.value = errorMessage(error, 'Unable to search available parts.')
      availableParts.value = []
    }
  } finally {
    if (requestId === availableRequestId) availableLoading.value = false
  }
}

function resetForm() {
  availableRequestId += 1
  availableLoading.value = false
  Object.assign(form, {
    id: 0, supplierId: 0, supplierName: '', partId: 0, partName: '', sku: '',
    supplierPartNumber: '', name: '', categoryId: 0, brandId: 0,
    costPrice: 0, sellingPrice: 0, minimumStock: 0,
    location: '', barcode: '', description: '',
  })
  partMode.value = 'existing'
  availableCategoryId.value = 0
  availableSearch.value = ''
  availableParts.value = []
  selectedPart.value = null
  formError.value = ''
}

function openCreate() {
  if (!canCreatePartAndLink.value && !canLinkExisting.value) return
  resetForm()
  formMode.value = 'create'
  formOpen.value = true
  loadLookups()
}

function closeForm() {
  if (saving.value) return
  formOpen.value = false
  formError.value = ''
}

function selectPart(part) {
  if (part.alreadyLinked) return
  selectedPart.value = part
}

async function openEdit(link) {
  if (!canEdit.value) return
  resetForm()
  formMode.value = 'edit'
  formOpen.value = true
  saving.value = true
  Object.assign(form, {
    id: link.supplierPartId,
    supplierId: link.supplierId,
    supplierName: link.supplierName,
    partId: link.partId,
    partName: link.partName,
    sku: link.sku,
    supplierPartNumber: link.supplierPartNumber,
  })
  try {
    const record = await getSupplierPart(link.supplierPartId)
    const item = normalizeDetail(record)
    Object.assign(form, {
      id: item.id || link.supplierPartId,
      supplierId: item.supplierId || link.supplierId,
      supplierName: item.supplierName || link.supplierName,
      partId: item.partId || link.partId,
      partName: item.partName || link.partName,
      sku: item.sku || link.sku,
      supplierPartNumber: item.supplierPartNumber || link.supplierPartNumber,
    })
  } catch (error) {
    formError.value = errorMessage(error, 'Unable to load this supplier link.')
  } finally {
    saving.value = false
  }
}

function normalizeDetail(record) {
  return {
    id: Number(valueFrom(record, 'id', 'Id')),
    supplierId: Number(valueFrom(record, 'supplierId', 'SupplierId')),
    supplierName: String(valueFrom(record, 'supplierName', 'SupplierName') || ''),
    supplierPartNumber: String(valueFrom(record, 'supplierPartNumber', 'SupplierPartNumber') || ''),
    isActive: Boolean(valueFrom(record, 'isActive', 'IsActive')),
    createdAt: valueFrom(record, 'createdAt', 'CreatedAt'),
    updatedAt: valueFrom(record, 'updatedAt', 'UpdatedAt'),
    partId: Number(valueFrom(record, 'partId', 'PartId')),
    partName: String(valueFrom(record, 'partName', 'PartName') || ''),
    sku: String(valueFrom(record, 'sku', 'SKU') || ''),
    categoryName: String(valueFrom(record, 'categoryName', 'CategoryName') || ''),
    brandName: String(valueFrom(record, 'brandName', 'BrandName') || ''),
    quantityInStock: Number(valueFrom(record, 'quantityInStock', 'QuantityInStock')) || 0,
    minimumStock: Number(valueFrom(record, 'minimumStock', 'MinimumStock')) || 0,
    costPrice: Number(valueFrom(record, 'costPrice', 'CostPrice')) || 0,
    sellingPrice: Number(valueFrom(record, 'sellingPrice', 'SellingPrice')) || 0,
    barcode: String(valueFrom(record, 'barcode', 'Barcode') || ''),
    location: String(valueFrom(record, 'location', 'Location') || ''),
    description: String(valueFrom(record, 'description', 'Description') || ''),
  }
}

async function saveForm() {
  const allowed = formMode.value === 'edit'
    ? canEdit.value
    : partMode.value === 'existing' ? canLinkExisting.value : canCreatePartAndLink.value
  if (!allowed || !canSave.value) return
  saving.value = true
  formError.value = ''
  try {
    if (formMode.value === 'edit') {
      await updateSupplierPart(form.id, { SupplierPartNumber: form.supplierPartNumber || null })
      toast.success('Supplier part number updated.')
    } else if (partMode.value === 'existing') {
      await linkExistingSupplierPart({
        SupplierId: Number(form.supplierId),
        PartId: Number(selectedPart.value.partId),
        SupplierPartNumber: form.supplierPartNumber || null,
      })
      toast.success('Part linked to supplier.')
    } else {
      await createPartAndLinkSupplier({
        SupplierId: Number(form.supplierId),
        SKU: form.sku.trim(),
        Name: form.name.trim(),
        CategoryId: Number(form.categoryId),
        BrandId: Number(form.brandId),
        CostPrice: Number(form.costPrice),
        SellingPrice: Number(form.sellingPrice),
        MinimumStock: Number(form.minimumStock),
        Location: form.location.trim() || null,
        Barcode: form.barcode.trim() || null,
        Description: form.description.trim() || null,
        SupplierPartNumber: form.supplierPartNumber.trim() || null,
      })
      toast.success('Part created and linked to supplier.')
    }
    formOpen.value = false
    await loadLinks()
  } catch (error) {
    formError.value = errorMessage(error, 'Unable to save this supplier-part link.')
  } finally {
    saving.value = false
  }
}

async function openDetails(link) {
  detailsOpen.value = true
  detail.value = null
  detailError.value = ''
  detailLoading.value = true
  const requestId = ++detailRequestId
  try {
    const response = await getSupplierPart(link.supplierPartId)
    if (requestId === detailRequestId) detail.value = normalizeDetail(response)
  } catch (error) {
    if (requestId === detailRequestId) detailError.value = errorMessage(error, 'Unable to load link details.')
  } finally {
    if (requestId === detailRequestId) detailLoading.value = false
  }
}

function confirmStatusChange(link, active) {
  if (!(active ? canReactivate.value : canDeactivate.value)) return
  statusError.value = ''
  statusTarget.value = { link, active }
}

async function saveStatusChange() {
  if (!(statusTarget.value?.active ? canReactivate.value : canDeactivate.value)
    || !statusTarget.value || statusSaving.value) return
  statusSaving.value = true
  statusError.value = ''
  try {
    const { link, active } = statusTarget.value
    const response = active
      ? await reactivateSupplierPart(link.supplierPartId)
      : await deactivateSupplierPart(link.supplierPartId)
    toast.success(valueFrom(response, 'message', 'Message') || `Supplier link ${active ? 'reactivated' : 'deactivated'}.`)
    statusTarget.value = null
    await loadLinks()
  } catch (error) {
    statusError.value = errorMessage(error, 'Unable to update supplier link status.')
  } finally {
    statusSaving.value = false
  }
}

function changePage(page) {
  pageNumber.value = page
  loadLinks()
}

function changePageSize() {
  pageNumber.value = 1
  loadLinks()
}

function clearFilters() {
  clearTimeout(searchTimer)
  search.value = ''
  filters.supplierId = ''
  filters.status = '0'
  filters.categoryId = ''
  pageNumber.value = 1
  loadLinks()
}

function initials(name) {
  return String(name || '?').trim().split(/\s+/).slice(0, 2).map((part) => part[0] || '').join('').toUpperCase()
}

function formatDate(value) {
  return formatConfiguredDate(value)
}

function currency(value) {
  return formatConfiguredCurrency(Number(value) || 0)
}

async function exportLinks() {
  if (!canExport.value) return
  try {
    await downloadCsv('/supplier-parts/export/csv', csvFileName('supplier-parts'))
    toast.success('Supplier parts exported')
  } catch (error) {
    toast.error(`Unable to export supplier parts: ${error?.message || 'Unexpected error.'}`)
  }
}

onMounted(() => {
  loadLinks()
  loadLookups()
})

onBeforeUnmount(() => {
  clearTimeout(searchTimer)
  clearTimeout(availableTimer)
  listRequestId += 1
  detailRequestId += 1
})
</script>

<style scoped>
.supplier-parts-scroll {
  scrollbar-color: #737686 #eff4ff;
  scrollbar-width: thin;
}

.supplier-parts-scroll::-webkit-scrollbar {
  display: block;
  height: 10px;
}

.supplier-parts-scroll::-webkit-scrollbar-track {
  background: #eff4ff;
  border-radius: 9999px;
}

.supplier-parts-scroll::-webkit-scrollbar-thumb {
  background: #a4a8ba;
  border: 2px solid #eff4ff;
  border-radius: 9999px;
}
</style>
