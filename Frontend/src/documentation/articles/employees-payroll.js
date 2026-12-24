const article = (sections, related = []) => ({ sections, related })

export default {
  'employees-payroll/employees': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'The Employees page manages employee records, employee status, contact details, position information, and compensation configuration. Employee records are used for repair assignments, work sessions, payroll, and employee payments.' },
      { type: 'image', src: '/documentation/screenshots/employees-list.png', alt: 'Employees list with employee and contact details blurred', caption: 'The directory summarizes employee and compensation status; employee names and contact details are blurred.' },
    ] },
    { id: 'fields', title: 'Understanding employee fields', blocks: [
      { type: 'list', ordered: false, items: ['Name and contact details: identify the employee.', 'Position: identifies the employee role in workshop operations.', 'Active status: determines whether the employee can be assigned to services or appear in active employee lists.', 'Compensation model: Hourly, Flat Rate per Standard Labor Hour, or Monthly Salary.', 'Compensation amount: the configured rate or salary used by payroll calculations.'] },
    ] },
    { id: 'manage', title: 'Adding and managing employees', blocks: [
      { type: 'steps', items: [
        { title: 'Open Employees', text: 'Use the Administration sidebar section.' },
        { title: 'Review existing records', text: 'Search by name, phone, or email and filter by status or compensation model.' },
        { title: 'Create or open an employee', text: 'Use the Add or employee action available in the page, or open an existing employee profile.' },
        { title: 'Enter profile details', text: 'Record the employee’s identity, contact details, position, and active status.' },
        { title: 'Configure compensation', text: 'Set the compensation model and amount when the employee is eligible for repair earnings or monthly payroll.' },
        { title: 'Activate or deactivate', text: 'Use the status action only when the employee’s workshop access or assignment eligibility should change.' },
      ] },
    ] },
    { id: 'accounts', title: 'Employee accounts', blocks: [
      { type: 'paragraph', text: 'An employee record is not the same as an application login. A login account uses a role, while an employee record represents the person in workshop assignments and earnings. Confirm both records are linked or supplied when the deployed workflow requires employee-account association.' },
    ] },
  ], ['employees-payroll/employee-compensation', 'employees-payroll/working-hours', 'administration/user-accounts']),

  'employees-payroll/employee-compensation': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Employee compensation determines how repair earnings are calculated and whether an employee can be assigned to repair order services. Compensation is configured separately from monthly payroll.' },
    ] },
    { id: 'models', title: 'Compensation models', blocks: [
      { type: 'list', ordered: false, items: ['Hourly: pay is based on actual working duration.', 'Flat Rate: pay is based on allocated standard labor hours plus approved additional hours.', 'Monthly Salary: pay is a fixed recurring monthly wage regardless of billed hours.'] },
    ] },
    { id: 'configure', title: 'Configuring compensation', blocks: [
      { type: 'steps', items: [
        { title: 'Open the employee profile', text: 'Find the employee in Employees.' },
        { title: 'Open compensation setup', text: 'Use Set Up Compensation or Edit Profile if compensation is not configured.' },
        { title: 'Choose a model', text: 'Select Hourly, Flat Rate per SLH, or Monthly Salary.' },
        { title: 'Enter the rate', text: 'Enter the hourly rate, flat-rate rate, or monthly salary according to the chosen model.' },
        { title: 'Save and verify', text: 'The employee should show the configured model and become eligible for the assignment rules.' },
      ] },
      { type: 'image', src: '/documentation/screenshots/employee-compensation-setup.png', alt: 'Set Up Employee Compensation form with employee details hidden', caption: 'Choose an hourly, flat-rate per standard labor hour, or monthly salary model and enter its corresponding rate.' },
    ] },
    { id: 'rules', title: 'Important compensation rules', blocks: [
      { type: 'callout', tone: 'warning', title: 'Assignment requires compensation', text: 'The backend rejects an employee assignment when the employee is inactive or compensation is not configured.' },
      { type: 'paragraph', text: 'Hourly employees use actual working duration. Flat-rate employees use allocated standard labor hours plus approved additional hours. Salary employees use their monthly salary in the payroll calculation.' },
    ] },
  ], ['employees-payroll/employees', 'employees-payroll/working-hours', 'employees-payroll/monthly-payroll']),

  'employees-payroll/working-hours': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Working-hours tracking records the actual duration of repair work through employee work sessions. It is distinct from allocated standard labor hours, which are entered on a service assignment.' },
    ] },
    { id: 'sessions', title: 'Work session states', blocks: [
      { type: 'list', ordered: false, items: ['Not Started: no work session has begun.', 'In Progress: a session is currently recording actual duration.', 'Paused: a session is temporarily stopped and can be resumed.', 'Completed: the session is finished and no longer active.'] },
    ] },
    { id: 'manage', title: 'Starting, pausing, resuming, and stopping work', blocks: [
      { type: 'steps', items: [
        { title: 'Open the employee assignment', text: 'Navigate to the repair order service assignment.' },
        { title: 'Start a session', text: 'A manager starts the employee work session when actual repair work begins.' },
        { title: 'Pause during interruption', text: 'Pause the session so the interruption is not counted as continuous active work.' },
        { title: 'Resume the session', text: 'Resume the session when the employee starts the assigned work again.' },
        { title: 'Stop or complete the session', text: 'Stop or complete the session when the employee’s assigned work ends. Avoid leaving active sessions before repair completion.' },
      ] },
      { type: 'image', src: '/documentation/screenshots/repair-work-progress.png', alt: 'Employee service assignment and work progress with identifying details blurred', caption: 'The assignment page shows allocated labor and work-session progress; employee and repair details are blurred.' },
    ] },
    { id: 'additional-hours', title: 'Additional working hours', blocks: [
      { type: 'paragraph', text: 'When actual working duration exceeds allocated standard labor hours, a request can be made for additional hours. The request requires a reason and requested hours. Managers review it as Pending, Approved, Partially Approved, or Rejected.' },
    ] },
  ], ['repair-management/tracking-repair-progress', 'repair-management/completing-repairs', 'employees-payroll/employee-compensation']),

  'employees-payroll/monthly-payroll': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Monthly Payroll organizes employee earnings for a monthly period. It calculates details from finalized employee earnings and allows each payroll detail to be reviewed and paid.' },
    ] },
    { id: 'period', title: 'Monthly periods', blocks: [
      { type: 'paragraph', text: 'Choose or calculate a month in Employee Payroll. The page uses a period start to create the payroll and generate employee details for that period.' },
    ] },
    { id: 'calculate', title: 'Calculate payroll', blocks: [
      { type: 'steps', items: [
        { title: 'Open Employee Payroll', text: 'Select Employee Payroll from the Administration section.' },
        { title: 'Select Calculate Payroll', text: 'Open the payroll calculator and choose the month period.' },
        { title: 'Calculate the period', text: 'The system creates or finds the payroll period and calculates employee earnings.' },
        { title: 'Create payroll details', text: 'Use the implemented detail calculation to add employee rows for the period.' },
        { title: 'Review totals', text: 'Review active personnel, total net payroll, paid counts, and remaining amounts.' },
      ] },
    ] },
    { id: 'statuses', title: 'Payroll and payroll detail statuses', blocks: [
      { type: 'list', ordered: false, items: ['Payroll — Draft: the monthly payroll exists but is not finalized.', 'Payroll — Finalized: the period payroll has been finalized.', 'Payroll detail — Unpaid: the employee amount has not been paid.', 'Payroll detail — Paid: the employee payment has been recorded.'] },
    ] },
  ], ['employees-payroll/employee-compensation', 'employees-payroll/employee-payments', 'employees-payroll/working-hours']),

  'employees-payroll/employee-payments': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Employee payments record payment of a monthly payroll detail. V1 supports full employee payments rather than partial payments.' },
    ] },
    { id: 'before-payment', title: 'Before recording a payment', blocks: [
      { type: 'list', ordered: false, items: ['The payroll detail must exist.', 'The detail must still be Unpaid.', 'The employee and payroll period must match.', 'Choose an active payment method.', 'The payment amount is the detail net amount, not an arbitrary partial amount.'] },
    ] },
    { id: 'record', title: 'Recording an employee payment', blocks: [
      { type: 'steps', items: [
        { title: 'Open Employee Payroll', text: 'Select the monthly period and open its payroll details.' },
        { title: 'Choose an Unpaid detail', text: 'Verify the employee and net amount.' },
        { title: 'Record Payment', text: 'Select the payment method and enter an optional note when supported.' },
        { title: 'Confirm', text: 'The employee payment is created at the detail net amount and the detail changes to Paid.' },
      ] },
    ] },
    { id: 'rules', title: 'Full-payment rule', blocks: [
      { type: 'paragraph', text: 'A payroll detail can have only one employee payment. The backend marks the detail Paid and stores the net amount as the payment amount. Partial employee payroll payments are not supported in V1.' },
    ] },
  ], ['employees-payroll/monthly-payroll', 'payments-reports/payment-methods', 'employees-payroll/working-hours']),
}
