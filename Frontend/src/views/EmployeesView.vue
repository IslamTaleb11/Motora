<template>
  <section class="mx-auto w-full max-w-[1680px] px-space-md pb-space-2xl pt-space-md sm:px-space-xl">
    <PageHeader
      title="Employees"
      description="Manage your team, employee credentials, role permissions, and wage compensation models."
      :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Management' }, { label: 'Employees' }]"
    >
      <template #actions>
        <button v-if="canExport" class="motora-secondary-button" type="button" :disabled="!filteredCount" @click="exportRoster">
          <span class="material-symbols-outlined text-[18px] text-secondary">file_download</span>Export Team Roster
        </button>
        <button v-if="canCreate" class="motora-primary-button" type="button" :disabled="loading" @click="openCreate">
          <span class="material-symbols-outlined text-[18px]">payments</span>Set Up Compensation
        </button>
      </template>
    </PageHeader>

    <div v-if="loadError" class="mb-space-md flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ loadError }}</span>
      <button class="rounded bg-surface-container-lowest px-space-sm py-1 text-label-md text-on-surface" type="button" :disabled="loading" @click="loadPageData">Retry</button>
    </div>

    <section class="mb-space-xl grid grid-cols-1 gap-space-md sm:grid-cols-2 xl:grid-cols-4" aria-label="Employee statistics">
      <article v-for="card in metricCards" :key="card.label" class="flex min-h-32 flex-col justify-between rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="flex items-start justify-between gap-space-sm">
          <div>
            <p class="text-label-sm font-semibold uppercase tracking-wider text-outline">{{ card.label }}</p>
            <div class="mt-1 flex items-baseline gap-space-xs">
              <span class="text-headline-xl font-semibold tracking-tight text-on-surface">{{ card.value }}</span>
              <span v-if="card.pill" class="rounded px-1.5 py-0.5 text-label-sm font-semibold" :class="card.pillClass">{{ card.pill }}</span>
            </div>
          </div>
          <span class="material-symbols-outlined flex h-9 w-9 items-center justify-center rounded-lg text-[20px]" :class="card.iconClass">{{ card.icon }}</span>
        </div>
        <div class="mt-space-md flex items-center justify-between gap-space-xs border-t border-outline-variant/30 pt-space-sm">
          <span class="text-body-sm text-on-surface-variant">{{ card.note }}</span>
          <button v-if="card.action" class="shrink-0 text-label-sm font-semibold text-error hover:underline" type="button" @click="compFilter = 'Not configured'; pageNumber = 1">{{ card.action }}</button>
          <span v-else-if="card.footer" class="shrink-0 text-label-sm font-semibold" :class="card.footerClass">{{ card.footer }}</span>
        </div>
      </article>
    </section>

    <section class="mb-space-lg rounded-xl bg-surface-container-lowest p-space-md shadow-sm" aria-label="Search and filter employees">
      <div class="grid grid-cols-1 items-center gap-space-sm xl:grid-cols-12">
        <label class="relative flex items-center xl:col-span-4">
          <span class="material-symbols-outlined pointer-events-none absolute left-3 text-[18px] text-outline">search</span>
          <input ref="searchInput" v-model="searchTerm" class="h-9 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low pl-9 pr-14 text-body-sm text-on-surface placeholder:text-outline transition-all focus:bg-surface-container-lowest focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search by name, phone, or email..." type="search" aria-label="Search employees" />
          <kbd class="absolute right-2.5 rounded bg-surface-container-highest px-1.5 py-0.5 text-label-sm text-outline">Ctrl K</kbd>
        </label>
        <div class="flex flex-wrap items-center gap-space-xs xl:col-span-8 xl:justify-end">
          <select v-model="statusFilter" class="h-9 rounded-lg border border-outline-variant/40 bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by status">
            <option value="">Status: All</option><option value="Active">Status: Active</option><option value="Inactive">Status: Inactive</option>
          </select>
          <select v-model="compFilter" class="h-9 rounded-lg border border-outline-variant/40 bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by compensation model">
            <option value="">Comp: All Models</option><option value="1">Hourly</option><option value="2">Flat Rate</option><option value="3">Salary</option><option value="Not configured">Not Configured</option>
          </select>
          <select v-model="positionFilter" class="h-9 max-w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Filter by position">
            <option value="">All Positions</option><option v-for="role in positions" :key="role.id" :value="String(role.id)">{{ role.name }}</option>
          </select>
          <select v-model="sortOrder" class="h-9 rounded-lg border border-outline-variant/40 bg-surface-container-low px-space-sm text-label-lg text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Sort employees">
            <option value="name_asc">Sort: Name (A to Z)</option><option value="name_desc">Sort: Name (Z to A)</option><option value="position">Sort: Position</option><option value="comp">Sort: Compensation</option>
          </select>
          <button class="flex h-9 w-9 items-center justify-center rounded-lg bg-surface-container-low text-outline transition-colors hover:bg-surface-container-high hover:text-on-surface" title="Reset filters" aria-label="Reset filters" type="button" @click="resetFilters">
            <span class="material-symbols-outlined text-[18px]">restart_alt</span>
          </button>
        </div>
      </div>
    </section>

    <section class="mb-space-xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm" aria-label="Employee roster">
      <div v-if="loading" class="flex min-h-56 items-center justify-center gap-space-sm text-body-sm text-secondary" role="status">
        <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading employee roster...
      </div>
      <ScrollableTable v-else scroll-class="w-full">
        <table class="w-full min-w-[1100px] border-collapse text-left">
          <thead>
            <tr class="border-b border-outline-variant/30 bg-surface-container-low text-label-sm uppercase tracking-wider text-outline">
              <th class="px-space-md py-3 font-semibold">Employee</th><th class="px-space-md py-3 font-semibold">Contact &amp; Communications</th>
              <th class="px-space-md py-3 font-semibold">Role / Position</th><th class="px-space-md py-3 font-semibold">Compensation Model</th>
              <th class="px-space-md py-3 text-center font-semibold">Status</th><th class="px-space-md py-3 text-right font-semibold">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-outline-variant/20">
            <tr v-for="employee in pagedEmployees" :key="employee.id" class="group transition-colors hover:bg-surface-container-low/50" :class="{ 'opacity-75': !employee.active }">
              <td class="px-space-md py-3.5">
                <div class="flex items-center gap-space-sm">
                  <div class="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg text-label-lg font-semibold" :class="employee.avatarClass">{{ initials(employee) }}</div>
                  <div class="flex min-w-0 flex-col">
                    <div class="flex items-center gap-space-xs">
                      <button class="truncate text-left text-headline-sm text-on-surface group-hover:text-primary-container" type="button" @click="openDrawer('view', employee)">{{ fullName(employee) }}</button>
                      <span v-if="employee.certified" class="material-symbols-outlined text-[15px] text-tertiary" title="ASE Certified Master">verified</span>
                    </div>
                    <span class="font-mono text-label-sm uppercase tracking-wider text-outline">{{ employee.code }}</span>
                  </div>
                </div>
              </td>
              <td class="px-space-md py-3.5">
                <div class="flex flex-col text-body-sm">
                  <a v-if="employee.phone" class="font-mono text-on-surface hover:text-primary-container" :href="`tel:${employee.phone}`">{{ employee.phone }}</a><span v-else class="text-secondary">—</span>
                  <a v-if="employee.email" class="max-w-56 truncate text-primary-container hover:underline" :href="`mailto:${employee.email}`">{{ employee.email }}</a><span v-else class="text-secondary">—</span>
                </div>
              </td>
              <td class="px-space-md py-3.5"><span class="inline-flex max-w-56 rounded-lg bg-surface-container px-2 py-1 text-label-md font-medium text-on-surface-variant">{{ employee.position }}</span></td>
              <td class="px-space-md py-3.5">
                <div v-if="employee.compType" class="flex items-center gap-space-xs whitespace-nowrap">
                  <span class="font-mono text-body-md font-semibold text-on-surface">{{ formatRate(employee.rate) }}</span>
                  <span class="text-body-sm text-outline">/ {{ compensationUnit(employee.compType) }}</span>
                  <span class="rounded px-1.5 py-0.5 text-label-sm font-semibold" :class="compensationClass(employee.compType)">{{ employee.compType }}</span>
                </div>
                <div v-else class="flex items-center gap-space-xs">
                  <span class="h-2 w-2 shrink-0 rounded-full bg-error"></span><span class="text-body-sm italic text-outline">Not configured</span>
                </div>
              </td>
              <td class="px-space-md py-3.5 text-center">
                <StatusBadge :status="employee.active ? 'Active' : 'Inactive'" />
              </td>
              <td class="px-space-md py-3.5 text-right">
                <div class="flex items-center justify-end gap-1">
                  <button v-if="!employee.active && canEdit" class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container" title="Reactivate profile" :aria-label="`Reactivate ${fullName(employee)}`" type="button" @click="pendingAction = { type: 'activate', employee }">
                    <span class="material-symbols-outlined text-[18px]">restore_page</span>
                  </button>
                  <button v-else class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container" title="View profile" :aria-label="`View ${fullName(employee)}`" type="button" @click="openDrawer('view', employee)">
                    <span class="material-symbols-outlined text-[18px]">visibility</span>
                  </button>
                  <button v-if="canEdit || canCreate" class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-surface-container hover:text-primary-container" :title="employee.compType ? 'Edit rate and role' : 'Set up compensation'" :aria-label="employee.compType ? `Edit ${fullName(employee)}` : `Set up compensation for ${fullName(employee)}`" type="button" @click="openDrawer('edit', employee)">
                    <span class="material-symbols-outlined text-[18px]">edit</span>
                  </button>
                  <button v-if="employee.active && canEdit" class="flex h-8 w-8 items-center justify-center rounded-lg text-on-surface-variant transition-colors hover:bg-error-container hover:text-error" title="Deactivate employee" :aria-label="`Deactivate ${fullName(employee)}`" type="button" @click="pendingAction = { type: 'deactivate', employee }">
                    <span class="material-symbols-outlined text-[18px]">person_off</span>
                  </button>
                </div>
              </td>
            </tr>
            <tr v-if="!pagedEmployees.length">
              <td colspan="6" class="px-space-md py-space-2xl text-center">
                <span class="material-symbols-outlined mb-space-sm text-3xl text-outline">group_off</span>
                <p class="text-headline-md font-semibold text-on-surface">{{ loadError ? 'Employee roster unavailable' : 'No employees found' }}</p>
                <p class="mt-1 text-body-sm text-secondary">{{ loadError ? 'Retry loading the employee list.' : 'Try changing your search or filters.' }}</p>
                <button v-if="hasFilters" class="mt-space-sm text-label-md font-semibold text-primary hover:underline" type="button" @click="resetFilters">Clear filters</button>
              </td>
            </tr>
          </tbody>
        </table>
      </ScrollableTable>
      <footer class="flex flex-col items-center justify-between gap-space-md border-t border-outline-variant/30 bg-surface-container-low/40 p-space-md sm:flex-row">
        <div class="flex flex-wrap items-center justify-center gap-space-md">
          <span class="text-body-sm text-outline">Showing <strong class="font-mono text-on-surface">{{ rangeStart }}</strong> - <strong class="font-mono text-on-surface">{{ rangeEnd }}</strong> of <strong class="font-mono text-on-surface">{{ filteredCount }}</strong> employees</span>
          <label class="flex items-center gap-space-xs text-label-sm uppercase tracking-wider text-outline">Per page
            <select v-model.number="pageSize" class="h-8 rounded border border-outline-variant/40 bg-surface-container-lowest px-2 text-label-md text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20" aria-label="Employees per page"><option :value="8">8</option><option :value="10">10</option><option :value="20">20</option></select>
          </label>
        </div>
        <nav class="flex items-center gap-1" aria-label="Employee pages">
          <button class="h-8 w-8 rounded-lg border border-outline-variant/40 bg-surface-container-lowest text-label-md text-on-surface hover:bg-surface-container-high disabled:opacity-40" type="button" aria-label="First employees page" :disabled="pageNumber <= 1" @click="pageNumber = 1"><span class="material-symbols-outlined text-headline-sm">first_page</span></button>
          <button class="h-8 rounded-lg border border-outline-variant/40 bg-surface-container-lowest px-3 text-label-md text-on-surface hover:bg-surface-container-high disabled:opacity-40" type="button" :disabled="pageNumber <= 1" @click="pageNumber -= 1">Previous</button>
          <button v-for="page in pageCount" :key="page" class="h-8 w-8 rounded-lg text-label-md font-semibold" :class="page === pageNumber ? 'bg-primary-container text-on-primary' : 'border border-outline-variant/40 bg-surface-container-lowest text-on-surface hover:bg-surface-container-high'" type="button" :aria-current="page === pageNumber ? 'page' : undefined" @click="pageNumber = page">{{ page }}</button>
          <button class="h-8 rounded-lg border border-outline-variant/40 bg-surface-container-lowest px-3 text-label-md text-on-surface hover:bg-surface-container-high disabled:opacity-40" type="button" :disabled="pageNumber >= pageCount" @click="pageNumber += 1">Next</button>
          <button class="h-8 w-8 rounded-lg border border-outline-variant/40 bg-surface-container-lowest text-label-md text-on-surface hover:bg-surface-container-high disabled:opacity-40" type="button" aria-label="Last employees page" :disabled="pageNumber >= pageCount" @click="pageNumber = pageCount"><span class="material-symbols-outlined text-headline-sm">last_page</span></button>
        </nav>
      </footer>
    </section>

    <Teleport to="body">
      <div v-if="drawerOpen" class="fixed inset-0 z-[90] bg-inverse-surface/40 backdrop-blur-[2px]" @click.self="closeDrawer">
        <aside class="ml-auto flex h-full w-full max-w-xl flex-col bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="employee-drawer-title">
          <header class="flex items-center justify-between border-b border-outline-variant/30 bg-surface-container-low/40 p-space-lg">
            <div>
              <div class="flex items-center gap-space-xs"><h2 id="employee-drawer-title" class="text-headline-md font-semibold text-on-surface">{{ drawerTitle }}</h2><span v-if="drawerEmployee" class="rounded bg-surface-container-highest px-2 py-0.5 font-mono text-label-sm text-on-surface-variant">{{ drawerEmployee.code }}</span></div>
              <p class="mt-0.5 text-body-sm text-on-surface-variant">{{ drawerMode === 'create' ? 'Add compensation to an existing employee.' : 'Role assignment and employee compensation.' }}</p>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container hover:text-on-surface" type="button" aria-label="Close employee form" @click="closeDrawer"><span class="material-symbols-outlined">close</span></button>
          </header>

          <form id="employee-form" class="min-h-0 flex-1 space-y-space-lg overflow-y-auto p-space-lg" @submit.prevent="saveEmployee">
            <div v-if="rolesError" class="flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert"><span>{{ rolesError }}</span><button class="font-semibold underline" type="button" :disabled="rolesLoading" @click="loadRoles">Retry</button></div>
            <div v-if="drawerError" class="rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">{{ drawerError }}</div>
            <div v-if="drawerLoading" class="flex items-center gap-space-sm py-space-xl text-body-sm text-secondary" role="status"><span class="material-symbols-outlined animate-spin">progress_activity</span>Loading employee profile...</div>
            <template v-else>
              <fieldset :disabled="drawerMode === 'view'" class="space-y-space-lg">
                <section>
                  <div class="mb-space-md flex items-center gap-space-xs"><span class="flex h-5 w-5 items-center justify-center rounded-full bg-primary text-label-sm font-bold text-on-primary">1</span><h3 class="text-headline-sm font-semibold text-on-surface">{{ drawerMode === 'create' ? 'Employee' : 'Personal & Role Information' }}</h3></div>
                  <label v-if="drawerMode === 'create'" class="mb-space-md block text-label-md font-medium text-on-surface">Employee without compensation <span class="text-error">*</span>
                    <input v-model="employeeSearchTerm" class="mt-1 h-9 w-full rounded-lg border border-outline-variant/50 bg-surface-container-lowest px-3 text-body-sm placeholder:text-outline focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20" maxlength="255" placeholder="Search employees by name, phone, or email" type="search" @input="searchCompensationCandidates" />
                    <p v-if="candidateError" class="mt-1 text-body-sm text-error" role="alert">{{ candidateError }}</p>
                    <select v-model.number="form.employeeId" class="mt-2 h-9 w-full rounded-lg border border-outline-variant/50 bg-surface-container-lowest px-3 text-body-sm focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20 disabled:opacity-50" required :disabled="candidateLoading || !compensationCandidates.length">
                      <option :value="null" disabled>{{ candidateLoading ? 'Searching employees...' : compensationCandidates.length ? 'Select an employee' : 'No matching employees without compensation' }}</option>
                      <option v-for="employee in pagedCompensationCandidates" :key="employee.id" :value="employee.id">{{ employee.code }} · {{ fullName(employee) }} · {{ employee.email }}</option>
                    </select>
                    <div v-if="compensationCandidates.length > candidatePageSize" class="mt-2 flex items-center justify-between gap-space-sm">
                      <button class="h-8 w-8 rounded border border-outline-variant/40 bg-surface-container-lowest text-label-md text-on-surface disabled:opacity-40" type="button" aria-label="First candidate page" :disabled="candidateLoading || candidatePage <= 1" @click="changeCandidatePage(1)"><span class="material-symbols-outlined text-[18px]">first_page</span></button>
                      <button class="h-8 rounded border border-outline-variant/40 bg-surface-container-lowest px-space-sm text-label-md text-on-surface disabled:opacity-40" type="button" :disabled="candidateLoading || candidatePage <= 1" @click="changeCandidatePage(candidatePage - 1)">Previous</button>
                      <span class="text-label-sm text-on-surface-variant">Page {{ candidatePage }} of {{ candidatePageCount }}</span>
                      <button class="h-8 rounded border border-outline-variant/40 bg-surface-container-lowest px-space-sm text-label-md text-on-surface disabled:opacity-40" type="button" :disabled="candidateLoading || candidatePage >= candidatePageCount" @click="changeCandidatePage(candidatePage + 1)">Next</button>
                      <button class="h-8 w-8 rounded border border-outline-variant/40 bg-surface-container-lowest text-label-md text-on-surface disabled:opacity-40" type="button" aria-label="Last candidate page" :disabled="candidateLoading || candidatePage >= candidatePageCount" @click="changeCandidatePage(candidatePageCount)"><span class="material-symbols-outlined text-[18px]">last_page</span></button>
                    </div>
                    <span class="mt-1 block font-normal text-body-sm text-outline">Results come from the employee search endpoint and include only employees without compensation.</span>
                  </label>
                  <div v-else-if="drawerEmployee" class="mb-space-md grid grid-cols-1 gap-space-sm rounded-lg bg-surface-container-low p-space-sm sm:grid-cols-2">
                    <p class="text-body-sm text-secondary">Name<strong class="block text-on-surface">{{ fullName(drawerEmployee) }}</strong></p><p class="text-body-sm text-secondary">User ID<strong class="block font-mono text-on-surface">{{ drawerEmployee.userId }}</strong></p>
                    <p class="text-body-sm text-secondary">Phone<strong class="block text-on-surface">{{ drawerEmployee.phone || '—' }}</strong></p><p class="text-body-sm text-secondary">Email<strong class="block text-on-surface">{{ drawerEmployee.email || '—' }}</strong></p>
                  </div>
                  <label v-if="drawerMode !== 'create' && canViewRoles" class="mb-space-md block text-label-md font-medium text-on-surface">Position / Role <span class="text-error">*</span>
                    <select v-model.number="form.roleId" class="mt-1 h-9 w-full rounded-lg border border-outline-variant/50 bg-surface-container-lowest px-3 text-body-sm focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20" required :disabled="rolesLoading || !roles.length">
                      <option v-for="role in roles" :key="role.id" :value="role.id">{{ role.name }}</option>
                    </select>
                  </label>
                  <div v-else-if="drawerMode !== 'create'" class="mb-space-md block text-label-md font-medium text-on-surface">
                    <span class="block">Position / Role</span>
                    <strong class="mt-1 block text-body-md text-on-surface">{{ drawerEmployee?.position || '—' }}</strong>
                  </div>
                </section>
                <section>
                  <div class="mb-space-xs flex items-center gap-space-xs"><span class="flex h-5 w-5 items-center justify-center rounded-full bg-primary text-label-sm font-bold text-on-primary">2</span><h3 class="text-headline-sm font-semibold text-on-surface">Compensation Configuration</h3></div>
                  <p class="mb-space-md text-body-sm text-outline">Select a compensation model and amount. The employee service requires both.</p>
                  <div class="mb-space-md space-y-space-xs">
                    <button v-for="model in compensationModels" :key="model.value" class="flex w-full items-start gap-space-sm rounded-xl border p-space-sm text-left transition-colors" :class="form.compType === model.value ? 'border-primary bg-surface-container-low' : 'border-outline-variant/40 bg-surface-container-lowest hover:bg-surface-container-low'" type="button" @click="form.compType = model.value">
                      <input class="mt-1 accent-primary" type="radio" name="compensation" :checked="form.compType === model.value" tabindex="-1" />
                      <span class="flex-1"><span class="flex items-center justify-between gap-2"><span class="text-label-lg font-semibold text-on-surface">{{ model.label }}</span><span class="rounded bg-surface-container px-1.5 py-0.5 text-label-sm text-on-surface-variant">{{ model.badge }}</span></span><span class="mt-0.5 block text-body-sm text-on-surface-variant">{{ model.description }}</span></span>
                    </button>
                  </div>
                  <div class="rounded-xl border border-outline-variant/40 bg-surface-container-low p-space-md">
                    <label class="block text-label-md font-medium text-on-surface">{{ rateLabel }} <span class="text-error">*</span>
                      <span class="relative mt-1 block"><span class="absolute left-3 top-2 font-mono text-outline">{{ currencySymbol }}</span>
                        <input v-model.number="form.rate" class="h-9 w-full rounded-lg border border-outline-variant/50 bg-surface-container-lowest pl-7 pr-20 font-mono text-body-md font-semibold focus:border-primary focus:outline-none focus:ring-2 focus:ring-primary/20" min="0.01" placeholder="0.00" step="0.01" type="number" required />
                        <span class="absolute right-3 top-2 text-label-sm text-outline">{{ generalSettings.currencyCode }} / {{ compensationUnit(form.compType) }}</span>
                      </span>
                    </label>
                    <p class="mt-1.5 text-body-sm text-outline">The rate must be greater than {{ formatRate(0) }}.</p>
                  </div>
                  <p v-if="drawerMode === 'edit' && !form.rowVersion" class="mt-space-sm rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">Compensation details could not be verified for this employee. Reload the employee before editing.</p>
                </section>
              </fieldset>
              <div class="flex items-start gap-space-xs rounded-lg bg-surface-container-high/60 p-space-sm text-body-sm text-on-surface-variant">
                <span class="material-symbols-outlined shrink-0 text-[18px] text-primary-container">info</span>
                <span><strong>Notice:</strong> Name, phone, and email come from the linked user account. {{ drawerMode === 'create' ? 'This action adds compensation to an existing employee; it does not create an employee account.' : 'This form updates role and compensation for existing employees.' }}</span>
              </div>
            </template>
          </form>

          <footer class="flex items-center justify-between gap-space-sm border-t border-outline-variant/30 bg-surface-container-low/40 p-space-md">
            <span v-if="drawerMode === 'view'" class="text-label-sm text-secondary">Profile view</span><span v-else class="text-label-sm text-secondary"><span class="text-error">*</span> Required fields</span>
            <div class="ml-auto flex gap-space-sm">
              <button class="h-9 rounded-lg px-space-md text-label-lg font-medium text-secondary hover:bg-surface-container" type="button" @click="closeDrawer">{{ drawerMode === 'view' ? 'Close' : 'Cancel' }}</button>
              <button v-if="drawerMode === 'view' && (canEdit || canCreate)" class="h-9 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary hover:bg-primary-container" type="button" @click="startEmployeeEdit">{{ drawerEmployee?.compType ? 'Edit Profile' : 'Set Up Compensation' }}</button>
              <button v-else-if="drawerMode === 'create' ? canCreate : canEdit" class="h-9 rounded-lg bg-primary px-space-md text-label-lg font-medium text-on-primary hover:bg-primary-container disabled:opacity-50" type="submit" form="employee-form" :disabled="saving || drawerLoading || (drawerMode === 'create' ? candidateLoading || !compensationCandidates.length || !form.employeeId : rolesLoading || !roles.length || !form.rowVersion)">{{ saving ? 'Saving...' : drawerMode === 'create' ? 'Set Up Compensation' : 'Save Changes' }}</button>
            </div>
          </footer>
        </aside>
      </div>
    </Teleport>

    <Teleport to="body">
      <div v-if="pendingAction && canEdit" class="fixed inset-0 z-[100] flex items-center justify-center bg-inverse-surface/50 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-labelledby="employee-action-title" @click.self="pendingAction = null" @keydown.esc.stop.prevent="pendingAction = null">
        <section class="w-full max-w-md rounded-xl bg-surface-container-lowest p-space-lg shadow-2xl">
          <span class="material-symbols-outlined mb-space-sm flex h-11 w-11 items-center justify-center rounded-full bg-error-container text-error">warning</span>
          <h2 id="employee-action-title" class="text-headline-md font-semibold text-on-surface">{{ pendingAction.type === 'activate' ? 'Reactivate employee?' : 'Deactivate employee?' }}</h2>
          <p class="mt-space-sm text-body-md text-secondary">{{ pendingAction.type === 'activate' ? 'This restores' : 'This moves' }} <strong class="text-on-surface">{{ fullName(pendingAction.employee) }}</strong> {{ pendingAction.type === 'activate' ? 'to the active employee roster.' : 'to inactive status while preserving prior inspection logs and repair order history.' }}</p>
          <div class="mt-space-lg flex flex-col-reverse justify-end gap-space-sm sm:flex-row">
            <button class="h-9 rounded-lg bg-surface-container-low px-space-md text-label-lg font-semibold text-on-surface hover:bg-surface-container-high" type="button" @click="pendingAction = null">Go back</button>
            <button class="h-9 rounded-lg px-space-md text-label-lg font-semibold hover:opacity-90 disabled:opacity-50" :class="pendingAction.type === 'activate' ? 'bg-primary text-on-primary' : 'bg-error text-on-error'" type="button" :disabled="saving" @click="confirmEmployeeAction">{{ saving ? 'Updating...' : pendingAction.type === 'activate' ? 'Reactivate employee' : 'Deactivate employee' }}</button>
          </div>
        </section>
      </div>
    </Teleport>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import {
  activateEmployee,
  createEmployeeCompensation,
  deactivateEmployee,
  getEmployee,
  getEmployeeRoles,
  getEmployees,
  updateEmployee,
} from '../api/employees.js'
import { toast } from '../composables/useToast.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'
import { useGeneralSettingsStore } from '../stores/generalSettings.js'
import PageHeader from '../components/ui/PageHeader.vue'
import StatusBadge from '../components/ui/StatusBadge.vue'

