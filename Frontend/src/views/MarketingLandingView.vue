<template>
  <div id="marketing-root" class="ml grained">
    <a class="skip-link" href="#main">Skip to content</a>
    <MarketingHeader @get-motora="openGetMotoraModal" />

    <div class="beta-announcement" role="status">
      <span class="material-symbols-outlined" aria-hidden="true">science</span>
      <p><strong>Motora software is currently in beta.</strong> Payment for purchasing a license is not ready yet.</p>
    </div>

    <main id="main">
      <!-- Banner hero: the action beside the product screen. -->
      <section id="hero" class="hero" aria-labelledby="hero-title">
        <div class="container hero-grid">
          <div class="hero-copy">
            <h1 id="hero-title">Run every repair from check-in to payment.</h1>
            <p class="lead">Vehicles, parts, people and invoices, connected to the work.</p>
            <div class="actions">
              <RouterLink class="btn btn-primary" to="/login">Try Demo</RouterLink>
              <button class="btn" type="button" @click="scrollToSection('product')">See how it works</button>
            </div>
          </div>

          <figure class="hero-screen" data-slot="hero" data-kind="product" data-alt="The Motora dashboard shown in the hero">
            <img
              class="zoomable"
              :src="dashboardPreview"
              alt="Motora dashboard with repair operations, financial totals and inventory, using demonstration data"
              width="1440"
              height="1000"
              fetchpriority="high"
              role="button"
              tabindex="0"
              aria-label="Enlarge the Motora dashboard screenshot"
              @click="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
              @keydown.enter.prevent="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
              @keydown.space.prevent="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
            />
          </figure>
        </div>
        <div class="container">
          <p class="hero-caption">Dashboard, with demonstration data.</p>
        </div>
      </section>

      <!-- Named moments in real screens. -->
      <section id="screenshots" class="section" aria-labelledby="screenshots-title">
        <span id="showcase" class="visually-hidden"></span>
        <div class="container">
          <h2 id="screenshots-title">Open a repair order.</h2>
          <div class="choice-set" role="group" aria-label="Choose a Motora screen">
            <button
              v-for="screen in screens"
              :key="screen.id"
              type="button"
              :aria-pressed="activeScreenshotId === screen.id"
              :class="activeScreenshotId === screen.id ? 'is-active' : ''"
              @click="activeScreenshotId = screen.id"
            >{{ screen.label }}</button>
          </div>
          <figure class="screen-frame" data-slot="screen" data-kind="product" :data-alt="activeScreenshot.alt">
            <img
              :key="activeScreenshot.id"
              class="zoomable"
              :src="activeScreenshot.src"
              :alt="activeScreenshot.alt"
              :width="activeScreenshot.width"
              :height="activeScreenshot.height"
              loading="lazy"
              role="button"
              tabindex="0"
              :aria-label="`Enlarge ${activeScreenshot.label} screenshot`"
              @click="openLightbox(activeScreenshot.src, activeScreenshot.caption, activeScreenshot.alt)"
              @keydown.enter.prevent="openLightbox(activeScreenshot.src, activeScreenshot.caption, activeScreenshot.alt)"
              @keydown.space.prevent="openLightbox(activeScreenshot.src, activeScreenshot.caption, activeScreenshot.alt)"
            />
          </figure>
          <p class="screen-caption">{{ activeScreenshot.caption }}</p>
        </div>
      </section>

      <!-- The repair sequence as tinted trays. -->
      <section id="workflow" class="section section-well" aria-labelledby="workflow-title">
        <span id="how-it-works" class="visually-hidden"></span>
        <span id="product" class="visually-hidden"></span>
        <div class="container">
          <h2 id="workflow-title">From arrival to paid invoice.</h2>
          <ol class="tray-sequence">
            <li v-for="(stage, index) in workflow" :key="stage.title" :class="`tray-${index + 1}`">
              <span class="tray-figure">{{ String(index + 1).padStart(2, '0') }}</span>
              <div class="tray-copy">
                <h3>{{ stage.title }}</h3>
                <p>{{ stage.detail }}</p>
              </div>
              <span class="tray-meta">{{ stage.meta }}</span>
            </li>
          </ol>
          <p class="sequence-note">Stage names follow the repair workflow in Motora.</p>
        </div>
      </section>

      <!-- Before and after, in two trays. -->
      <section id="features" class="section" aria-labelledby="features-title">
        <span id="benefits" class="visually-hidden"></span>
        <div class="container compare-trays">
          <div class="tray tray-2">
            <h2 id="features-title">Repair orders apart from the vehicle.</h2>
            <p>Repair orders apart from the vehicle record. Stock checked at the shelf. Payroll handled after the shift.</p>
          </div>
          <div class="tray tray-4">
            <h3>Motora keeps the records with the work.</h3>
            <p>Repair orders, inspections, parts and payments stay connected to the customer and vehicle they belong to.</p>
          </div>
        </div>
      </section>

      <!-- Bento: the workshop's record sets. -->
      <section class="section section-well" aria-labelledby="capabilities-title">
        <div class="container">
          <h2 id="capabilities-title">Appointments to payroll, in one place.</h2>
          <figure class="section-shot" data-slot="appointments" data-kind="product" data-alt="The Motora appointments page inside the capabilities section">
            <img
              class="zoomable"
              src="/documentation/screenshots/appointments-list.png"
              alt="Motora appointments page with customer and vehicle details blurred"
              width="1296"
              height="886"
              loading="lazy"
              role="button"
              tabindex="0"
              aria-label="Enlarge the Motora appointments screenshot"
              @click="openLightbox('/documentation/screenshots/appointments-list.png', 'Book and track workshop appointments. Customer and vehicle details are blurred.', 'Motora appointments page with customer and vehicle details blurred')"
              @keydown.enter.prevent="openLightbox('/documentation/screenshots/appointments-list.png', 'Book and track workshop appointments. Customer and vehicle details are blurred.', 'Motora appointments page with customer and vehicle details blurred')"
              @keydown.space.prevent="openLightbox('/documentation/screenshots/appointments-list.png', 'Book and track workshop appointments. Customer and vehicle details are blurred.', 'Motora appointments page with customer and vehicle details blurred')"
            />
          </figure>
          <p class="section-shot-caption">Appointments, with customer and vehicle details blurred.</p>
          <div class="bento">
            <div class="bento-lead tray tray-1" data-slot="bento" data-kind="product" data-alt="The Motora dashboard inside the capabilities section">
              <img
                class="zoomable"
                :src="dashboardPreview"
                alt="Motora dashboard with demonstration data"
                width="1440"
                height="1000"
                loading="lazy"
                role="button"
                tabindex="0"
                aria-label="Enlarge the Motora dashboard screenshot"
                @click="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
                @keydown.enter.prevent="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
                @keydown.space.prevent="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
              />
              <div class="bento-copy" data-keep>
                <h3>One board for every repair</h3>
                <p>Customers, vehicles, appointments and work stay together from check-in to payment.</p>
              </div>
            </div>
            <div v-for="(item, index) in bentoTiles" :key="item.title" class="tray" :class="`tray-${index + 2}`">
              <h3>{{ item.title }}</h3>
              <p>{{ item.detail }}</p>
            </div>
          </div>
        </div>
      </section>

      <!-- High-level comparison with named repair shop software products. -->
      <section id="why-motora" class="section" aria-labelledby="why-motora-title">
        <div class="container">
          <div class="why-head">
            <div>
              <p class="why-eyebrow">THE MOTORA ADVANTAGE</p>
              <h2 id="why-motora-title">Everything Your Workshop Needs, in One Place.</h2>
            </div>
            <p class="why-intro">Manage your workshop operations, inventory, repairs, employees, and finances through one connected platform.</p>
          </div>

          <div
            class="compare-scroll"
            role="region"
            aria-label="Motora comparison with named automotive repair shop software products"
            tabindex="0"
          >
            <table class="compare-table" aria-describedby="compare-note">
              <caption class="visually-hidden">
                High-level, non-exhaustive comparison of Motora against named automotive repair shop software products by capability. Availability may vary by subscription plan, region, and product version.
              </caption>
              <thead>
                <tr>
                  <th scope="col">Feature</th>
                  <th
                    v-for="column in comparisonColumns"
                    :key="column.key"
                    scope="col"
                    :class="{ 'is-motora': column.key === 'motora' }"
                  >
                    {{ column.label }}
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="row in comparisonRows" :key="row.feature">
                  <th scope="row">{{ row.feature }}</th>
                  <td
                    v-for="column in comparisonColumns"
                    :key="column.key"
                    :class="[
                      { 'is-motora': column.key === 'motora' },
                      `compare-cell-${comparisonTone(row[column.key])}`,
                    ]"
                  >
                    <span class="compare-state" :class="`is-${comparisonTone(row[column.key])}`">
                      <span
                        v-if="row[column.key].state === 'Yes'"
                        class="material-symbols-outlined"
                        aria-hidden="true"
                      >check</span>
                      <span>{{ row[column.key].state }}</span>
                    </span>
                    <span v-if="row[column.key].detail" class="compare-detail">{{ row[column.key].detail }}</span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
          <p id="compare-note" class="compare-note">Feature availability may vary by subscription plan, region, and product version. Information is based on publicly available product information.</p>

          <div class="why-close">
            <p>Built around the real workflows of automotive repair workshops — not adapted from a generic business system.</p>
            <RouterLink class="btn btn-primary" to="/login">Explore Motora</RouterLink>
          </div>
        </div>
      </section>

      <!-- One-time license pricing. -->
      <section id="pricing" class="section pricing-section" aria-labelledby="pricing-title">
        <div class="container">
          <div class="pricing-head">
            <h2 id="pricing-title">Buy Motora once. Host it yourself.</h2>
            <p>One license for one workshop, with no monthly software subscription.</p>
          </div>

          <div class="pricing-grid">
            <article class="price-card-primary">
              <p class="price-tag">Founding customer offer</p>
              <p class="price-value"><del class="price-was">$199</del><span class="price-amount">$0</span><span class="price-term">during beta</span></p>
              <p class="price-intro">Free while Motora is in beta.</p>
              <p class="card-note">Both licenses include the complete system listed below.</p>
              <button class="btn btn-primary price-cta" type="button" aria-haspopup="dialog" @click="openGetMotoraModal">
                Get Motora — $0 During Beta
              </button>
            </article>

            <aside class="price-side">
              <div class="standard-price">
                <p class="price-tag">Standard price</p>
                <p class="standard-value"><del class="price-was">$399</del> <strong>$0</strong> during beta</p>
                <p>Free while Motora is in beta.</p>
              </div>
            </aside>
          </div>

          <div class="included">
            <h3>Included with both licenses</h3>
            <ul class="include-list">
              <li v-for="item in includedItems" :key="item">
                <span class="material-symbols-outlined" aria-hidden="true">check</span>{{ item }}
              </li>
            </ul>
          </div>

          <div class="price-conditions">
            <h3>License details</h3>
            <ul>
              <li>Access is free during beta; purchasing a license is not available yet.</li>
              <li>One-time payment; there is no recurring software subscription.</li>
              <li>You are responsible for your own hosting and server costs.</li>
              <li>The license covers one workshop or location.</li>
              <li>You receive software updates for the first year.</li>
              <li>After the first year, continued updates may require an optional annual maintenance renewal.</li>
              <li>Access to the purchased version does not expire when the update period ends.</li>
              <li>Custom development and additional services are not included unless separately agreed.</li>
            </ul>
          </div>
        </div>
      </section>

      <section id="faq" class="section" aria-labelledby="faq-title">
        <div class="container faq-grid">
          <h2 id="faq-title">What the demo shows.</h2>
          <div class="faq-list">
            <details v-for="item in faqs" :key="item.question">
              <summary>{{ item.question }}</summary>
              <p>{{ item.answer }}</p>
            </details>
          </div>
        </div>
      </section>

      <!-- Close: the action beside one last screen. -->
      <section id="get-started" class="section band-ink" aria-labelledby="close-title">
        <div class="container close-grid">
          <div>
            <h2 id="close-title">Open the demo, inspect a repair.</h2>
            <p>Explore the workshop with the demo account.</p>
            <RouterLink class="btn btn-primary" to="/login">Try Demo</RouterLink>
          </div>
          <figure class="close-screen" data-slot="close" data-kind="product" data-alt="The Motora dashboard at the close of the page">
            <img
              class="zoomable"
              :src="dashboardPreview"
              alt="Motora dashboard with demonstration data"
              width="1440"
              height="1000"
              loading="lazy"
              role="button"
              tabindex="0"
              aria-label="Enlarge the Motora dashboard screenshot"
              @click="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
              @keydown.enter.prevent="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
              @keydown.space.prevent="openLightbox(dashboardPreview, 'Motora dashboard, with demonstration data.')"
            />
          </figure>
        </div>
      </section>
    </main>

    <MarketingFooter />

    <div
      v-if="getMotoraModalOpen"
      class="get-motora-modal"
      role="presentation"
      @click.self="closeGetMotoraModal"
      @keydown.esc.stop.prevent="closeGetMotoraModal"
    >
      <section
        class="get-motora-modal-card"
        role="dialog"
        aria-modal="true"
        aria-labelledby="get-motora-modal-title"
        aria-describedby="get-motora-modal-description"
      >
        <div class="get-motora-modal-top">
          <button
            ref="getMotoraModalClose"
            class="get-motora-modal-close"
            type="button"
            aria-label="Close Get Motora message"
            @click="closeGetMotoraModal"
          >
            <span class="material-symbols-outlined" aria-hidden="true">close</span>
          </button>
        </div>
        <p class="get-motora-modal-kicker">Availability update</p>
        <h2 id="get-motora-modal-title">Motora is currently in beta.</h2>
        <p id="get-motora-modal-description">
          Payment for purchasing a license is not ready yet, so you cannot buy Motora at this time. The software is still in beta, but you can explore it with the demo.
        </p>
        <div class="get-motora-modal-actions">
          <button class="btn" type="button" @click="closeGetMotoraModal">Close</button>
          <RouterLink class="btn btn-primary" to="/login" @click="closeGetMotoraModal">Try Demo</RouterLink>
        </div>
      </section>
    </div>

    <div v-if="lightboxImage" class="lightbox" role="dialog" aria-modal="true" :aria-label="lightboxImage.alt || 'Enlarged screenshot'" @click.self="closeLightbox">
      <button ref="lightboxClose" class="lightbox-close" type="button" aria-label="Close enlarged screenshot" @click="closeLightbox">
        <span class="material-symbols-outlined" aria-hidden="true">close</span>
      </button>
      <figure class="lightbox-figure">
        <img :src="lightboxImage.src" :alt="lightboxImage.alt || ''" />
        <figcaption v-if="lightboxImage.caption">{{ lightboxImage.caption }}</figcaption>
      </figure>
    </div>
  </div>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, onMounted, ref } from 'vue'
