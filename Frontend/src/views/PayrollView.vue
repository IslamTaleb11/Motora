<template>
  <section class="mx-auto w-full max-w-[1680px] px-gutter-lg pb-space-2xl pt-space-lg">
    <PageHeader
      title="Employee Payroll"
      description="Calculate employee earnings, finalize monthly payrolls, and manage payments."
      :breadcrumbs="[{ label: 'Operations', to: '/dashboard' }, { label: 'Management' }, { label: 'Employees', to: '/employees' }, { label: 'Payroll' }]"
    >
      <template #actions>
        <button class="motora-secondary-button" type="button" @click="openPeriodModal">
          <span class="material-symbols-outlined text-[16px] text-primary">calendar_month</span>{{ pagePeriodLabel }}
        </button>
        <button v-if="canManage" class="motora-primary-button" type="button" @click="openCalculateModal">
          <span class="material-symbols-outlined text-[16px]">calculate</span>Calculate Payroll
        </button>
        <button v-if="canExport" class="motora-secondary-button" type="button" @click="exportCsv">
          <span class="material-symbols-outlined text-[16px]">file_download</span>Export CSV
        </button>
      </template>
    </PageHeader>

    <section class="mb-space-lg grid grid-cols-1 gap-space-md sm:grid-cols-2 lg:grid-cols-4" aria-label="Payroll statistics">
      <article v-for="card in summaryCards" :key="card.label" class="rounded-xl bg-surface-container-lowest p-space-md shadow-sm">
        <div class="flex items-center justify-between">
          <span class="text-label-md font-semibold uppercase tracking-wider text-outline">{{ card.label }}</span>
          <span class="flex h-8 w-8 items-center justify-center rounded-lg" :class="card.iconClass">
            <span class="material-symbols-outlined text-[18px]">{{ card.icon }}</span>
          </span>
        </div>
        <div class="mt-space-md text-headline-xl font-semibold tracking-tight text-on-surface">{{ card.value }}</div>
        <div class="mt-1 text-body-sm text-on-surface-variant">{{ card.caption }}</div>
      </article>
    </section>
    <div v-if="statisticsError" class="mb-space-lg flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-md py-space-sm text-body-sm text-on-error-container" role="alert">
      <span>{{ statisticsError }}</span>
      <button class="shrink-0 font-semibold underline" type="button" :disabled="statisticsLoading" @click="loadPayrollStatistics">Retry statistics</button>
    </div>

    <div class="mb-space-2xl grid grid-cols-1 items-start gap-space-lg xl:grid-cols-12">
      <section class="overflow-hidden rounded-xl bg-surface-container-lowest shadow-sm" :class="canManagePayments && canViewPaymentMethods ? 'xl:col-span-8' : 'xl:col-span-12'" aria-label="Employee payroll table">
        <div class="flex flex-col gap-space-sm p-space-md sm:flex-row sm:items-center sm:justify-between">
          <label class="relative w-full sm:max-w-md">
            <span class="material-symbols-outlined absolute left-3 top-2.5 text-[18px] text-outline">search</span>
            <input v-model="payrollTableSearch" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search employee name..." type="search" />
          </label>
          <div class="flex items-center gap-1 rounded-lg bg-surface-container-low p-1">
            <button v-for="tab in payrollTableTabs" :key="tab.value" class="rounded px-space-sm py-1 text-label-sm" :class="payrollTableStatus === tab.value ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-on-surface-variant'" type="button" @click="loadPagePayrollDetails(1, tab.value)">
              {{ tab.label }}
            </button>
          </div>
        </div>
        <div v-if="payrollTableError" class="mx-space-md mb-space-sm flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">
          <span>{{ payrollTableError }}</span>
          <button class="shrink-0 font-semibold underline" type="button" :disabled="payrollTableLoading" @click="loadPagePayrollDetails(payrollTablePage)">Retry</button>
        </div>
        <div v-if="payrollTableLoading" class="flex min-h-40 items-center justify-center gap-space-sm text-body-sm text-secondary" role="status">
          <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading payroll details for {{ pagePeriodLabel }}...
        </div>
        <ScrollableTable v-else>
          <table class="w-full min-w-[980px] border-collapse text-left text-body-sm">
            <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-on-surface-variant">
              <tr>
                <th class="px-space-md py-3 font-semibold">Employee</th>
                <th class="px-space-md py-3 font-semibold">Comp Model</th>
                <th class="px-space-md py-3 text-right font-semibold">RO Earnings</th>
                <th class="px-space-md py-3 text-right font-semibold">Base Salary</th>
                <th class="px-space-md py-3 text-right font-semibold">Bonus/Hours</th>
                <th class="px-space-md py-3 text-right font-semibold">Deductions</th>
                <th class="px-space-md py-3 text-right font-semibold">Net Total</th>
                <th class="px-space-md py-3 text-center font-semibold">Status</th>
                <th class="px-space-md py-3 text-right font-semibold">Action</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-surface-container">
              <tr v-for="employee in payrollTableRows" :key="employee.employeeId" class="transition-colors hover:bg-surface-container-low/60" :class="{ 'bg-primary-fixed/20': selectedEmployee?.code === employee.code }" @click="selectEmployee(employee)">
                <td class="px-space-md py-3">
                  <div class="flex items-center gap-space-sm">
                    <span class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full text-label-md font-bold" :class="employee.avatarClass">{{ initials(employee.name) }}</span>
                    <div>
                      <div class="flex items-center gap-1.5 text-label-lg font-semibold text-on-surface"><span>{{ employee.name }}</span><span v-if="employee.status === 'Unpaid'" class="h-1.5 w-1.5 rounded-full bg-error"></span></div>
                      <div class="mt-0.5 flex items-center gap-1.5"><span class="rounded bg-surface-container-high px-1.5 py-0.2 font-mono text-[10px]">ID {{ employee.employeeId }}</span><span class="text-[11px] text-outline">{{ employee.position }}</span></div>
                    </div>
                  </div>
                </td>
                <td class="px-space-md py-3 text-label-md"><span class="inline-flex items-center gap-1" :class="employee.model === 'Flat Rate' ? 'text-primary' : 'text-on-surface-variant'"><span class="material-symbols-outlined text-[14px]">{{ employee.model === 'Flat Rate' ? 'tune' : 'calendar_today' }}</span>{{ employee.model }}</span></td>
                <td class="px-space-md py-3 text-right font-mono" :class="employee.ro ? 'text-on-surface' : 'text-outline'">{{ money(employee.ro) }}</td>
                <td class="px-space-md py-3 text-right font-mono" :class="employee.base ? 'text-on-surface' : 'text-outline'">{{ money(employee.base) }}</td>
                <td class="px-space-md py-3 text-right font-mono text-tertiary">{{ employee.bonus ? '+' : '' }}{{ money(employee.bonus) }}</td>
                <td class="px-space-md py-3 text-right font-mono" :class="employee.deductions ? 'text-error' : 'text-outline'">{{ employee.deductions ? '-' : '' }}{{ money(employee.deductions) }}</td>
                <td class="px-space-md py-3 text-right font-mono text-[14px] font-bold text-on-surface">{{ money(employee.net) }}</td>
                <td class="px-space-md py-3 text-center">
                  <span class="inline-flex items-center gap-1 rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="employee.status === 'Paid' ? 'bg-tertiary-fixed text-on-tertiary-fixed' : 'bg-error-container text-on-error-container'">
                    <span v-if="employee.status === 'Paid'" class="material-symbols-outlined text-[12px]">check</span>{{ employee.status }}
                  </span>
                </td>
                <td class="px-space-md py-3 text-right">
                  <button v-if="employee.status === 'Unpaid' && canManagePayments && canViewPaymentMethods" class="ml-auto inline-flex h-8 items-center gap-1 rounded-lg bg-primary-container px-space-sm text-label-sm font-semibold text-on-primary" type="button" @click.stop="selectEmployee(employee)">
                    <span class="material-symbols-outlined text-[15px]">send_money</span>Pay Full
                  </button>
                  <button v-else class="ml-auto inline-flex h-8 items-center gap-1 rounded text-primary px-space-sm text-label-sm" type="button" @click.stop="openSlipForEmployee(employee)">
                    <span class="material-symbols-outlined text-[15px]">receipt_long</span>Slip
                  </button>
                </td>
              </tr>
              <tr v-if="!payrollTableRows.length && !payrollTableError"><td colspan="9" class="px-space-md py-space-2xl text-center text-body-sm text-secondary">No payroll details found for {{ pagePeriodLabel }}.</td></tr>
            </tbody>
          </table>
        </ScrollableTable>
        <footer class="flex items-center justify-between border-t border-outline-variant/30 px-space-md py-space-sm text-label-sm text-secondary">
          <span>Showing {{ payrollTableRows.length }} of {{ payrollTableTotalCount }} payroll records</span>
          <div class="flex items-center gap-2">
            <label class="hidden items-center gap-1 sm:flex">Rows
              <select v-model.number="payrollTablePageSize" class="h-7 rounded bg-surface-container-low px-1 text-label-sm" aria-label="Payroll rows per page" @change="loadPagePayrollDetails(1)">
                <option :value="10">10</option><option :value="25">25</option><option :value="50">50</option>
              </select>
            </label>
            <button class="flex h-7 w-7 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:opacity-40" type="button" aria-label="Previous payroll page" :disabled="payrollTablePage <= 1 || payrollTableLoading" @click="loadPagePayrollDetails(payrollTablePage - 1)">
              <span class="material-symbols-outlined text-[16px]">chevron_left</span>
            </button>
            <span>Page {{ payrollTablePage }} / {{ payrollTablePageCount }}</span>
            <button class="flex h-7 w-7 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:opacity-40" type="button" aria-label="Next payroll page" :disabled="payrollTablePage >= payrollTablePageCount || payrollTableLoading" @click="loadPagePayrollDetails(payrollTablePage + 1)">
              <span class="material-symbols-outlined text-[16px]">chevron_right</span>
            </button>
          </div>
        </footer>
      </section>

      <aside v-if="canManagePayments && canViewPaymentMethods" class="xl:col-span-4">
        <div class="sticky top-20 overflow-hidden rounded-xl bg-surface-container-lowest shadow-md">
          <header class="flex items-start justify-between bg-surface-container-low/60 p-space-md">
            <div>
              <div class="flex items-center gap-2"><span class="h-2.5 w-2.5 rounded-full bg-primary-container"></span><h2 class="text-headline-sm font-semibold text-on-surface">Record Full Payment</h2></div>
              <p class="mt-1 text-body-sm text-on-surface-variant">Full settlement only. No partial balances.</p>
            </div>
          </header>
          <form class="flex flex-col gap-space-md p-space-md" @submit.prevent="confirmPayment">
            <div class="flex items-center justify-between rounded-lg bg-surface-container-low p-space-sm">
              <div class="flex items-center gap-space-sm">
                <span class="flex h-10 w-10 items-center justify-center rounded-full bg-primary-container text-label-lg font-bold text-on-primary">{{ initials(selectedEmployee.name) }}</span>
                <div><div class="text-label-lg font-semibold text-on-surface">{{ selectedEmployee.name }}</div><div class="font-mono text-[11px] text-outline">{{ selectedEmployee.code }} - {{ selectedEmployee.position }}</div></div>
              </div>
            </div>
            <div class="flex items-center justify-between rounded-xl bg-primary-fixed/50 p-space-md">
              <div><span class="text-label-sm font-bold uppercase text-primary">Net Settlement Owed</span><div class="mt-0.5 font-mono text-headline-xl font-bold text-primary">{{ money(selectedEmployee.net) }}</div></div>
              <span class="flex h-10 w-10 items-center justify-center rounded-full bg-primary-container text-on-primary"><span class="material-symbols-outlined text-[22px]">account_balance_wallet</span></span>
            </div>
            <fieldset>
              <legend class="mb-1.5 text-label-md text-on-surface">Payment Channel / Method</legend>
              <div v-if="paymentMethodsLoading" class="flex items-center gap-2 rounded-lg bg-surface-container-low p-3 text-body-sm text-secondary" role="status">
                <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading payment methods...
              </div>
              <div v-else-if="paymentMethodsError" class="flex items-center justify-between gap-2 rounded-lg bg-error-container p-3 text-body-sm text-on-error-container" role="alert">
                <span>{{ paymentMethodsError }}</span>
                <button class="shrink-0 font-semibold underline" type="button" @click="loadPaymentMethods">Retry</button>
              </div>
              <div v-else-if="!paymentMethods.length" class="rounded-lg bg-surface-container-low p-3 text-body-sm text-secondary">
                No active payment methods are available.
              </div>
              <div v-else class="grid grid-cols-2 gap-2">
                <label v-for="method in paymentMethods" :key="method.id" class="flex cursor-pointer items-center gap-2 rounded-lg bg-surface-container-low p-2" :class="{ 'ring-2 ring-primary/30': selectedPaymentMethodId === method.id }">
                  <input v-model="selectedPaymentMethodId" class="accent-primary" type="radio" :value="method.id" />
                  <span class="text-label-md font-semibold text-on-surface">{{ method.name }}</span>
                </label>
              </div>
            </fieldset>
            <label><span class="mb-1 block text-label-md text-on-surface">Internal Accounting Notes <span class="font-normal text-outline">(optional)</span></span><textarea v-model="paymentNotes" class="w-full rounded bg-surface-container-low p-2.5 text-body-sm focus:outline-none focus:ring-2 focus:ring-primary/20" rows="2" placeholder="Add a note (optional)"></textarea></label>
            <div class="flex items-start gap-2 rounded bg-surface-container-high/60 p-space-sm"><span class="material-symbols-outlined mt-0.5 text-[16px] text-primary">lock_clock</span><span class="text-[11px] leading-tight text-on-surface-variant"><strong>Immutable fiscal record:</strong> Once confirmed, this payment voucher cannot be deleted.</span></div>
            <div class="pt-space-xs">
              <button class="h-9 w-full rounded-lg bg-primary-container text-label-lg font-semibold text-on-primary disabled:cursor-not-allowed disabled:opacity-50" type="submit" :disabled="selectedEmployee.status === 'Paid' || submitting || !canManagePayments || !canViewPaymentMethods">{{ submitting ? 'Processing...' : `Confirm Full (${money(selectedEmployee.net)})` }}</button>
            </div>
          </form>
        </div>
      </aside>
    </div>

    <Teleport to="body">
      <div v-if="periodModalOpen" class="fixed inset-0 z-[100] flex items-center justify-center bg-inverse-surface/40 p-space-md backdrop-blur-[2px]" @click.self="periodModalOpen = false">
        <section class="w-full max-w-md rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="payroll-period-title">
          <header class="flex items-start justify-between border-b border-outline-variant/30 p-space-lg">
            <div>
              <h2 id="payroll-period-title" class="text-headline-md font-semibold text-on-surface">Choose Payroll Period</h2>
              <p class="mt-1 text-body-sm text-on-surface-variant">Load finalized payroll details for a month.</p>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low" type="button" aria-label="Close period selector" @click="periodModalOpen = false">
              <span class="material-symbols-outlined">close</span>
            </button>
          </header>
          <form class="space-y-space-md p-space-lg" @submit.prevent="applyPagePeriod">
            <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
              <label>
                <span class="mb-1 block text-label-md font-semibold text-on-surface">Month</span>
                <select v-model.number="pageMonthDraft" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                  <option v-for="month in months" :key="month.value" :value="month.value">{{ month.label }}</option>
                </select>
              </label>
              <label>
                <span class="mb-1 block text-label-md font-semibold text-on-surface">Year</span>
                <select v-model.number="pageYearDraft" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                  <option v-for="year in yearOptions" :key="year" :value="year">{{ year }}</option>
                </select>
              </label>
            </div>
            <div class="flex justify-end gap-space-sm border-t border-outline-variant/30 pt-space-md">
              <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface hover:bg-surface-container-low" type="button" @click="periodModalOpen = false">Cancel</button>
              <button class="h-9 rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary" type="submit">Load Payroll</button>
            </div>
          </form>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div v-if="slipOpen && slipData" class="fixed inset-0 z-[110] flex items-center justify-center bg-inverse-surface/40 p-space-md backdrop-blur-[2px]" @click.self="closeSlip">
        <section class="w-full max-w-2xl overflow-hidden rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="payroll-slip-title">
          <header class="flex items-center justify-between gap-space-sm border-b border-outline-variant/30 bg-surface-container-low px-space-lg py-space-md">
            <div class="flex items-center gap-space-sm">
              <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-fixed text-primary"><span class="material-symbols-outlined text-[20px]">receipt_long</span></span>
              <div>
                <h2 id="payroll-slip-title" class="text-headline-sm font-semibold text-on-surface">Payment Slip</h2>
                <p class="text-label-sm text-outline">{{ slipData.slipNo }}</p>
              </div>
            </div>
            <div class="flex items-center gap-space-xs">
              <button class="inline-flex h-9 items-center gap-1 rounded-lg bg-surface-container px-space-sm text-label-lg text-on-surface hover:bg-surface-container-high" type="button" @click="printSlip">
                <span class="material-symbols-outlined text-[18px]">download</span>Download PDF
              </button>
              <button class="inline-flex h-9 items-center gap-1 rounded-lg bg-primary-container px-space-sm text-label-lg text-on-primary hover:bg-primary" type="button" @click="printSlip">
                <span class="material-symbols-outlined text-[18px]">print</span>Print
              </button>
              <button class="flex h-9 w-9 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low" type="button" aria-label="Close slip" @click="closeSlip">
                <span class="material-symbols-outlined">close</span>
              </button>
            </div>
          </header>
          <div class="max-h-[80vh] overflow-y-auto p-space-lg">
            <div class="payroll-slip-print-area rounded-xl border border-outline-variant/20 bg-surface-container-lowest p-space-xl">
              <div class="flex items-start justify-between gap-space-md border-b border-outline-variant/20 pb-space-md">
                <div class="flex items-center gap-space-sm">
                  <div class="flex h-11 w-11 items-center justify-center rounded-lg bg-primary-container text-on-primary">
                    <span class="material-symbols-outlined text-[24px]">build_circle</span>
                  </div>
                  <div>
                    <div class="text-label-sm font-semibold uppercase tracking-[0.18em] text-primary">Workshop</div>
                    <div class="text-headline-md font-semibold text-on-surface">Motora</div>
                    <div class="text-body-sm text-on-surface-variant">Employee Payroll Payment Slip</div>
                  </div>
                </div>
                <div class="text-right">
                  <div class="text-headline-sm font-semibold text-on-surface">{{ slipData.slipNo }}</div>
                  <div class="mt-1 text-body-sm text-on-surface-variant">Period: {{ slipData.period }}</div>
                  <div class="text-body-sm text-on-surface-variant">Date: {{ formatConfiguredDateTime(slipData.paidAt) }}</div>
                  <span class="mt-2 inline-flex rounded-full bg-tertiary-fixed px-2 py-0.5 text-label-sm font-semibold text-on-tertiary-fixed">{{ slipData.status }}</span>
                </div>
              </div>

              <div class="mt-space-md grid grid-cols-1 gap-space-md sm:grid-cols-2">
                <div class="rounded-lg bg-surface-container-low p-space-md">
                  <div class="text-label-sm font-semibold uppercase tracking-wider text-outline">Employee</div>
                  <div class="mt-1 text-body-md font-semibold text-on-surface">{{ slipData.employeeName }}</div>
                  <div class="text-body-sm text-on-surface-variant">{{ slipData.employeeCode }} · {{ slipData.position }}</div>
                  <div class="text-body-sm text-on-surface-variant">Model: {{ slipData.compensationModel }}</div>
                </div>
                <div class="rounded-lg bg-surface-container-low p-space-md">
                  <div class="text-label-sm font-semibold uppercase tracking-wider text-outline">Payment</div>
                  <div class="mt-1 text-body-sm text-on-surface-variant">Method: <span class="font-semibold text-on-surface">{{ slipData.paymentMethod }}</span></div>
                  <div class="text-body-sm text-on-surface-variant">Period: <span class="font-semibold text-on-surface">{{ slipData.period }}</span></div>
                  <div v-if="slipData.notes" class="text-body-sm text-on-surface-variant">Notes: <span class="text-on-surface">{{ slipData.notes }}</span></div>
                </div>
              </div>

              <div class="mt-space-md overflow-hidden rounded-lg border border-outline-variant/20">
                <table class="w-full text-left">
                  <thead class="bg-surface-container-low">
                    <tr>
                      <th class="px-space-md py-space-sm text-label-sm font-semibold uppercase tracking-wider text-outline">Description</th>
                      <th class="px-space-md py-space-sm text-right text-label-sm font-semibold uppercase tracking-wider text-outline">Amount</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-outline-variant/10 text-body-sm">
                    <tr><td class="px-space-md py-space-sm text-on-surface">Repair Order Earnings</td><td class="px-space-md py-space-sm text-right font-mono text-on-surface">{{ money(slipData.repairEarnings) }}</td></tr>
                    <tr><td class="px-space-md py-space-sm text-on-surface">Base Salary</td><td class="px-space-md py-space-sm text-right font-mono text-on-surface">{{ money(slipData.baseSalary) }}</td></tr>
                    <tr><td class="px-space-md py-space-sm text-on-surface">Bonus / Hours</td><td class="px-space-md py-space-sm text-right font-mono text-on-surface">{{ money(slipData.bonus) }}</td></tr>
                    <tr><td class="px-space-md py-space-sm text-on-surface">Deductions</td><td class="px-space-md py-space-sm text-right font-mono text-error">-{{ money(slipData.deductions) }}</td></tr>
                  </tbody>
                </table>
              </div>

              <div class="mt-space-md ml-auto max-w-xs space-y-1">
                <div class="flex items-center justify-between border-t border-outline-variant/20 pt-space-sm">
                  <span class="text-label-lg font-semibold text-on-surface">Net Total Paid</span>
                  <span class="font-mono text-headline-sm font-semibold text-primary">{{ money(slipData.netTotal) }}</span>
                </div>
              </div>

              <div class="mt-space-xl flex items-end justify-between gap-space-md border-t border-outline-variant/20 pt-space-md">
                <p class="max-w-sm text-label-sm text-outline">This slip confirms the payroll payment record for the selected employee and period.</p>
                <div class="text-center">
                  <div class="mb-1 h-10 w-40 border-b border-outline-variant/40"></div>
                  <div class="text-label-sm text-outline">Authorized Signature</div>
                </div>
              </div>
            </div>
          </div>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div v-if="calculateModalOpen && canManage" class="fixed inset-0 z-[100] flex items-center justify-center bg-inverse-surface/40 p-space-md backdrop-blur-[2px]" @click.self="closeCalculateModal">
        <section class="w-full max-w-md rounded-xl bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="calculate-payroll-title">
          <header class="flex items-start justify-between border-b border-outline-variant/30 p-space-lg">
            <div>
              <div class="flex items-center gap-2">
                <span class="flex h-9 w-9 items-center justify-center rounded-lg bg-primary-fixed text-primary"><span class="material-symbols-outlined text-[20px]">calculate</span></span>
                <div>
                  <h2 id="calculate-payroll-title" class="text-headline-md font-semibold text-on-surface">Calculate Payroll</h2>
                  <p class="text-body-sm text-on-surface-variant">Select the payroll month</p>
                </div>
              </div>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low" type="button" aria-label="Close payroll calculator" @click="closeCalculateModal">
              <span class="material-symbols-outlined">close</span>
            </button>
          </header>
          <form class="space-y-space-md p-space-lg" @submit.prevent="calculatePayroll">
            <div v-if="calculateError" class="rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">{{ calculateError }}</div>
            <div class="grid grid-cols-1 gap-space-md sm:grid-cols-2">
              <label>
                <span class="mb-1 block text-label-md font-semibold text-on-surface">Month</span>
                <select v-model.number="selectedMonth" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                  <option v-for="month in months" :key="month.value" :value="month.value">{{ month.label }}</option>
                </select>
              </label>
              <label>
                <span class="mb-1 block text-label-md font-semibold text-on-surface">Year</span>
                <select v-model.number="selectedYear" class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-sm text-on-surface focus:outline-none focus:ring-2 focus:ring-primary/20">
                  <option v-for="year in yearOptions" :key="year" :value="year">{{ year }}</option>
                </select>
              </label>
            </div>
            <div class="flex items-center justify-end gap-space-sm border-t border-outline-variant/30 pt-space-md">
              <button class="h-9 rounded-lg px-space-md text-label-lg text-on-surface hover:bg-surface-container-low" type="button" @click="closeCalculateModal">Cancel</button>
              <button class="inline-flex h-9 items-center justify-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary disabled:cursor-not-allowed disabled:opacity-60" type="submit" :disabled="calculating">
                <span v-if="calculating" class="material-symbols-outlined animate-spin text-[18px]">progress_activity</span>
                <span class="material-symbols-outlined text-[18px]">{{ calculating ? '' : 'calculate' }}</span>
                {{ calculating ? 'Calculating...' : 'Calculate' }}
              </button>
            </div>
          </form>
        </section>
      </div>
    </Teleport>

    <Teleport to="body">
      <div v-if="calculationResult" class="fixed inset-0 z-[90] flex justify-end bg-inverse-surface/40 backdrop-blur-[2px]" @click.self="calculationResult = null">
        <aside class="h-full w-full max-w-xl overflow-y-auto bg-surface-container-lowest shadow-2xl" role="dialog" aria-modal="true" aria-labelledby="payroll-result-title">
          <header class="sticky top-0 z-10 flex items-start justify-between border-b border-outline-variant/30 bg-surface-container-lowest p-space-lg">
            <div>
              <p class="text-label-sm font-semibold uppercase tracking-wider text-outline">Payroll calculation</p>
              <h2 id="payroll-result-title" class="mt-1 text-headline-md font-semibold text-on-surface">{{ calculatedPeriodLabel }}</h2>
            </div>
            <button class="flex h-8 w-8 items-center justify-center rounded-lg text-outline hover:bg-surface-container-low" type="button" aria-label="Close calculation result" @click="calculationResult = null">
              <span class="material-symbols-outlined">close</span>
            </button>
          </header>
          <div class="space-y-space-lg p-space-lg">
            <article class="rounded-xl bg-primary-container p-space-lg text-on-primary shadow-sm">
              <p class="text-label-md font-semibold uppercase tracking-wider text-on-primary/80">Total Month Earnings</p>
              <p class="mt-2 font-mono text-headline-xl font-bold">{{ money(calculationResult.totalMonthEarning ?? calculationResult.TotalMonthEarning) }}</p>
              <p class="mt-1 text-body-sm text-on-primary/80">{{ calculationEmployees.length }} employee{{ calculationEmployees.length === 1 ? '' : 's' }} calculated</p>
            </article>
            <div v-if="finalizeError" class="rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">{{ finalizeError }}</div>
            <section v-if="!payrollFinalized" class="overflow-hidden rounded-xl border border-outline-variant/30" aria-label="Calculated employee earnings">
              <ScrollableTable>
                <table class="w-full min-w-[560px] border-collapse text-left text-body-sm">
                  <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-on-surface-variant">
                    <tr>
                      <th class="px-space-md py-3 font-semibold">Employee</th>
                      <th class="px-space-md py-3 font-semibold">Role</th>
                      <th class="px-space-md py-3 font-semibold">Compensation</th>
                      <th class="px-space-md py-3 text-right font-semibold">Monthly Salary</th>
                      <th class="px-space-md py-3 text-right font-semibold">Earned</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-outline-variant/30">
                    <tr v-for="employee in calculationEmployees" :key="employee.employeeId ?? employee.EmployeeId" class="hover:bg-surface-container-low/60">
                      <td class="whitespace-nowrap px-space-md py-3">
                        <div class="flex items-center gap-space-sm">
                          <span class="flex h-8 w-8 items-center justify-center rounded-full bg-primary-fixed text-label-md font-bold text-on-primary-fixed-variant">{{ initials(employee.fullName ?? employee.FullName) }}</span>
                          <span class="font-semibold text-on-surface">{{ employee.fullName ?? employee.FullName }}</span>
                        </div>
                      </td>
                      <td class="px-space-md py-3 text-on-surface-variant">{{ employee.roleName ?? employee.RoleName }}</td>
                      <td class="px-space-md py-3">{{ compensationLabel(employee.compensationType ?? employee.CompensationType) }}</td>
                      <td class="px-space-md py-3 text-right font-mono">{{ money(employee.monthlySalary ?? employee.MonthlySalary) }}</td>
                      <td class="px-space-md py-3 text-right font-mono font-semibold text-on-surface">{{ money(Number(employee.monthTotalEarnings ?? employee.MonthTotalEarnings ?? 0) + Number(employee.monthlySalary ?? employee.MonthlySalary ?? 0)) }}</td>
                    </tr>
                    <tr v-if="!calculationEmployees.length"><td colspan="5" class="px-space-md py-space-2xl text-center text-secondary">No employee earnings found for this month.</td></tr>
                  </tbody>
                </table>
              </ScrollableTable>
            </section>
          <section v-else class="overflow-hidden rounded-xl border border-outline-variant/30" aria-label="Finalized payroll details">
            <div class="flex flex-col gap-space-sm border-b border-outline-variant/30 p-space-sm sm:flex-row sm:items-center sm:justify-between">
              <label class="relative w-full sm:max-w-xs">
                <span class="material-symbols-outlined absolute left-3 top-2.5 text-[18px] text-outline">search</span>
                <input v-model="detailsSearch" class="h-9 w-full rounded-lg bg-surface-container-low pl-9 pr-3 text-body-sm text-on-surface placeholder:text-outline focus:outline-none focus:ring-2 focus:ring-primary/20" placeholder="Search employees..." type="search" aria-label="Search payroll details" />
              </label>
              <div class="flex items-center gap-1 rounded-lg bg-surface-container-low p-1" aria-label="Filter payroll detail status">
                <button v-for="status in detailStatuses" :key="status.value" class="rounded px-space-sm py-1 text-label-sm" :class="detailsStatus === status.value ? 'bg-surface-container-lowest font-semibold text-on-surface shadow-sm' : 'text-on-surface-variant'" type="button" @click="loadPayrollDetails(1, status.value)">
                  {{ status.label }}
                </button>
              </div>
            </div>
            <div v-if="detailsError" class="m-space-sm flex items-center justify-between gap-space-sm rounded-lg bg-error-container px-space-sm py-2 text-body-sm text-on-error-container" role="alert">
              <span>{{ detailsError }}</span>
              <button class="shrink-0 font-semibold underline" type="button" :disabled="detailsLoading" @click="loadPayrollDetails(detailsPage)">Retry</button>
            </div>
            <div v-if="detailsLoading" class="flex min-h-32 items-center justify-center gap-space-sm text-body-sm text-secondary" role="status">
              <span class="material-symbols-outlined animate-spin">progress_activity</span>Loading payroll details...
            </div>
            <ScrollableTable v-else>
              <table class="w-full min-w-[700px] border-collapse text-left text-body-sm">
                <thead class="bg-surface-container-low text-label-sm uppercase tracking-wider text-on-surface-variant">
                  <tr>
                    <th class="px-space-md py-3 font-semibold">Employee</th>
                    <th class="px-space-md py-3 font-semibold">Compensation</th>
                    <th class="px-space-md py-3 text-right font-semibold">Repair Earnings</th>
                    <th class="px-space-md py-3 text-right font-semibold">Monthly Salary</th>
                    <th class="px-space-md py-3 text-right font-semibold">Bonus</th>
                    <th class="px-space-md py-3 text-right font-semibold">Deductions</th>
                    <th class="px-space-md py-3 text-right font-semibold">Net Total</th>
                    <th class="px-space-md py-3 text-center font-semibold">Status</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-outline-variant/30">
                  <tr v-for="employee in payrollDetailRows" :key="employee.employeeId ?? employee.EmployeeId" class="hover:bg-surface-container-low/60">
                    <td class="whitespace-nowrap px-space-md py-3">
                      <div class="flex items-center gap-space-sm">
                        <span class="flex h-8 w-8 items-center justify-center rounded-full bg-primary-fixed text-label-md font-bold text-on-primary-fixed-variant">{{ initials(employee.fullName ?? employee.FullName) }}</span>
                        <span class="font-semibold text-on-surface">{{ employee.fullName ?? employee.FullName }}</span>
                      </div>
                    </td>
                    <td class="px-space-md py-3">{{ compensationLabel(employee.compensationType ?? employee.CompensationType) }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ money(employee.repairEarnings ?? employee.RepairEarnings) }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ money(employee.monthlySalary ?? employee.MonthlySalary) }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ money(employee.bonus ?? employee.Bonus) }}</td>
                    <td class="px-space-md py-3 text-right font-mono">{{ money(employee.deductions ?? employee.Deductions) }}</td>
                    <td class="px-space-md py-3 text-right font-mono font-semibold text-on-surface">{{ money(employee.netTotal ?? employee.NetTotal) }}</td>
                    <td class="px-space-md py-3 text-center">
                      <span class="inline-flex rounded-full px-2 py-0.5 text-label-sm font-semibold" :class="Number(employee.status ?? employee.Status) === 2 ? 'bg-tertiary-fixed text-on-tertiary-fixed' : 'bg-error-container text-on-error-container'">
                        {{ Number(employee.status ?? employee.Status) === 2 ? 'Paid' : 'Unpaid' }}
                      </span>
                    </td>
                  </tr>
                  <tr v-if="!payrollDetailRows.length">
                    <td colspan="8" class="px-space-md py-space-2xl text-center text-secondary">{{ detailsSearch ? 'No payroll details match your search.' : `No ${detailsStatus === 1 ? 'unpaid' : 'paid'} payroll details for this month.` }}</td>
                  </tr>
                </tbody>
              </table>
            </ScrollableTable>
            <footer class="flex items-center justify-between border-t border-outline-variant/30 px-space-md py-space-sm text-label-sm text-secondary">
              <span>Showing {{ payrollDetailRows.length }} of {{ detailsTotalCount }} records</span>
              <div class="flex items-center gap-2">
                <label class="hidden items-center gap-1 sm:flex">Rows
                  <select v-model.number="detailsPageSize" class="h-7 rounded bg-surface-container-low px-1 text-label-sm" aria-label="Payroll details per page" @change="loadPayrollDetails(1)">
                    <option :value="10">10</option><option :value="25">25</option><option :value="50">50</option>
                  </select>
                </label>
                <button class="flex h-7 w-7 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:opacity-40" type="button" aria-label="Previous payroll details page" :disabled="detailsPage <= 1 || detailsLoading" @click="loadPayrollDetails(detailsPage - 1)">
                  <span class="material-symbols-outlined text-[16px]">chevron_left</span>
                </button>
                <span>Page {{ detailsPage }} / {{ detailsPageCount }}</span>
                <button class="flex h-7 w-7 items-center justify-center rounded bg-surface-container-low text-on-surface disabled:opacity-40" type="button" aria-label="Next payroll details page" :disabled="detailsPage >= detailsPageCount || detailsLoading" @click="loadPayrollDetails(detailsPage + 1)">
                  <span class="material-symbols-outlined text-[16px]">chevron_right</span>
                </button>
              </div>
            </footer>
          </section>
          <footer v-if="canManage" class="flex flex-col gap-space-sm border-t border-outline-variant/30 pt-space-md">
            <p class="text-body-sm text-on-surface-variant">
              Finalizing creates payroll details for {{ calculatedPeriodLabel }}.
            </p>
            <button
              class="inline-flex h-10 items-center justify-center gap-1.5 rounded-lg bg-primary-container px-space-md text-label-lg font-semibold text-on-primary transition-colors hover:bg-primary disabled:cursor-not-allowed disabled:opacity-60"
              type="button"
              :disabled="finalizing || payrollFinalized || !calculationEmployees.length"
              @click="finalizeCalculatedPayroll"
            >
              <span class="material-symbols-outlined text-[18px]">{{ payrollFinalized ? 'verified' : finalizing ? 'progress_activity' : 'lock' }}</span>
              {{ payrollFinalized ? 'Payroll Finalized' : finalizing ? 'Finalizing...' : 'Finalize Payroll' }}
            </button>
          </footer>
          </div>
        </aside>
      </div>
    </Teleport>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { toast } from '../composables/useToast.js'