const { hasPermission } = useCurrentUser()
const canView = computed(() => hasPermission(PERMISSIONS.EmployeesView))
const canCreate = computed(() => hasPermission(PERMISSIONS.EmployeesCreate))
const canEdit = computed(() => hasPermission(PERMISSIONS.EmployeesEdit))
const canManage = computed(() => canCreate.value || canEdit.value)
const canExport = computed(() => hasPermission(PERMISSIONS.EmployeesExport))
const canViewRoles = computed(() => hasPermission(PERMISSIONS.UsersView))

const generalSettings = useGeneralSettingsStore()
const currencySymbol = computed(() => {
  const code = generalSettings.currencyCode
  try {
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: code })
      .formatToParts(0)
      .find((part) => part.type === 'currency')?.value || code
  } catch {
    return code
  }
})

const compensationModels = [
  { value: '1', label: 'Hourly Rate', badge: 'Standard Clock', description: 'Paid for total logged clock hours, regardless of standard labor book times.' },
  { value: '2', label: 'Flat Rate per SLH', badge: 'Standard Labor Hour', description: 'Paid per Standard Labor Hour completed on repair orders.' },
  { value: '3', label: 'Monthly Salary', badge: 'Monthly Fixed', description: 'Fixed recurring monthly wage, regardless of billed hours.' },
]
const avatarClasses = [
  'bg-primary-fixed text-on-primary-fixed-variant',
  'bg-surface-container-high text-primary',
  'bg-secondary-container text-on-secondary-fixed-variant',
  'bg-tertiary-fixed text-on-tertiary-fixed-variant',
]
const employees = ref([])
const roles = ref([])
const searchTerm = ref('')
const statusFilter = ref('')
const compFilter = ref('')
const positionFilter = ref('')
const sortOrder = ref('name_asc')
const pageNumber = ref(1)
const pageSize = ref(8)
const loading = ref(false)
const totalCount = ref(0)
const apiActiveCount = ref(0)
const apiInactiveCount = ref(0)
const rolesLoading = ref(false)
const saving = ref(false)
const drawerLoading = ref(false)
const loadError = ref('')
const rolesError = ref('')
const drawerError = ref('')
const drawerOpen = ref(false)
const drawerMode = ref('create')
const drawerEmployee = ref(null)
const pendingAction = ref(null)
const searchInput = ref(null)
const employeeSearchTerm = ref('')
const compensationCandidates = ref([])
const candidateLoading = ref(false)
const candidateError = ref('')
const candidatePage = ref(1)
const candidatePageSize = 10
const candidatePageCount = computed(() => Math.max(1, Math.ceil(compensationCandidates.value.length / candidatePageSize)))
const pagedCompensationCandidates = computed(() => {
  const start = (candidatePage.value - 1) * candidatePageSize
  return compensationCandidates.value.slice(start, start + candidatePageSize)
})
const form = reactive({ employeeId: null, roleId: null, compType: '1', rate: null, rowVersion: null })
const positions = computed(() => roles.value.filter((role) => role.name.toLowerCase() !== 'pending'))
const activeCount = computed(() => compFilter.value === 'Not configured'
  ? employees.value.filter((employee) => employee.active).length
  : apiActiveCount.value)