import MarketingFooter from '../components/marketing/MarketingFooter.vue'
import MarketingHeader from '../components/marketing/MarketingHeader.vue'
import dashboardPreview from '../assets/marketing-dashboard-preview.png'

const activeScreenshotId = ref('dashboard')
const lightboxImage = ref(null)
const lightboxClose = ref(null)
const getMotoraModalOpen = ref(false)
const getMotoraModalClose = ref(null)
let previousFocus = null
let modalPreviousFocus = null

const screens = [
  { id: 'dashboard', label: 'Dashboard', src: dashboardPreview, width: 1440, height: 1000, alt: 'Motora dashboard with demonstration data', caption: 'Workshop activity and financial totals in one view. Demonstration data.' },
  { id: 'repairs', label: 'Repair orders', src: '/documentation/screenshots/repair-orders-list.png', width: 1366, height: 900, alt: 'Motora repair orders list with row details blurred', caption: 'Find a repair order and check its status. Identifying details are blurred.' },
  { id: 'vehicles', label: 'Vehicles', src: '/documentation/screenshots/vehicles-list.png', width: 1366, height: 900, alt: 'Motora vehicle registry with details blurred', caption: 'Find a registered vehicle and its workshop status. Details are blurred.' },
  { id: 'checkins', label: 'Check-ins', src: '/documentation/screenshots/vehicle-checkins-list.png', width: 1366, height: 900, alt: 'Motora vehicle check-ins list with details blurred', caption: 'Follow vehicles arriving at the workshop. Account details are blurred.' },
  { id: 'appointments', label: 'Appointments', src: '/documentation/screenshots/appointments-list.png', width: 1296, height: 886, alt: 'Motora appointments list with customer and vehicle details blurred', caption: 'Book and track workshop appointments. Customer and vehicle details are blurred.' },
  { id: 'inspections', label: 'Inspections', src: '/documentation/screenshots/inspections-list.png', width: 1366, height: 900, alt: 'Motora vehicle inspections list with details blurred', caption: 'Keep inspection records beside the work they support. Details are blurred.' },
  { id: 'parts', label: 'Parts', src: '/documentation/screenshots/stock-movements.png', width: 1366, height: 900, alt: 'Motora stock movements ledger with details blurred', caption: 'Track stock movements and inventory changes. Row details are blurred.' },
  { id: 'team', label: 'Team', src: '/documentation/screenshots/employee-compensation-setup.png', width: 1366, height: 900, alt: 'Motora employee compensation setup with details hidden', caption: 'Set hourly, flat-rate or monthly compensation. Employee details are hidden.' },
  { id: 'purchases', label: 'Purchases', src: '/documentation/screenshots/parts-purchases.png', width: 1366, height: 900, alt: 'Motora parts purchases list with row details blurred', caption: 'Create and track parts purchases from suppliers. Identifying details are blurred.' },
  { id: 'payments', label: 'Payments', src: '/documentation/screenshots/payment-methods-list.png', width: 1366, height: 900, alt: 'Motora payment methods list with identifying details blurred', caption: 'Configure the payment methods used at checkout. Details are blurred.' },
]