import { calculateEmployeePayroll, createEmployeePayment } from '../api/employeePayroll.js'
import { finalizePayroll, getPayrollDetails, getPayrollStatistics } from '../api/payrollDetails.js'
import { getPaymentMethods } from '../api/paymentMethods.js'
import { csvFileName, downloadCsv } from '../utils/downloadCsv.js'
import PageHeader from '../components/ui/PageHeader.vue'
import { formatDateTime as formatConfiguredDateTime, nowDateParts, todayDateKey } from '../utils/dateTime.js'
import { formatCurrency as formatConfiguredCurrency } from '../utils/format.js'
import { useCurrentUser } from '../composables/useCurrentUser.js'
import { PERMISSIONS } from '../permissions.js'

const { hasPermission } = useCurrentUser()
const canView = computed(() => hasPermission(PERMISSIONS.PayrollView))
const canManage = computed(() => hasPermission(PERMISSIONS.PayrollManage))
const canExport = computed(() => hasPermission(PERMISSIONS.PayrollExport))
const canManagePayments = computed(() => hasPermission(PERMISSIONS.EmployeePaymentsManage))
const canViewPaymentMethods = computed(() => hasPermission(PERMISSIONS.PaymentMethodsView))

const employees = ref([
  { name: 'Marco Silva', code: 'EMP-0102', position: 'Master Technician', model: 'Flat Rate', ro: 4250, base: 0, bonus: 420, deductions: 80, net: 4590, status: 'Unpaid', bay: 'Bay #02 & #03', avatarClass: 'bg-primary-container text-on-primary' },
  { name: 'Elena Rostova', code: 'EMP-0104', position: 'Diag Specialist', model: 'Flat Rate', ro: 3800, base: 0, bonus: 350, deductions: 0, net: 4150, status: 'Paid', bay: 'Bay #01', avatarClass: 'bg-secondary-container text-on-secondary-fixed' },
  { name: 'Dave Miller Jr.', code: 'EMP-0101', position: 'Service Advisor', model: 'Monthly Salary', ro: 0, base: 4800, bonus: 600, deductions: 0, net: 5400, status: 'Paid', bay: 'Station #01', avatarClass: 'bg-surface-container-high text-on-surface' },
  { name: 'Tariq Haddad', code: 'EMP-0107', position: 'Brake & Alignment', model: 'Flat Rate', ro: 3420, base: 0, bonus: 180, deductions: 120, net: 3480, status: 'Unpaid', bay: 'Bay #04', avatarClass: 'bg-primary-container text-on-primary' },
  { name: 'Carlos Ortiz', code: 'EMP-0112', position: 'Transmission Tech', model: 'Flat Rate', ro: 4100, base: 0, bonus: 250, deductions: 0, net: 4350, status: 'Paid', bay: 'Bay #05', avatarClass: 'bg-secondary-container text-on-secondary-fixed' },
  { name: 'Sophie Martin', code: 'EMP-0118', position: 'Parts Specialist', model: 'Monthly Salary', ro: 0, base: 3600, bonus: 400, deductions: 0, net: 4000, status: 'Unpaid', bay: 'Parts Desk', avatarClass: 'bg-secondary-container text-on-secondary-fixed' },
  { name: 'Alex Chen', code: 'EMP-0120', position: 'EV & Hybrid Tech', model: 'Flat Rate', ro: 4120, base: 0, bonus: 310, deductions: 0, net: 4430, status: 'Unpaid', bay: 'Bay #07', avatarClass: 'bg-primary-fixed text-on-primary-fixed-variant' },
])