const inactiveCount = computed(() => compFilter.value === 'Not configured'
  ? employees.value.filter((employee) => !employee.active).length
  : apiInactiveCount.value)
const missingCompCount = computed(() => employees.value.filter((employee) => !employee.compType).length)
const metricCards = computed(() => [
  { label: 'Total Employees', value: totalCount.value, pill: '', icon: 'group', iconClass: 'bg-surface-container-low text-primary-container', note: 'Technicians, advisors & ops', footer: '', footerClass: 'text-primary-container' },
  { label: 'Active Employees', value: activeCount.value, pill: '', icon: 'how_to_reg', iconClass: 'bg-tertiary-fixed/40 text-tertiary', note: 'Assigned to shop bays & shifts', footer: `${totalCount.value ? ((activeCount.value / totalCount.value) * 100).toFixed(1) : 0}% Active`, footerClass: 'text-tertiary' },
  { label: 'Inactive Employees', value: inactiveCount.value, pill: '', icon: 'person_off', iconClass: 'bg-surface-container-high text-secondary', note: 'On leave or off-boarded', footer: '', footerClass: 'text-outline' },
  { label: 'Missing Compensation', value: missingCompCount.value, pill: '', icon: 'report_problem', iconClass: 'bg-error-container/40 text-error', note: compFilter.value === 'Not configured' ? 'Matching employees' : 'On this page', action: 'Filter List' },
])
const filteredEmployees = computed(() => {
  return [...employees.value].sort(compareEmployees)
})
const filteredCount = computed(() => compFilter.value === 'Not configured' ? employees.value.length : totalCount.value)
const pageCount = computed(() => Math.max(1, Math.ceil(filteredCount.value / pageSize.value)))
const pagedEmployees = computed(() => compFilter.value === 'Not configured'
  ? filteredEmployees.value.slice((pageNumber.value - 1) * pageSize.value, pageNumber.value * pageSize.value)
  : filteredEmployees.value)
