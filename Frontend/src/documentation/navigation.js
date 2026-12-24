export const documentationCategories = [
  {
    slug: 'getting-started',
    title: 'Getting Started',
    icon: 'rocket_launch',
    articles: [
      { slug: 'introduction', title: 'Introduction to Motora', description: 'Understand the workshop workflow Motora brings together.', readingTime: 4 },
      { slug: 'dashboard-overview', title: 'Dashboard Overview', description: 'Read the dashboard summary, charts, and activity panels.', readingTime: 4 },
      { slug: 'initial-workshop-setup', title: 'Initial Workshop Setup', description: 'A guide to preparing your workspace before daily use.', readingTime: 3 },
      { slug: 'user-roles-permissions', title: 'Understanding User Roles and Permissions', description: 'Learn where verified account and permission details will be documented.', readingTime: 3 },
    ],
  },
  {
    slug: 'workshop-management',
    title: 'Workshop Management',
    icon: 'garage',
    articles: [
      { slug: 'managing-customers', title: 'Managing Customers', description: 'Customer directory and profile guidance.', readingTime: 3 },
      { slug: 'managing-vehicles', title: 'Managing Vehicles', description: 'Vehicle records and customer associations.', readingTime: 3 },
      { slug: 'customers-and-vehicles', title: 'Managing Customers and Vehicles', description: 'Create customer records and keep their vehicle information together.', readingTime: 5 },
      { slug: 'vehicle-check-ins', title: 'Vehicle Check-ins', description: 'Record vehicles arriving at the workshop.', readingTime: 3 },
      { slug: 'vehicle-inspections', title: 'Vehicle Inspections', description: 'Document diagnostic findings, services, and required parts.', readingTime: 5 },
    ],
  },
  {
    slug: 'repair-management',
    title: 'Repair Management',
    icon: 'build',
    articles: [
      { slug: 'repair-orders', title: 'Creating and Managing Repair Orders', description: 'Follow the inspection-to-repair-order workflow and its approval stages.', readingTime: 6 },
      { slug: 'repair-order-statuses', title: 'Understanding Repair Order Statuses', description: 'Reference for Approval Pending, Accepted, Rejected, and Cancelled.', readingTime: 3 },
      { slug: 'customer-repair-approval', title: 'Customer Repair Approval', description: 'How repair estimates move through customer approval.', readingTime: 3 },
      { slug: 'repair-amendments', title: 'Managing Repair Amendments', description: 'Document unexpected additional work and its separate approval.', readingTime: 4 },
      { slug: 'employee-service-assignment', title: 'Assigning Employees to Services', description: 'Employee assignment guidance for repair services.', readingTime: 3 },
      { slug: 'tracking-repair-progress', title: 'Tracking Repair Progress', description: 'Follow repair work after it starts.', readingTime: 3 },
      { slug: 'completing-repairs', title: 'Completing Repairs', description: 'Repair completion guidance.', readingTime: 3 },
      { slug: 'generating-invoices', title: 'Generating Invoices', description: 'Understand which approved work is eligible for invoicing.', readingTime: 4 },
    ],
  },
  {
    slug: 'inventory-management',
    title: 'Inventory Management',
    icon: 'inventory_2',
    articles: [
      { slug: 'spare-parts', title: 'Managing Spare Parts', description: 'Spare parts catalog guidance.', readingTime: 3 },
      { slug: 'suppliers', title: 'Managing Suppliers', description: 'Supplier records and related inventory workflows.', readingTime: 3 },
      { slug: 'categories-and-brands', title: 'Managing Parts Categories and Brands', description: 'Organize parts using categories and brands.', readingTime: 3 },
      { slug: 'purchase-orders', title: 'Creating Purchase Orders', description: 'Purchase order workflow guidance.', readingTime: 3 },
      { slug: 'receiving-parts', title: 'Receiving Parts Purchases', description: 'Record the receipt of ordered parts.', readingTime: 3 },
      { slug: 'stock-movements', title: 'Understanding Stock Movements', description: 'Understand how inventory movements are recorded.', readingTime: 3 },
      { slug: 'stock-reservations', title: 'Stock Reservations', description: 'Learn how stock reservations relate to repair work.', readingTime: 3 },
    ],
  },
  {
    slug: 'employees-payroll',
    title: 'Employees and Payroll',
    icon: 'groups',
    articles: [
      { slug: 'employees', title: 'Managing Employees', description: 'Employee record guidance.', readingTime: 3 },
      { slug: 'employee-compensation', title: 'Employee Compensation', description: 'Understand employee compensation setup.', readingTime: 3 },
      { slug: 'working-hours', title: 'Tracking Employee Working Hours', description: 'Working-hours tracking guidance.', readingTime: 3 },
      { slug: 'monthly-payroll', title: 'Managing Monthly Payroll', description: 'Review the monthly payroll process.', readingTime: 4 },
      { slug: 'employee-payments', title: 'Recording Employee Payments', description: 'Record employee payments separately from compensation.', readingTime: 3 },
    ],
  },
  {
    slug: 'payments-reports',
    title: 'Payments and Reports',
    icon: 'payments',
    articles: [
      { slug: 'payment-methods', title: 'Managing Payment Methods', description: 'Payment method management guidance.', readingTime: 3 },
      { slug: 'customer-payments', title: 'Recording Customer Payments', description: 'Record payments against repair order invoices.', readingTime: 3 },
      { slug: 'financial-statistics', title: 'Understanding Financial Statistics', description: 'Interpret the dashboard financial summary.', readingTime: 3 },
      { slug: 'revenue-charts', title: 'Understanding Revenue Charts', description: 'Read revenue data across the selected period.', readingTime: 3 },
    ],
  },
  {
    slug: 'administration',
    title: 'Administration',
    icon: 'admin_panel_settings',
    articles: [
      { slug: 'user-accounts', title: 'Managing User Accounts', description: 'User account administration guidance.', readingTime: 3 },
      { slug: 'roles-and-permissions', title: 'Roles and Permissions', description: 'Role and permission details will be added after verification.', readingTime: 3 },
      { slug: 'account-settings', title: 'Account Settings', description: 'Account settings guidance.', readingTime: 3 },
    ],
  },
]

export const documentationLastUpdated = '2026-12-11'