const selectedEmployee = ref(employees.value[0])
const paymentMethods = ref([])
const paymentMethodsLoading = ref(false)
const paymentMethodsError = ref('')
const selectedPaymentMethodId = ref(null)
const paymentNotes = ref('')
const submitting = ref(false)
const slipOpen = ref(false)
const slipData = ref(null)
const calculateModalOpen = ref(false)
const calculating = ref(false)
const calculateError = ref('')
const calculationResult = ref(null)
const finalizing = ref(false)
const finalizeError = ref('')
const payrollFinalized = ref(false)
const payrollStatistics = ref(null)
const statisticsLoading = ref(false)
const statisticsError = ref('')
const payrollTableLoading = ref(false)
const payrollTableError = ref('')
const payrollTableRows = ref([])
const payrollTableTotalCount = ref(0)
const payrollTablePage = ref(1)
const payrollTablePageSize = ref(10)
const payrollTableStatus = ref('All')
const payrollTableSearch = ref('')
const detailsLoading = ref(false)
const detailsError = ref('')
const detailsSearch = ref('')
const detailsStatus = ref(1)
const detailsPage = ref(1)
const detailsPageSize = ref(10)
const detailsTotalCount = ref(0)
const payrollDetailRows = ref([])
let detailsSearchTimer
let payrollTableSearchTimer
let detailsRequestId = 0
let payrollTableRequestId = 0
let statisticsRequestId = 0
const now = nowDateParts()
const selectedMonth = ref(now.month)
const selectedYear = ref(now.year)
const pagePeriodMonth = ref(now.month)
const pagePeriodYear = ref(now.year)
const pageMonthDraft = ref(now.month)
const pageYearDraft = ref(now.year)
const periodModalOpen = ref(false)
const calculatedMonth = ref(null)
const calculatedYear = ref(null)
const calculatedPeriodLabel = ref('')
const months = [
  { value: 1, label: 'January' }, { value: 2, label: 'February' },
  { value: 3, label: 'March' }, { value: 4, label: 'April' },
  { value: 5, label: 'May' }, { value: 6, label: 'June' },
  { value: 7, label: 'July' }, { value: 8, label: 'August' },
  { value: 9, label: 'September' }, { value: 10, label: 'October' },
  { value: 11, label: 'November' }, { value: 12, label: 'December' },
]
const yearOptions = Array.from({ length: 11 }, (_, index) => now.year - 5 + index)
const pagePeriodLabel = computed(() => `${months.find((month) => month.value === pagePeriodMonth.value)?.label ?? ''} ${pagePeriodYear.value}`)
const payrollTablePageCount = computed(() => Math.max(1, Math.ceil(payrollTableTotalCount.value / payrollTablePageSize.value)))
const detailStatuses = [
  { label: 'Unpaid', value: 1 },
  { label: 'Paid', value: 2 },
]
const payrollTableTabs = computed(() => {
  const statistics = payrollStatistics.value
  const countLabel = (value) => statisticsLoading.value
    ? '…'
    : statistics
      ? new Intl.NumberFormat('en-US').format(value)
      : '—'
  const total = Number(statistics?.activePersonnel ?? statistics?.ActivePersonnel ?? 0)
  const paid = Number(statistics?.paidCount ?? statistics?.PaidCount ?? 0)
  const unpaid = Math.max(total - paid, 0)
  return [
    { label: `All (${countLabel(total)})`, value: 'All' },
    { label: `Unpaid (${countLabel(unpaid)})`, value: 1 },
    { label: `Paid (${countLabel(paid)})`, value: 2 },
  ]
})
const summaryCards = computed(() => {
  const statistics = payrollStatistics.value
  const value = (camelCase, pascalCase, format = 'number') => {
    if (statisticsLoading.value) return '…'
    if (!statistics) return '—'
    const raw = statistics[camelCase] ?? statistics[pascalCase] ?? 0
    return format === 'money' ? money(raw) : new Intl.NumberFormat('en-US').format(Number(raw))
  }
  return [
    { label: 'Active Personnel', value: value('activePersonnel', 'ActivePersonnel'), icon: 'badge', iconClass: 'bg-surface-container-low text-primary', caption: 'Employees included in this run' },
    { label: 'Total Net Payroll', value: value('totalNetPayroll', 'TotalNetPayroll', 'money'), icon: 'payments', iconClass: 'bg-surface-container-low text-primary-container', caption: 'Net amount for this run' },
    { label: 'Paid', value: value('paidCount', 'PaidCount'), icon: 'check_circle', iconClass: 'bg-tertiary-fixed text-tertiary', caption: 'Employees already paid' },
    { label: 'Remaining', value: value('remaining', 'Remaining', 'money'), icon: 'pending_actions', iconClass: 'bg-error-container text-error', caption: 'Amount still to pay' },
  ]
})
const calculationEmployees = computed(() => {
  if (!calculationResult.value) return []
  return calculationResult.value.employees ?? calculationResult.value.Employees ?? []
})
const detailsPageCount = computed(() => Math.max(1, Math.ceil(detailsTotalCount.value / detailsPageSize.value)))