const rangeStart = computed(() => filteredCount.value ? (pageNumber.value - 1) * pageSize.value + 1 : 0)
const rangeEnd = computed(() => Math.min(rangeStart.value + pagedEmployees.value.length - 1, filteredCount.value))
const hasFilters = computed(() => Boolean(searchTerm.value.trim() || statusFilter.value || compFilter.value || positionFilter.value))
const rateLabel = computed(() => ({
  '1': 'Standard Hourly Rate ($ / hr)',
  '2': 'Flat Rate per Standard Labor Hour ($ / SLH)',
  '3': 'Monthly Base Salary ($ / month)',
}[form.compType] || 'Compensation Rate'))
const drawerTitle = computed(() => ({ create: 'Set Up Employee Compensation', edit: 'Edit Employee Profile', view: 'Employee Profile' }[drawerMode.value]))
watch([searchTerm, statusFilter, compFilter, positionFilter, pageSize], () => {
  pageNumber.value = 1
  scheduleEmployeeLoad(searchTerm.value.trim() ? 300 : 0)
})
watch(pageNumber, () => {
  if (compFilter.value !== 'Not configured') scheduleEmployeeLoad()
})
watch(pageCount, (count) => {
  if (pageNumber.value > count) pageNumber.value = count
})

function field(record, key) {
  if (!record) return undefined
  const camel = key.charAt(0).toLowerCase() + key.slice(1)
  return record[key] ?? record[camel]
}

