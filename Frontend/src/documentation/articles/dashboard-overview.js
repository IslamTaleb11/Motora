export default {
  related: [
    'getting-started/introduction',
    'payments-reports/financial-statistics',
    'payments-reports/revenue-charts',
  ],
  sections: [
    {
      id: 'dashboard-at-a-glance',
      title: 'Dashboard at a glance',
      blocks: [
        { type: 'paragraph', text: 'The dashboard summarizes workshop activity for the selected period. Use the period controls at the top to view Today, This Week, This Month, This Year, or a Custom Range. For a custom range, choose both dates and apply them to refresh the dashboard.' },
        { type: 'paragraph', text: 'The summary cards show total revenue, outstanding invoices, active repairs, and pending approvals. Additional panels summarize repair operations, financial totals, inventory, and items that may need attention.' },
        { type: 'image', src: '/documentation/screenshots/dashboard-date-controls.png', alt: 'Motora dashboard heading with period presets and refresh control', caption: 'The dashboard header and date-range controls. Account-specific values are omitted from this capture.' },
        { type: 'callout', tone: 'info', title: 'Dashboard data unavailable during capture', text: 'The current screenshot shows the period controls only. Summary, inventory, and activity data did not load during the capture session, so no metrics are shown.' },
      ],
    },
    {
      id: 'revenue-chart',
      title: 'Revenue chart',
      blocks: [
        { type: 'paragraph', text: 'The Revenue Chart displays customer payments over the selected period. Its range label indicates the dates represented, and its total summarizes the chart data returned for that range. On the monthly view, the daily bars are divided into two rows to keep the labels readable on narrow screens.' },
        { type: 'callout', tone: 'info', title: 'Chart totals', text: 'The chart is a period view of revenue data. Use the dashboard summary and financial panels for their respective totals; do not treat payroll as revenue. No chart screenshot is included because chart data did not load during the capture session.' },
      ],
    },
    {
      id: 'operations-and-finance',
      title: 'Operations and finance panels',
      blocks: [
        { type: 'paragraph', text: 'Repair Operations summarizes counts such as work awaiting approval, accepted work awaiting start, in-progress work, completed work, vehicles checked, and vehicles awaiting delivery. Financial Summary separates payments received, outstanding customer invoices, employee payroll, and remaining payroll.' },
        { type: 'callout', tone: 'warning', title: 'Payroll is separate', text: 'Employee compensation and monthly payroll are separate processes. Payroll figures are expenses or obligations, not customer revenue.' },
      ],
    },
    {
      id: 'inventory-and-activity',
      title: 'Inventory and activity',
      blocks: [
        { type: 'paragraph', text: 'Inventory Overview reports low-stock parts, out-of-stock parts, and pending purchases. Low-stock and out-of-stock values describe current inventory conditions; they are not derived from the revenue chart.' },
        { type: 'paragraph', text: 'Requires Attention summarizes action items that may need review, including repair orders awaiting customer approval, unpaid customer invoices, and vehicles ready for delivery. It excludes inventory items already shown in Inventory Overview, so a stock warning is not counted twice.' },
        { type: 'paragraph', text: 'Recent Activity lists recorded workshop events such as check-ins, repair-order changes, completed repairs, invoice payments, received parts purchases, and employee payments when those events are available.' },
        { type: 'paragraph', text: 'Counts depend on the selected period and the data available to your account. If a panel reports that data is unavailable, use Refresh to try again or follow the page’s error message.' },
      ],
    },
    {
      id: 'dashboard-date-filters',
      title: 'Dashboard date filters',
      blocks: [
        { type: 'steps', items: [
          { title: 'Choose a preset', text: 'Select Today, This Week, This Month, or This Year.' },
          { title: 'Or choose Custom Range', text: 'Select Custom Range and enter a start date and end date.' },
          { title: 'Apply the range', text: 'Select Apply. Both dates are required before the dashboard refresh request is sent.' },
          { title: 'Read the refreshed values', text: 'Use the period label and range label to verify that summary cards, chart data, and activity reflect the intended dates.' },
        ] },
      ],
    },
    {
      id: 'common-problems',
      title: 'Common problems',
      blocks: [
        { type: 'list', ordered: false, items: ['A custom range does not refresh: ensure both Start Date and End Date are selected.', 'Revenue appears lower than invoice totals: the chart uses actual customer payments, not unpaid invoices.', 'An inventory item appears missing: check whether it is already in Inventory Overview and excluded from Requires Attention.', 'A panel shows unavailable data: use Refresh and verify that the dashboard endpoint returned data for the selected period.'] },
      ],
    },
  ],
}