const activeScreenshot = computed(() => screens.find((screen) => screen.id === activeScreenshotId.value) || screens[0])

const workflow = [
  { title: 'Check in the vehicle', detail: 'Record the arrival and the customer complaint.', meta: 'Arrival' },
  { title: 'Inspect and plan', detail: 'Choose services and parts after inspection.', meta: 'Inspection' },
  { title: 'Approve the order', detail: 'Send the repair order to the customer.', meta: 'Approval' },
  { title: 'Follow the work', detail: 'Assign the repair and record progress.', meta: 'Repair' },
  { title: 'Invoice and payment', detail: 'Create the invoice and record payment.', meta: 'Payment' },
]

const bentoTiles = [
  { title: 'Customers and vehicles', detail: 'Customer profiles, registered vehicles, complaints and service history.' },
  { title: 'Appointments and check-ins', detail: 'Book a slot, receive the vehicle and record the customer complaint.' },
  { title: 'Inspections and approvals', detail: 'Inspection items, proposed services and parts, and customer approval.' },
  { title: 'Repair orders', detail: 'Assignments, repair progress, amendments and additional hours.' },
  { title: 'Stock and parts', detail: 'Parts, categories, brands, suppliers, purchases, stock movements and reservations.' },
  { title: 'Invoices and payments', detail: 'Completed-repair invoices, customer payments and payment methods.' },
  { title: 'Employee management', detail: 'Employee records, compensation models, work sessions and assignments.' },
  { title: 'Payroll', detail: 'Prepare payroll, review payroll details and record employee payments.' },
]