function recordsFrom(response) {
  const items = Array.isArray(response) ? response : field(response, 'Items') ?? field(response, 'Data')
  if (!Array.isArray(items)) throw new Error('The server returned an unexpected employee list.')
  return items
}

function employeeFilterParams(search, { includeCompensationType = true, includePageFilters = true } = {}) {
  return {
    ...(search.trim() ? { Search: search.trim() } : {}),
    ...(includePageFilters
      ? {
          Status: statusFilter.value === 'Active' ? 1 : statusFilter.value === 'Inactive' ? 2 : 0,
          ...(positionFilter.value ? { RoleId: Number(positionFilter.value) } : {}),
        }
      : {}),
    ...(includePageFilters && includeCompensationType && compFilter.value && compFilter.value !== 'Not configured'
      ? { CompensationType: Number(compFilter.value) }
      : {}),
  }
}

async function fetchEmployeeRecords(search, filters = {}) {
  const pageSizeLimit = 100
  const getPage = (pageNumber) => getEmployees({
    PageNumber: pageNumber,
    PageSize: pageSizeLimit,
    ...employeeFilterParams(search, filters),
  })
  const firstPage = await getPage(1)
  const expectedCount = Number(field(firstPage, 'TotalCount') ?? recordsFrom(firstPage).length)
  const result = recordsFrom(firstPage)
  for (let page = 2; result.length < expectedCount; page += 1) {
    const response = await getPage(page)
    const next = recordsFrom(response)
    if (!next.length) throw new Error('The employee list changed while additional pages were loading.')
    result.push(...next)
  }
  return result
}