watch(detailsSearch, () => {
  clearTimeout(detailsSearchTimer)
  detailsSearchTimer = setTimeout(() => loadPayrollDetails(1), 300)
})
watch(payrollTableSearch, () => {
  clearTimeout(payrollTableSearchTimer)
  payrollTableSearchTimer = setTimeout(() => loadPagePayrollDetails(1), 300)
})

onMounted(() => {
  if (!canView.value) return
  loadPagePayrollDetails(1)
  loadPayrollStatistics()
  if (canManagePayments.value && canViewPaymentMethods.value) loadPaymentMethods()
})

onBeforeUnmount(() => {
  clearTimeout(detailsSearchTimer)
  clearTimeout(payrollTableSearchTimer)
})

function initials(name) {
  return name.split(/\s+/).map((part) => part[0]).join('').slice(0, 2).toUpperCase()
}
function money(value) {
  return formatConfiguredCurrency(Number(value || 0))
}
function openCalculateModal() {
  if (!canManage.value) return
  selectedMonth.value = pagePeriodMonth.value
  selectedYear.value = pagePeriodYear.value
  calculateError.value = ''
  calculateModalOpen.value = true
}
function openPeriodModal() {
  pageMonthDraft.value = pagePeriodMonth.value
  pageYearDraft.value = pagePeriodYear.value
  periodModalOpen.value = true
}
function applyPagePeriod() {
  pagePeriodMonth.value = pageMonthDraft.value
  pagePeriodYear.value = pageYearDraft.value
  periodModalOpen.value = false
  loadPagePayrollDetails(1)
  loadPayrollStatistics()
}
function closeCalculateModal() {
  if (calculating.value) return
  calculateModalOpen.value = false
}
function compensationLabel(value) {
  const numeric = Number(value)
  if (numeric === 1 || value === 'Hourly') return 'Hourly'
  if (numeric === 2 || value === 'FlatRate') return 'Flat Rate'
  if (numeric === 3 || value === 'MonthlySalary') return 'Monthly Salary'
  return 'Not configured'
}
function payrollPeriodStartKey(year, month) {
  return `${year}-${String(month).padStart(2, '0')}-01`
}
function payrollPeriodEndKey(year, month) {
  const lastDay = new Date(Date.UTC(year, month, 0)).getUTCDate()
  return `${year}-${String(month).padStart(2, '0')}-${String(lastDay).padStart(2, '0')}`
}
async function calculatePayroll() {
  if (!canManage.value) {
    calculateError.value = 'You do not have permission to calculate payroll.'
    return
  }
  calculateError.value = ''
  const periodStart = payrollPeriodStartKey(selectedYear.value, selectedMonth.value)
  const periodEnd = payrollPeriodEndKey(selectedYear.value, selectedMonth.value)
  if (todayDateKey() <= periodEnd) {
    const monthLabel = months.find((month) => month.value === selectedMonth.value)?.label ?? ''
    calculateError.value = `Payroll for ${monthLabel} ${selectedYear.value} cannot be created yet. The period ends on ${periodEnd} and can only be created after that date.`
    return
  }
  calculating.value = true
  try {
    const response = await calculateEmployeePayroll(periodStart)
    calculationResult.value = response
    calculatedMonth.value = selectedMonth.value
    calculatedYear.value = selectedYear.value
    pagePeriodMonth.value = selectedMonth.value
    pagePeriodYear.value = selectedYear.value
    payrollFinalized.value = false
    finalizeError.value = ''
    detailsError.value = ''
    payrollDetailRows.value = []
    detailsTotalCount.value = 0
    calculatedPeriodLabel.value = `${months.find((month) => month.value === selectedMonth.value)?.label ?? ''} ${selectedYear.value}`
    calculateModalOpen.value = false
    toast.success(`Payroll calculated for ${calculatedPeriodLabel.value}.`)
    loadPagePayrollDetails(1)
    loadPayrollStatistics()
  } catch (error) {
    const responseData = error?.response?.data
    const validationErrors = responseData?.errors
      ? Object.values(responseData.errors).flat().join(' ')
      : ''
    const message = responseData?.message
      || responseData?.Message
      || responseData?.title
      || validationErrors
      || error?.message
      || 'Unable to calculate employee payroll.'
    calculateError.value = message
  } finally {
    calculating.value = false
  }
}
async function finalizeCalculatedPayroll() {
  if (!canManage.value || finalizing.value || payrollFinalized.value || !calculationEmployees.value.length) return
  finalizing.value = true
  finalizeError.value = ''
  try {
    const periodStart = `${calculatedYear.value}-${String(calculatedMonth.value).padStart(2, '0')}-01`
    await finalizePayroll(periodStart)
    payrollFinalized.value = true
    toast.success(`Payroll finalized for ${calculatedPeriodLabel.value}.`)
    detailsStatus.value = 1
    detailsSearch.value = ''
    await Promise.all([loadPayrollDetails(1, 1), loadPagePayrollDetails(1), loadPayrollStatistics()])
  } catch (error) {
    const responseData = error?.response?.data
    const validationErrors = responseData?.errors
      ? Object.values(responseData.errors).flat().join(' ')
      : ''
    const message = responseData?.message
      || responseData?.Message
      || responseData?.title
      || validationErrors
      || error?.message
      || 'Unable to finalize payroll.'
    finalizeError.value = message
  } finally {
    finalizing.value = false
  }
}
function payrollApiMessage(error) {
  const responseData = error?.response?.data
  return responseData?.message
    || responseData?.Message
    || responseData?.title
    || error?.message
    || 'Unable to load payroll details.'
}
async function loadPayrollStatistics() {
  if (!canView.value) {
    statisticsLoading.value = false
    return
  }
  const requestId = ++statisticsRequestId
  statisticsLoading.value = true
  statisticsError.value = ''
  try {
    const response = await getPayrollStatistics(
      `${pagePeriodYear.value}-${String(pagePeriodMonth.value).padStart(2, '0')}-01`,
    )
    if (requestId !== statisticsRequestId) return
    if (!response || typeof response !== 'object' || Array.isArray(response)) {
      throw new Error('The server returned an invalid payroll statistics response.')
    }
    payrollStatistics.value = response
  } catch (error) {
    if (requestId !== statisticsRequestId) return
    payrollStatistics.value = null
    statisticsError.value = payrollApiMessage(error)
  } finally {
    if (requestId === statisticsRequestId) statisticsLoading.value = false
  }
}
function isNoPayrollDetailsError(error) {
  const message = String(error?.response?.data?.message ?? error?.response?.data?.Message ?? '')
  return error?.response?.status === 404
    || (error?.response?.status === 400 && message.toLowerCase().includes('no employee earnings'))
}
function payrollDetailsFrom(response) {
  const records = response?.details ?? response?.Details
  if (!Array.isArray(records)) throw new Error('The server returned an invalid payroll details response.')
  return records
}
function normalizePayrollDetail(record) {
  const employeeId = record?.employeeId ?? record?.EmployeeId
  const compensationType = record?.compensationType ?? record?.CompensationType
  const id = Number(employeeId)
  return {
    payrollDetailId: Number(record?.payrollDetailId ?? record?.PayrollDetailId ?? record?.id ?? record?.Id ?? record?.detailId ?? record?.DetailId ?? 0),
    employeeId: id,
    code: `EMP-${String(id).padStart(4, '0')}`,
    name: record?.fullName ?? record?.FullName ?? 'Unknown employee',
    position: 'Payroll record',
    model: compensationLabel(compensationType),
    ro: Number(record?.repairEarnings ?? record?.RepairEarnings ?? 0),
    base: Number(record?.monthlySalary ?? record?.MonthlySalary ?? 0),
    bonus: Number(record?.bonus ?? record?.Bonus ?? 0),
    deductions: Number(record?.deductions ?? record?.Deductions ?? 0),
    net: Number(record?.netTotal ?? record?.NetTotal ?? 0),
    status: Number(record?.status ?? record?.Status) === 2 ? 'Paid' : 'Unpaid',
    avatarClass: 'bg-primary-fixed text-on-primary-fixed-variant',
  }
}
async function loadPagePayrollDetails(page = 1, status = payrollTableStatus.value) {
  if (!canView.value) {
    payrollTableLoading.value = false
    return
  }
  const requestId = ++payrollTableRequestId
  payrollTablePage.value = page
  payrollTableStatus.value = status
  payrollTableLoading.value = true
  payrollTableError.value = ''
  const query = {
    periodStart: `${pagePeriodYear.value}-${String(pagePeriodMonth.value).padStart(2, '0')}-01`,
    searchTerm: payrollTableSearch.value,
  }

  try {
    const response = await getPayrollDetails({
      ...query,
      status: status === 'All' ? undefined : status,
      page,
      pageSize: payrollTablePageSize.value,
    })
    if (requestId !== payrollTableRequestId) return
    const records = payrollDetailsFrom(response)
    payrollTableRows.value = records.map(normalizePayrollDetail)
    payrollTableTotalCount.value = Number(response?.totalCount ?? response?.TotalCount ?? records.length)
    const selectedId = selectedEmployee.value?.payrollDetailId
    const refreshedSelection = payrollTableRows.value.find((row) => row.payrollDetailId === selectedId)
      || payrollTableRows.value[0]
      || null
    selectedEmployee.value = refreshedSelection || {
      payrollDetailId: 0,
      employeeId: 0,
      name: 'No employee',
      code: '',
      position: '',
      net: 0,
      status: 'Unpaid',
      avatarClass: 'bg-surface-container-high text-on-surface',
    }
    if (payrollTablePage.value > payrollTablePageCount.value) {
      await loadPagePayrollDetails(payrollTablePageCount.value, status)
    }
  } catch (error) {
    if (requestId !== payrollTableRequestId) return
    if (isNoPayrollDetailsError(error)) {
      payrollTableRows.value = []
      payrollTableTotalCount.value = 0
      return
    }
    payrollTableRows.value = []
    payrollTableTotalCount.value = 0
    payrollTableError.value = payrollApiMessage(error)
  } finally {
    if (requestId === payrollTableRequestId) payrollTableLoading.value = false
  }
}
async function loadPayrollDetails(page = 1, status = detailsStatus.value) {
  if (!canView.value) {
    detailsLoading.value = false
    return
  }
  if (!calculatedYear.value || !calculatedMonth.value) return
  const requestId = ++detailsRequestId
  detailsPage.value = page
  detailsStatus.value = status
  detailsLoading.value = true
  detailsError.value = ''
  try {
    const response = await getPayrollDetails({
      periodStart: `${calculatedYear.value}-${String(calculatedMonth.value).padStart(2, '0')}-01`,
      status,
      searchTerm: detailsSearch.value,
      page,
      pageSize: detailsPageSize.value,
    })
    if (requestId !== detailsRequestId) return
    payrollDetailRows.value = response?.details ?? response?.Details ?? []
    detailsTotalCount.value = Number(response?.totalCount ?? response?.TotalCount ?? payrollDetailRows.value.length)
    if (detailsPage.value > detailsPageCount.value) {
      await loadPayrollDetails(detailsPageCount.value, status)
    }
  } catch (error) {
    if (requestId !== detailsRequestId) return
    if (isNoPayrollDetailsError(error)) {
      payrollDetailRows.value = []
      detailsTotalCount.value = 0
      return
    }
    const responseData = error?.response?.data
    detailsError.value = responseData?.message
      || responseData?.Message
      || responseData?.title
      || error?.message
      || 'Unable to load payroll details.'
  } finally {
    if (requestId === detailsRequestId) detailsLoading.value = false
  }
}
function selectEmployee(employee) {
  if (!employee) return
  selectedEmployee.value = employee
}
async function loadPaymentMethods() {
  if (!canViewPaymentMethods.value || !canManagePayments.value) {
    paymentMethods.value = []
    selectedPaymentMethodId.value = null
    paymentMethodsLoading.value = false
    paymentMethodsError.value = ''
    return
  }
  paymentMethodsLoading.value = true
  paymentMethodsError.value = ''
  try {
    const response = await getPaymentMethods({ isActive: true })
    if (!Array.isArray(response)) throw new Error('Invalid payment methods response.')
    paymentMethods.value = response.map((record) => {
      const id = Number(record?.id ?? record?.Id)
      const name = String(record?.name ?? record?.Name ?? '').trim()
      return Number.isInteger(id) && id > 0 && name ? { id, name } : null
    }).filter(Boolean)
    if (!paymentMethods.value.some((method) => method.id === selectedPaymentMethodId.value)) {
      selectedPaymentMethodId.value = paymentMethods.value[0]?.id ?? null
    }
  } catch (error) {
    paymentMethods.value = []
    selectedPaymentMethodId.value = null
    paymentMethodsError.value = error?.response?.data?.message
      || error?.response?.data?.Message
      || error?.message
      || 'Unable to load payment methods.'
  } finally {
    paymentMethodsLoading.value = false
  }
}
async function confirmPayment() {
  if (!canManagePayments.value || !canViewPaymentMethods.value) {
    toast.error('You do not have permission to record employee payments.')
    return
  }
  if (!selectedEmployee.value || selectedEmployee.value.status === 'Paid' || submitting.value) return
  if (!selectedEmployee.value.payrollDetailId) {
    toast.error('Select a payroll record before confirming payment.')
    return
  }
  const selectedMethod = paymentMethods.value.find((method) => method.id === selectedPaymentMethodId.value)
  if (!selectedMethod) {
    toast.error('Select an active payment method before confirming payment.')
    return
  }
  submitting.value = true
  try {
    const response = await createEmployeePayment({
      payrollDetailId: selectedEmployee.value.payrollDetailId,
      employeeId: selectedEmployee.value.employeeId,
      paymentMethodId: selectedMethod.id,
      notes: paymentNotes.value?.trim() || null,
    })
    slipData.value = {
      slipNo: `PAY-${selectedEmployee.value.payrollDetailId}-${Date.now().toString().slice(-6)}`,
      paidAt: new Date().toISOString(),
      period: pagePeriodLabel.value,
      employeeName: selectedEmployee.value.name,
      employeeCode: selectedEmployee.value.code,
      position: selectedEmployee.value.position,
      compensationModel: selectedEmployee.value.model,
      repairEarnings: selectedEmployee.value.ro,
      baseSalary: selectedEmployee.value.base,
      bonus: selectedEmployee.value.bonus,
      deductions: selectedEmployee.value.deductions,
      netTotal: selectedEmployee.value.net,
      paymentMethod: selectedMethod.name,
      notes: paymentNotes.value?.trim() || '',
      status: 'Paid',
    }
    slipOpen.value = true
    toast.success(response?.Message || response?.message || `${selectedEmployee.value.name} was paid ${money(selectedEmployee.value.net)} via ${selectedMethod.name}.`)
    paymentNotes.value = ''
    await Promise.all([loadPagePayrollDetails(payrollTablePage.value), loadPayrollStatistics()])
  } catch (error) {
    const responseData = error?.response?.data
    toast.error(responseData?.Message || responseData?.message || responseData?.title || error?.message || 'Unable to create employee payment.')
  } finally {
    submitting.value = false
  }
}

