const article = (sections, related = []) => ({ sections, related })

export default {
  'payments-reports/payment-methods': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Payment Methods maintains the methods available for customer or employee payments. The page supports searching, status filtering, adding, editing, and activating or deactivating a method.' },
      { type: 'image', src: '/documentation/screenshots/payment-methods-list.png', alt: 'Payment Methods page with method details blurred', caption: 'The payment-method directory summarizes active and inactive methods; method names and descriptions are blurred.' },
    ] },
    { id: 'add-edit', title: 'Adding or editing a payment method', blocks: [
      { type: 'steps', items: [
        { title: 'Open Payment Methods', text: 'Select Payment Methods in the Finance section.' },
        { title: 'Select Add New Payment Method', text: 'Enter the method name and any required form details.' },
        { title: 'Save the method', text: 'The method becomes available for payment forms where it is active.' },
        { title: 'Edit when needed', text: 'Use Edit to update a method instead of creating duplicate records.' },
      ] },
      { type: 'image', src: '/documentation/screenshots/payment-method-form.png', alt: 'Add New Payment Method form with empty fields', caption: 'Add a unique method name, optional cashier guidance, and choose whether it is active.' },
    ] },
    { id: 'active-status', title: 'Active and inactive methods', blocks: [
      { type: 'paragraph', text: 'A method can be active or inactive. Use Deactivate for a method that should no longer be selected. Reactivate it if it becomes valid again.' },
      { type: 'callout', tone: 'warning', title: 'Do not deactivate a method used during a live payment', text: 'Confirm that no active payment process requires the method before changing its status.' },
    ] },
  ], ['payments-reports/customer-payments', 'employees-payroll/employee-payments']),

  'payments-reports/customer-payments': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Customer payments are recorded against repair order invoices. The Payments page lists completed repair invoices and displays invoice status, amount, payment method, and customer/vehicle information.' },
    ] },
    { id: 'before-payment', title: 'Before recording payment', blocks: [
      { type: 'list', ordered: false, items: ['The repair must be Completed and have an invoice.', 'The invoice must be Unpaid.', 'The payment method must exist and be available.', 'Verify the invoice number, customer, vehicle, and total amount.', 'Use the full invoice payment amount; V1 does not support partial customer invoice payments.'] },
    ] },
    { id: 'record', title: 'Recording a payment', blocks: [
      { type: 'steps', items: [
        { title: 'Open Payments', text: 'Open Completed Repairs & Payments.' },
        { title: 'Find the invoice', text: 'Search or filter for the invoice, customer, vehicle, status, or date.' },
        { title: 'Open payment details', text: 'Select the invoice action to review the total and eligible item lines.' },
        { title: 'Choose a payment method', text: 'Select the active method used for the customer payment.' },
        { title: 'Enter payment reference', text: 'Enter a reference when required or useful for the customer record.' },
        { title: 'Confirm full payment', text: 'Submit the full payment. The invoice should move to Paid and dashboard total payments received should reflect it.' },
      ] },
    ] },
    { id: 'history', title: 'Viewing payment history', blocks: [
      { type: 'paragraph', text: 'Use the Payments table and invoice detail to review payment status, paid date, payment method, and payment reference. The invoice detail shows original services and parts and approved additional amendment items.' },
    ] },
  ], ['repair-management/generating-invoices', 'payments-reports/payment-methods', 'payments-reports/financial-statistics']),

  'payments-reports/financial-statistics': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Financial Summary separates four important values: total payments received, outstanding customer invoices, total employee payroll, and remaining employee payroll.' },
    ] },
    { id: 'metrics', title: 'Understanding financial metrics', blocks: [
      { type: 'list', ordered: false, items: ['Total Payments Received: actual customer payments recorded, not the total value of invoices.', 'Outstanding Customer Invoices: the unpaid customer invoice balance currently outstanding.', 'Total Employee Payroll: employee payroll obligations or calculated payroll for the dashboard period.', 'Remaining Employee Payroll: employee payroll that remains unpaid.'] },
    ] },
    { id: 'filters', title: 'Period and custom-range behavior', blocks: [
      { type: 'paragraph', text: 'Use Today, This Week, This Month, This Year, or Custom Range. For a custom range, apply both Start Date and End Date. Financial values reflect the selected period and the backend request passed to the summary endpoint.' },
    ] },
    { id: 'common-problems', title: 'Common problems', blocks: [
      { type: 'list', ordered: false, items: ['The outstanding amount seems stale: refresh the dashboard after recording or changing a payment.', 'Payments received do not equal invoice totals: invoice totals include unpaid work, while payments received include only recorded payments.', 'Remaining payroll is not zero after a payment: verify the employee payroll detail changed to Paid.'] },
    ] },
  ], ['payments-reports/customer-payments', 'employees-payroll/monthly-payroll', 'payments-reports/revenue-charts']),

  'payments-reports/revenue-charts': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'The Revenue Chart shows actual customer payments grouped by payment date for the selected period. It does not represent invoice creation, invoice totals, or employee payroll.' },
    ] },
    { id: 'reading', title: 'Reading the chart', blocks: [
      { type: 'paragraph', text: 'Each bar represents revenue recorded for a date or period point. The range label shows the selected date range. The total under the chart is the sum of the chart values, and the data point count indicates how many points returned.' },
      { type: 'callout', tone: 'info', title: 'Monthly chart layout', text: 'For a monthly period, data is displayed in two rows of daily points on small screens so long month labels remain readable.' },
    ] },
    { id: 'custom-range', title: 'Changing the chart range', blocks: [
      { type: 'steps', items: [
        { title: 'Select a period', text: 'Choose Today, This Week, This Month, or This Year.' },
        { title: 'Use Custom Range if needed', text: 'Choose Custom Range and enter both Start Date and End Date.' },
        { title: 'Apply the range', text: 'Select Apply to refresh the dashboard and chart.' },
        { title: 'Compare the chart total', text: 'Confirm the chart range and total against recorded customer payments.' },
      ] },
    ] },
  ], ['payments-reports/financial-statistics', 'payments-reports/customer-payments', 'getting-started/dashboard-overview']),
}