const comparisonColumns = [
  { key: 'motora', label: 'Motora' },
  { key: 'torque360', label: 'Torque360' },
  { key: 'autoLeap', label: 'AutoLeap' },
  { key: 'tekmetric', label: 'Tekmetric' },
  { key: 'shopmonkey', label: 'Shopmonkey' },
  { key: 'shopWare', label: 'Shop-Ware' },
  { key: 'shopBoss', label: 'Shop Boss' },
  { key: 'mitchell1', label: 'Mitchell 1' },
  { key: 'odoo', label: 'Odoo' },
]

const yes = (detail = '') => ({ state: 'Yes', detail })
const no = (detail = '') => ({ state: 'No', detail })
const unverified = (detail = '') => ({ state: 'Not verified', detail })

const comparisonRows = [
  {
    feature: 'Customer & Vehicle Management',
    motora: yes(),
    torque360: yes(),
    autoLeap: yes(),
    tekmetric: yes(),
    shopmonkey: yes(),
    shopWare: yes(),
    shopBoss: yes(),
    mitchell1: yes(),
    odoo: yes('CRM/Contacts + Fleet apps'),
  },
  {
    feature: 'Vehicle Check-ins & Inspections',
    motora: yes(),
    torque360: yes('DVI'),
    autoLeap: yes('Next-gen DVI Elite'),
    tekmetric: yes('DVI'),
    shopmonkey: yes('2 templates on Basic'),
    shopWare: yes('DVX'),
    shopBoss: yes('DVI Platinum+'),
    mitchell1: yes('Mobile inspections'),
    odoo: no('Requires customization'),
  },
  {
    feature: 'Repair Orders & Approvals',
    motora: yes(),
    torque360: yes('Digital authorization'),
    autoLeap: yes('Digital approvals'),
    tekmetric: yes('E-sign approvals'),
    shopmonkey: yes('E-signatures'),
    shopWare: yes('Digital approvals'),
    shopBoss: yes('Portal approvals'),
    mitchell1: yes('OneFlow approvals'),
    odoo: no('Requires customization'),
  },
  {
    feature: 'Estimates & Invoicing',
    motora: yes(),
    torque360: yes(),
    autoLeap: yes(),
    tekmetric: yes('Start+'),
    shopmonkey: yes(),
    shopWare: yes(),
    shopBoss: yes(),
    mitchell1: yes(),
    odoo: yes('Sales + Invoicing apps'),
  },
  {
    feature: 'Inventory Management',
    motora: yes(),
    torque360: yes(),
    autoLeap: yes('Pro+'),
    tekmetric: yes('Start+'),
    shopmonkey: yes('Clever+'),
    shopWare: yes(),
    shopBoss: yes('Gold+'),
    mitchell1: yes(),
    odoo: yes('Inventory app'),
  },
  {
    feature: 'Stock Movements & Reservations',
    motora: yes(),
    torque360: unverified('RO-linked movements'),
    autoLeap: unverified('Movements only; Pro+'),
    tekmetric: unverified('RO-assigned stock'),
    shopmonkey: unverified('Movements only; Clever+'),
    shopWare: unverified('RO parts status only'),
    shopBoss: unverified('Movements only; Gold+'),
    mitchell1: unverified('Inventory movements only'),
    odoo: yes('Inventory reservations'),
  },
  {
    feature: 'Supplier & Purchase Management',
    motora: yes(),
    torque360: yes('Vendors & POs'),
    autoLeap: yes('Vendor mgmt Pro+'),
    tekmetric: yes('Vendors & POs'),
    shopmonkey: yes('Clever+ POs'),
    shopWare: yes('Vendors & POs'),
    shopBoss: yes('Gold+'),
    mitchell1: yes('POs & vendors'),
    odoo: yes('Purchase app'),
  },
  {
    feature: 'Employee Work Sessions & Time Tracking',
    motora: yes(),
    torque360: yes('Turbo+ clock-in'),
    autoLeap: yes('Pro+ time clocks'),
    tekmetric: yes('Grow+ time clocks'),
    shopmonkey: yes('Clever+ time clock'),
    shopWare: yes(),
    shopBoss: yes('Gold+ clocks'),
    mitchell1: yes('Time Manager module'),
    odoo: yes('Timesheets/Attendances apps'),
  },
  {
    feature: 'Hourly & Flat-Rate Compensation',
    motora: yes(),
    torque360: yes('Wage & flag hours'),
    autoLeap: yes('Flat-rate jobs; commissions'),
    tekmetric: yes('Pay type per tech'),
    shopmonkey: yes('Rates & commissions'),
    shopWare: yes('Hourly & flat-rate'),
    shopBoss: unverified(),
    mitchell1: unverified(),
    odoo: no('Requires flat-rate customization'),
  },
  {
    feature: 'Employee Payroll Management',
    motora: yes(),
    torque360: no('Payroll reports only'),
    autoLeap: unverified(),
    tekmetric: no('Hours export only'),
    shopmonkey: no('Hours export only'),
    shopWare: no('Payroll report only'),
    shopBoss: unverified(),
    mitchell1: unverified(),
    odoo: yes('Payroll app; region-dependent'),
  },
  {
    feature: 'Workshop Dashboard & Analytics',
    motora: yes(),
    torque360: yes('Advanced reports Turbo+'),
    autoLeap: yes('Reports; live dashboard Elite'),
    tekmetric: yes('Scale+ shop dashboard'),
    shopmonkey: yes(),
    shopWare: yes('Basic reports; analytics Master+'),
    shopBoss: yes('BI dashboards Platinum+'),
    mitchell1: yes('Reports'),
    odoo: no('Requires custom dashboards'),
  },
]