function openSlipForEmployee(employee) {
  if (!employee) return
  slipData.value = {
    slipNo: employee.payrollDetailId ? `PAY-${employee.payrollDetailId}` : 'PAY-SLIP',
    paidAt: new Date().toISOString(),
    period: pagePeriodLabel.value,
    employeeName: employee.name,
    employeeCode: employee.code,
    position: employee.position,
    compensationModel: employee.model,
    repairEarnings: employee.ro,
    baseSalary: employee.base,
    bonus: employee.bonus,
    deductions: employee.deductions,
    netTotal: employee.net,
    paymentMethod: '—',
    notes: '',
    status: employee.status || 'Paid',
  }
  slipOpen.value = true
}

function closeSlip() {
  slipOpen.value = false
}

function printSlip() {
  if (!slipData.value) return
  const s = slipData.value
  const printWindow = window.open('', '_blank', 'width=900,height=900')
  if (!printWindow) {
    toast.error('Please allow popups to print the slip.')
    return
  }
  const esc = (v) => String(v ?? '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;')
  const moneyText = (v) => formatConfiguredCurrency(Number(v || 0))
  const paidAt = s.paidAt ? formatConfiguredDateTime(s.paidAt) : '—'
  const title = `Payroll-Slip-${s.slipNo || 'employee'}`
  const notesRow = s.notes ? `<div style="margin-top:6px;font-size:12px;color:#555;"><strong style="color:#222;">Notes:</strong> ${esc(s.notes)}</div>` : ''

  printWindow.document.open()
  printWindow.document.write(`<!DOCTYPE html>
<html>
<head>
  <meta charset="utf-8" />
  <title>${esc(title)}</title>
  <style>
    @page { margin: 12mm; }
    * { box-sizing: border-box; }
    html, body { margin: 0; padding: 0; background: #fff; color: #1a1a1a; font-family: Arial, Helvetica, sans-serif; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
    body { padding: 24px; }
    .slip { max-width: 800px; margin: 0 auto; border: 1px solid #d7dbe2; border-radius: 12px; padding: 28px; }
    .top { display: flex; justify-content: space-between; gap: 24px; border-bottom: 1px solid #e3e6eb; padding-bottom: 18px; }
    .brand { display: flex; gap: 12px; align-items: flex-start; }
    .logo { width: 44px; height: 44px; border-radius: 10px; background: #1f4b99; color: #fff; display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: 18px; }
    .eyebrow { font-size: 11px; font-weight: 700; letter-spacing: .18em; text-transform: uppercase; color: #1f4b99; }
    .company { font-size: 24px; font-weight: 700; margin-top: 4px; color: #162033; }
    .subtitle { font-size: 13px; color: #5f6b7c; margin-top: 4px; }
    .meta { text-align: right; font-size: 13px; color: #5f6b7c; }
    .meta .slipno { font-size: 20px; font-weight: 700; color: #162033; margin-bottom: 6px; }
    .badge { display: inline-block; margin-top: 10px; padding: 4px 10px; border-radius: 999px; background: #e7f6ec; color: #1f7a45; font-size: 11px; font-weight: 700; }
    .cards { display: grid; grid-template-columns: 1fr 1fr; gap: 16px; margin-top: 18px; }
    .card { background: #f6f8fb; border-radius: 10px; padding: 16px; }
    .label { font-size: 11px; font-weight: 700; letter-spacing: .08em; text-transform: uppercase; color: #6a7688; margin-bottom: 8px; }
    .name { font-size: 16px; font-weight: 700; color: #162033; margin-bottom: 4px; }
    .line { font-size: 13px; color: #5f6b7c; margin-top: 4px; }
    .line strong { color: #222; }
    table { width: 100%; border-collapse: collapse; margin-top: 18px; border: 1px solid #e3e6eb; border-radius: 10px; overflow: hidden; }
    th, td { padding: 12px 14px; font-size: 13px; border-bottom: 1px solid #eaedf1; }
    th { background: #f6f8fb; text-align: left; font-size: 11px; letter-spacing: .08em; text-transform: uppercase; color: #6a7688; }
    td.amount { text-align: right; font-family: Consolas, monospace; color: #222; }
    td.amount.neg { color: #c0392b; }
    tr:last-child td { border-bottom: none; }
    .total { margin-top: 18px; margin-left: auto; max-width: 280px; border-top: 1px solid #e3e6eb; padding-top: 12px; display: flex; justify-content: space-between; align-items: baseline; gap: 16px; }
    .total .tlabel { font-size: 14px; font-weight: 700; color: #162033; }
    .total .tvalue { font-size: 22px; font-weight: 700; color: #1f4b99; font-family: Consolas, monospace; }
    .footer { margin-top: 32px; padding-top: 16px; border-top: 1px solid #e3e6eb; display: flex; justify-content: space-between; gap: 24px; align-items: flex-end; }
    .footnote { font-size: 11px; color: #6a7688; max-width: 360px; line-height: 1.5; }
    .sign { text-align: center; min-width: 180px; }
    .signline { height: 36px; border-bottom: 1px solid #b9c3d1; margin-bottom: 6px; }
    .signlabel { font-size: 11px; color: #6a7688; }
    @media print { body { padding: 0; } .slip { border: none; border-radius: 0; padding: 0; max-width: 100%; } }
  </style>
</head>
<body>
  <div class="slip">
    <div class="top">
      <div class="brand">
        <div class="logo">M</div>
        <div>
          <div class="eyebrow">Workshop</div>
          <div class="company">Motora</div>
          <div class="subtitle">Employee Payroll Payment Slip</div>
        </div>
      </div>
      <div class="meta">
        <div class="slipno">${esc(s.slipNo || 'PAY-SLIP')}</div>
        <div>Period: ${esc(s.period || '—')}</div>
        <div>Date: ${esc(paidAt)}</div>
        <span class="badge">${esc(s.status || 'Paid')}</span>
      </div>
    </div>

    <div class="cards">
      <div class="card">
        <div class="label">Employee</div>
        <div class="name">${esc(s.employeeName || '—')}</div>
        <div class="line">${esc(s.employeeCode || '—')} · ${esc(s.position || '—')}</div>
        <div class="line">Model: ${esc(s.compensationModel || '—')}</div>
      </div>
      <div class="card">
        <div class="label">Payment</div>
        <div class="line"><strong>Method:</strong> ${esc(s.paymentMethod || '—')}</div>
        <div class="line"><strong>Period:</strong> ${esc(s.period || '—')}</div>
        ${notesRow}
      </div>
    </div>

    <table>
      <thead><tr><th>Description</th><th style="text-align:right;">Amount</th></tr></thead>
      <tbody>
        <tr><td>Repair Order Earnings</td><td class="amount">${moneyText(s.repairEarnings)}</td></tr>
        <tr><td>Base Salary</td><td class="amount">${moneyText(s.baseSalary)}</td></tr>
        <tr><td>Bonus / Hours</td><td class="amount">${moneyText(s.bonus)}</td></tr>
        <tr><td>Deductions</td><td class="amount neg">-${moneyText(s.deductions)}</td></tr>
      </tbody>
    </table>

    <div class="total">
      <span class="tlabel">Net Total Paid</span>
      <span class="tvalue">${moneyText(s.netTotal)}</span>
    </div>

    <div class="footer">
      <div class="footnote">This slip confirms the payroll payment record for the selected employee and period.</div>
      <div class="sign"><div class="signline"></div><div class="signlabel">Authorized Signature</div></div>
    </div>
  </div>
</body>
</html>`)
  printWindow.document.close()
  printWindow.focus()
  setTimeout(() => {
    printWindow.print()
  }, 250)
}
async function exportCsv() {
  if (!canExport.value) return
  const periodStart = `${pagePeriodYear.value}-${String(pagePeriodMonth.value).padStart(2, '0')}-01`
  try {
    await downloadCsv('/payroll-details/export/csv', csvFileName('payroll-details'), { periodStart })
    toast.success('Payroll CSV exported.')
  } catch (error) {
    toast.error(error?.response?.data?.message || error?.message || 'Unable to export payroll.')
  }
}
</script>