function errorMessage(error) {
  const data = error?.response?.data
  const message = field(data, 'Message') ?? field(data, 'Title') ?? (typeof data === 'string' ? data : '')
  if (message) return message
  if (data?.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ')
  return error?.message || 'An unexpected error occurred.'
}

function normalizeCompensationType(value) {
  const type = String(value ?? '').toLowerCase().replace(/[\s_-]/g, '')
  return ({ '1': 'Hourly', hourly: 'Hourly', '2': 'Flat Rate', flatrate: 'Flat Rate', '3': 'Salary', monthlysalary: 'Salary', salary: 'Salary' })[type] || ''
}

function normalizeEmployee(record) {
  const name = String(field(record, 'FullName') ?? '').trim()
  const [firstName = '', ...lastParts] = name.split(/\s+/)
  const id = Number(field(record, 'EmployeeId') ?? field(record, 'Id'))
  const compensation = field(record, 'Compensation')
  const compType = normalizeCompensationType(field(compensation, 'CompensationType'))
  return {
    id,
    userId: Number(field(record, 'UserId')),
    code: `EMP-${String(id).padStart(4, '0')}`,
    firstName,
    lastName: lastParts.join(' '),
    phone: String(field(record, 'PhoneNumber') ?? ''),
    email: String(field(record, 'Email') ?? ''),
    position: String(field(record, 'RoleName') ?? ''),
    roleId: Number(field(record, 'RoleId')),
    compType,
    compensationType: compType === 'Hourly' ? 1 : compType === 'Flat Rate' ? 2 : compType === 'Salary' ? 3 : null,
    rate: field(compensation, 'Amount') == null ? null : Number(field(compensation, 'Amount')),
    active: Boolean(field(record, 'IsActive')),
    rowVersion: field(record, 'CompensationRowVersion') || null,
    avatarClass: avatarClasses[Math.abs(id) % avatarClasses.length],
  }
}

async function loadEmployees() {
  if (!canView.value) {
    loading.value = false
    return
  }
  const requestId = ++employeeLoadRequestId
  loading.value = true
  loadError.value = ''
  try {
    if (compFilter.value === 'Not configured') {
      const records = await fetchEmployeeRecords(searchTerm.value, { includeCompensationType: false })
      if (requestId !== employeeLoadRequestId) return
      const result = records.map(normalizeEmployee).filter((employee) => !employee.compType)
      employees.value = result
      totalCount.value = result.length
      apiActiveCount.value = result.filter((employee) => employee.active).length
      apiInactiveCount.value = result.length - apiActiveCount.value
      return
    }

    const response = await getEmployees({
      PageNumber: pageNumber.value,
      PageSize: pageSize.value,
      ...employeeFilterParams(searchTerm.value),
    })
    if (requestId !== employeeLoadRequestId) return
    employees.value = recordsFrom(response).map(normalizeEmployee)
    totalCount.value = Number(field(response, 'TotalCount') ?? employees.value.length)
    apiActiveCount.value = Number(field(response, 'ActiveCount') ?? 0)
    apiInactiveCount.value = Number(field(response, 'InactiveCount') ?? 0)
  } catch (error) {
    if (requestId !== employeeLoadRequestId) return
    loadError.value = `Unable to load employees: ${errorMessage(error)}`
  } finally {
    if (requestId === employeeLoadRequestId) loading.value = false
  }
}

let employeeLoadTimer
let employeeLoadRequestId = 0

function scheduleEmployeeLoad(delay = 0) {
  clearTimeout(employeeLoadTimer)
  employeeLoadTimer = setTimeout(loadEmployees, delay)
}

async function loadRoles() {
  if (!canViewRoles.value) {
    roles.value = []
    rolesLoading.value = false
    rolesError.value = ''
    return
  }
  rolesLoading.value = true
  rolesError.value = ''
  try {
    const response = await getEmployeeRoles()
    const items = Array.isArray(response) ? response : field(response, 'Data') ?? field(response, 'Items')
    if (!Array.isArray(items)) throw new Error('The server returned an unexpected roles list.')
    roles.value = items
      .map((role) => ({ id: Number(field(role, 'Id')), name: String(field(role, 'Name') ?? '') }))
      .filter((role) => role.id > 0 && role.name)
      .sort((left, right) => left.name.localeCompare(right.name))
  } catch (error) {
    rolesError.value = `Unable to load employee roles: ${errorMessage(error)}`
  } finally {
    rolesLoading.value = false
  }
}

async function loadPageData() {
  if (!canView.value) return
  await Promise.all([loadEmployees(), loadRoles()])
}

function fullName(employee) {
  return `${employee?.firstName || ''} ${employee?.lastName || ''}`.trim()
}

function compareEmployees(left, right) {
  if (sortOrder.value === 'name_desc') return fullName(right).localeCompare(fullName(left))
  if (sortOrder.value === 'position') return left.position.localeCompare(right.position) || fullName(left).localeCompare(fullName(right))
  if (sortOrder.value === 'comp') return (Number(right.rate) || 0) - (Number(left.rate) || 0)
  return fullName(left).localeCompare(fullName(right))
}

function initials(employee) {
  return `${employee?.firstName?.[0] || ''}${employee?.lastName?.[0] || ''}`.toUpperCase() || '—'
}

function formatRate(rate) {
  return formatConfiguredCurrency(Number(rate) || 0)
}

function compensationUnit(compType) {
  return { Hourly: 'hr', 'Flat Rate': 'SLH', Salary: 'mo', '1': 'hr', '2': 'SLH', '3': 'mo' }[compType] || ''
}

function compensationClass(compType) {
  return {
    Hourly: 'bg-primary-fixed text-on-primary-fixed-variant',
    'Flat Rate': 'bg-secondary-fixed text-on-secondary-fixed-variant',
    Salary: 'bg-tertiary-fixed text-on-tertiary-fixed-variant',
  }[compType] || ''
}

function openCreate() {
  if (!canCreate.value) return
  drawerMode.value = 'create'
  drawerEmployee.value = null
  drawerError.value = ''
  candidateError.value = ''
  compensationCandidates.value = []
  candidatePage.value = 1
  employeeSearchTerm.value = ''
  Object.assign(form, { employeeId: null, roleId: null, compType: '1', rate: null, rowVersion: null })
  drawerOpen.value = true
  loadCompensationCandidates('')
}

async function openDrawer(mode, employee) {
  if (mode === 'create' && !canCreate.value) return
  if (mode === 'edit' && !(canEdit.value || canCreate.value)) return
  drawerMode.value = mode
  drawerEmployee.value = employee
  drawerError.value = ''
  drawerLoading.value = true
  drawerOpen.value = true
  try {
    const detail = normalizeEmployee(await getEmployee(employee.id))
    drawerEmployee.value = detail
    if (mode === 'edit' && !detail.compType) {
      startCompensationSetup(detail)
      return
    }
    Object.assign(form, {
      employeeId: detail.id,
      roleId: detail.roleId,
      compType: detail.compensationType ? String(detail.compensationType) : '1',
      rate: detail.rate,
      rowVersion: detail.rowVersion,
    })
  } catch (error) {
    drawerError.value = `Unable to load employee profile: ${errorMessage(error)}`
  } finally {
    drawerLoading.value = false
  }
}

function startCompensationSetup(employee) {
  if (!canCreate.value) return
  drawerMode.value = 'create'
  drawerError.value = ''
  candidateError.value = ''
  employeeSearchTerm.value = fullName(employee)
  Object.assign(form, {
    employeeId: employee.id,
    roleId: null,
    compType: '1',
    rate: null,
    rowVersion: null,
  })
  loadCompensationCandidates(employeeSearchTerm.value)
}

function startEmployeeEdit() {
  if (!(canEdit.value || canCreate.value)) return
  const employee = drawerEmployee.value
  if (!employee) return
  if (!employee.compType) {
    startCompensationSetup(employee)
    return
  }
  drawerError.value = ''
  drawerMode.value = 'edit'
}

let candidateSearchTimer
let candidateRequestId = 0

function searchCompensationCandidates() {
  if (!canCreate.value) return
  form.employeeId = null
  candidatePage.value = 1
  clearTimeout(candidateSearchTimer)
  candidateRequestId += 1
  candidateLoading.value = true
  candidateError.value = ''
  compensationCandidates.value = []
  candidateSearchTimer = setTimeout(() => {
    loadCompensationCandidates(employeeSearchTerm.value)
  }, 300)
}

async function loadCompensationCandidates(search) {
  if (!canCreate.value) {
    candidateLoading.value = false
    compensationCandidates.value = []
    return
  }
  const requestId = ++candidateRequestId
  candidateLoading.value = true
  candidateError.value = ''
  compensationCandidates.value = []
  candidatePage.value = 1
  try {
    const records = await fetchEmployeeRecords(search, { includePageFilters: false })
    if (requestId !== candidateRequestId) return
    compensationCandidates.value = records
      .map(normalizeEmployee)
      .filter((employee) => !employee.compType)
    candidatePage.value = 1
  } catch (error) {
    if (requestId !== candidateRequestId) return
    candidateError.value = `Unable to search employees: ${errorMessage(error)}`
  } finally {
    if (requestId === candidateRequestId) candidateLoading.value = false
  }
}

function changeCandidatePage(page) {
  candidatePage.value = page
  form.employeeId = null
}

function closeDrawer(force = false) {
  if (saving.value && !force) return
  clearTimeout(candidateSearchTimer)
  candidateRequestId += 1
  candidateLoading.value = false
  drawerOpen.value = false
  drawerEmployee.value = null
  drawerError.value = ''
}

async function saveEmployee() {
  if (!(drawerMode.value === 'create' ? canCreate.value : canEdit.value)) {
    toast.error('You do not have permission to manage employees.')
    return
  }
  if (saving.value) return
  if (drawerMode.value === 'edit' && (!Number.isInteger(Number(form.roleId)) || Number(form.roleId) <= 0)) {
    toast.error('Choose an employee role.')
    return
  }
  if (!Number.isInteger(Number(form.compType)) || ![1, 2, 3].includes(Number(form.compType)) || !Number.isFinite(Number(form.rate)) || Number(form.rate) <= 0) {
    toast.error(`Choose a compensation model and enter an amount greater than ${formatRate(0)}.`)
    return
  }

  const compensation = { CompensationType: Number(form.compType), Amount: Number(form.rate) }
  saving.value = true
  drawerError.value = ''
  try {
    if (drawerMode.value === 'create') {
      if (!Number.isInteger(Number(form.employeeId)) || Number(form.employeeId) <= 0) throw new Error('Select an existing employee.')
      await createEmployeeCompensation({ EmployeeId: Number(form.employeeId), Compensation: compensation })
      toast.success('Employee compensation configured successfully.')
    } else {
      if (!form.rowVersion) throw new Error('The employee concurrency token is missing. Reload the profile and try again.')
      await updateEmployee(drawerEmployee.value.id, {
        RoleId: Number(form.roleId),
        Compensation: compensation,
        RowVersion: form.rowVersion,
      })
      toast.success('Employee updated successfully.')
    }
    closeDrawer(true)
    await loadEmployees()
  } catch (error) {
    drawerError.value = drawerMode.value === 'create'
      ? `Unable to configure employee compensation: ${errorMessage(error)}`
      : `Unable to update employee: ${errorMessage(error)}`
  } finally {
    saving.value = false
  }
}

async function confirmEmployeeAction() {
  if (!canEdit.value) return
  const action = pendingAction.value
  if (!action || saving.value) return
  saving.value = true
  try {
    if (action.type === 'activate') {
      await activateEmployee(action.employee.id)
      toast.success(`${fullName(action.employee)} reactivated successfully.`)
    } else {
      await deactivateEmployee(action.employee.id)
      toast.success(`${fullName(action.employee)} deactivated successfully.`)
    }
    pendingAction.value = null
    await loadEmployees()
  } catch (error) {
    toast.error(`Unable to ${action.type === 'activate' ? 'reactivate' : 'deactivate'} employee: ${errorMessage(error)}`)
  } finally {
    saving.value = false
  }
}

function resetFilters() {
  searchTerm.value = ''
  statusFilter.value = ''
  compFilter.value = ''
  positionFilter.value = ''
  sortOrder.value = 'name_asc'
  pageNumber.value = 1
}

async function exportRoster() {
  if (!canExport.value) return
  try {
    await downloadCsv('/employees/export/csv', csvFileName('employees'))
    toast.success('Employee roster exported')
  } catch (error) {
    toast.error(`Unable to export employee roster: ${errorMessage(error)}`)
  }
}

function handleShortcut(event) {
  if ((event.metaKey || event.ctrlKey) && event.key.toLowerCase() === 'k') {
    event.preventDefault()
    searchInput.value?.focus()
  }
  if (event.key === 'Escape') {
    pendingAction.value = null
    if (drawerOpen.value && !saving.value) closeDrawer()
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleShortcut)
  loadPageData()
})
onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleShortcut)
  clearTimeout(candidateSearchTimer)
  clearTimeout(employeeLoadTimer)
  employeeLoadRequestId += 1
  candidateRequestId += 1
})
</script>