function comparisonTone(cell) {
  if (cell.state === 'Yes') return 'yes'
  return cell.state === 'No' ? 'no' : 'unverified'
}
const includedItems = [
  'Workshop dashboard with revenue, repair activity and invoice summaries',
  'Customer profiles, contact details and service history',
  'Vehicle records and customer-vehicle history',
  'Customer complaint catalog',
  'Appointment scheduling',
  'Vehicle check-ins and intake records',
  'Vehicle inspections and inspection-item catalog',
  'Service catalog',
  'Repair orders with requested services, parts and status tracking',
  'Customer repair approvals and repair-order amendments',
  'Employee assignments and repair progress tracking',
  'Work sessions and additional labor hours',
  'Parts catalog with brands, categories and supplier links',
  'Supplier and supplier-part management',
  'Part purchases, receiving and stock updates',
  'Inventory tracking, stock movements and reservations',
  'Employee records, roles and compensation models',
  'Payroll records and employee payment tracking',
  'Completed-repair invoice generation',
  'Customer payment recording and payment-method management',
  'Search, filtering and CSV exports for supported records',
  'One year of free software updates',
  'Perpetual access to the purchased version',
  'Self-hosted deployment',
]

const faqs = [
  { question: 'What is Motora?', answer: 'Workshop management for vehicle records, inspections, repair orders, parts, payroll, invoices and payments.' },
  { question: 'Who uses it?', answer: 'Independent repair shops and the teams working in them.' },
  { question: 'Can I schedule appointments?', answer: 'Yes. Appointments sit beside check-ins and repair orders in the workshop.' },
  { question: 'Can I follow a repair from check-in to invoice?', answer: 'Check in the vehicle, inspect it, approve the order, follow the work, then invoice and record payment.' },
  { question: 'Where do parts and suppliers live?', answer: 'Parts, categories, brands, suppliers, purchases, stock movements and reservations are in the inventory tools.' },
  { question: 'What does payroll cover?', answer: 'Compensation models, payroll records and employee payments.' },
  { question: 'How do I try it?', answer: 'Select Try Demo to open the sign-in page and use the demo account.' },
]

function scrollToSection(id) {
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches
  document.getElementById(id)?.scrollIntoView({ behavior: reducedMotion ? 'auto' : 'smooth' })
}

async function openLightbox(src, caption = '', alt = '') {
  if (!src) return
  previousFocus = document.activeElement
  lightboxImage.value = { src, caption, alt }
  document.body.style.overflow = 'hidden'
  await nextTick()
  lightboxClose.value?.focus()
}

async function openGetMotoraModal() {
  modalPreviousFocus = document.activeElement
  getMotoraModalOpen.value = true
  await nextTick()
  getMotoraModalClose.value?.focus()
}

function closeGetMotoraModal() {
  if (!getMotoraModalOpen.value) return
  getMotoraModalOpen.value = false
  modalPreviousFocus?.focus?.()
  modalPreviousFocus = null
}

function closeLightbox() {
  if (!lightboxImage.value) return
  lightboxImage.value = null
  document.body.style.overflow = ''
  previousFocus?.focus?.()
  previousFocus = null
}

function handleKeydown(event) {
  if (event.key === 'Escape') closeLightbox()
}

onMounted(() => window.addEventListener('keydown', handleKeydown))
onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleKeydown)
  document.body.style.overflow = ''
})
</script>


