const article = (sections, related = []) => ({ sections, related })

export default {
  'repair-management/repair-order-statuses': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Repair orders use four statuses: Approval Pending, Accepted, Rejected, and Cancelled. Status controls whether the order can be edited and whether later repair work can begin.' },
      ],
    },
    {
      id: 'statuses',
      title: 'Status definitions',
      blocks: [
        { type: 'list', ordered: false, items: ['Approval Pending: the estimate is waiting for a customer decision. The original order remains editable only while it is in this status.', 'Accepted: the customer has approved the estimate. This status allows the repair work workflow to begin, but it does not create a vehicle repair record by itself.', 'Rejected: the customer did not approve the estimate. The original order is no longer editable through the approval workflow.', 'Cancelled: the order was cancelled. It cannot be returned to an editable approval state.'] },
        { type: 'image', src: '/documentation/screenshots/repair-orders-list.png', alt: 'Repair Orders list with identifying row details blurred', caption: 'Status summary cards and order statuses are visible while identifying order details are blurred.' },
      ],
    },
    {
      id: 'status-rules',
      title: 'Status rules',
      blocks: [
        { type: 'paragraph', text: 'Only an Approval Pending order can move through the customer status update flow. Changes require the status update to match the expected approval state and can be rejected if another update happened first.' },
        { type: 'callout', tone: 'warning', title: 'Accepted is not repair start', text: 'A vehicle repair record is created when repair work starts. Do not report that accepting the estimate itself started the repair.' },
      ],
    },
  ], ['repair-management/repair-orders', 'repair-management/customer-repair-approval', 'repair-management/tracking-repair-progress']),

  'repair-management/customer-repair-approval': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Customer approval determines whether the proposed repair order estimate can proceed. While a repair order is Approval Pending, the customer’s decision can update it to Accepted or Rejected.' },
      ],
    },
    {
      id: 'before-approval',
      title: 'Before requesting approval',
      blocks: [
        { type: 'list', ordered: false, items: ['Verify the customer and vehicle.', 'Review the inspection source and linked repair order.', 'Confirm the services and parts are accurate.', 'Confirm the total price and quantities before the customer is asked to decide.'] },
      ],
    },
    {
      id: 'accept-reject',
      title: 'Accepting or rejecting an estimate',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open the repair order', text: 'Find the order in Repair Orders or open it from the related repair workflow.' },
          { title: 'Review the proposed work', text: 'Check repair order services, parts, status, customer, and vehicle details.' },
          { title: 'Record the customer decision', text: 'Use the approval action to set the order to Accepted or Rejected as appropriate.' },
          { title: 'Verify the status', text: 'The order list should show Accepted or Rejected. An Accepted estimate is ready for the repair start workflow.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/repair-order-approval.png', alt: 'Repair Orders filtered to Approval Pending with the order row blurred', caption: 'Use the Approval Pending filter to locate an estimate that needs a customer decision; identifying details are blurred.' },
      ],
    },
    {
      id: 'what-happens-next',
      title: 'What happens next',
      blocks: [
        { type: 'paragraph', text: 'An Accepted order can proceed to employee assignment and work-session tracking. A Rejected order is not editable through the normal approval workflow. Repair amendments remain separate and require their own approval.' },
      ],
    },
  ], ['repair-management/repair-order-statuses', 'repair-management/tracking-repair-progress', 'repair-management/repair-amendments']),

  'repair-management/repair-amendments': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Repair amendments represent unexpected additional work discovered after an accepted repair estimate. An amendment can contain additional services or parts and follows a separate Approval Pending, Accepted, Rejected, or Cancelled approval process.' },
        { type: 'image', src: '/documentation/screenshots/repair-amendments.png', alt: 'Repair Order Amendments list with identifying details blurred', caption: 'The amendments view lists approval status and amendment actions; order and customer identifiers are blurred.' },
      ],
    },
    {
      id: 'before-create',
      title: 'Before creating an amendment',
      blocks: [
        { type: 'list', ordered: false, items: ['Confirm that the original repair order is accepted.', 'Confirm that the repair is not already completed.', 'Identify the extra service or part and the amendment reason.', 'Verify that required parts have sufficient available stock.'] },
      ],
    },
    {
      id: 'create',
      title: 'Creating an amendment',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open the accepted repair order', text: 'Navigate to the repair order and open its amendments view.' },
          { title: 'Create an amendment', text: 'Choose Add Amendment and enter the reason and notes.' },
          { title: 'Add services and parts', text: 'Add the additional services or parts discovered during repair. Part quantities must be available and items must not be duplicated.' },
          { title: 'Submit for approval', text: 'The amendment starts at Approval Pending and must receive its own customer decision.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/repair-amendment-form.png', alt: 'Add Repair Order Amendment form with customer and order identifiers blurred', caption: 'An amendment starts with a reason and optional notes before services and parts are added; customer and order identifiers are blurred.' },
      ],
    },
    {
      id: 'approval',
      title: 'Amendment approval',
      blocks: [
        { type: 'paragraph', text: 'Approved amendment items are eligible to be included in the final invoice. Rejected or unapproved amendment items must not be described as approved work or included as eligible billing.' },
        { type: 'callout', tone: 'warning', title: 'Do not assume approval', text: 'An amendment is separate from the original repair order approval. Customer acceptance of the original estimate does not approve later additions.' },
      ],
    },
  ], ['repair-management/customer-repair-approval', 'repair-management/generating-invoices', 'repair-management/repair-order-statuses']),

  'repair-management/employee-service-assignment': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Employees are assigned to repair order services to identify who performs each service and to calculate work duration and compensation. An assignment includes an allocated standard labor hour value and a work status.' },
      ],
    },
    {
      id: 'before-assignment',
      title: 'Before assigning an employee',
      blocks: [
        { type: 'list', ordered: false, items: ['The repair order must not be cancelled or completed.', 'The employee must be active.', 'The employee must have compensation configured.', 'The allocated hours must be valid and must not exceed the service’s standard labor hours.'] },
      ],
    },
    {
      id: 'assign',
      title: 'Assigning an employee',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open the repair order assignment flow', text: 'Open the accepted repair order and navigate to its service assignment view.' },
          { title: 'Choose a service', text: 'Select the repair order service that the employee will perform.' },
          { title: 'Choose an active employee', text: 'Select an employee who has the required compensation setup.' },
          { title: 'Enter allocated standard labor hours', text: 'The value must remain within the service’s allowed standard labor hours.' },
          { title: 'Save the assignment', text: 'The service employee assignment becomes available for work-session tracking.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/repair-work-progress.png', alt: 'Services and assigned employees with employee details blurred', caption: 'The assignment view shows service labor allocation and work progress; employee and repair-order line details are blurred.' },
      ],
    },
    {
      id: 'work-status',
      title: 'Assignment work status',
      blocks: [
        { type: 'list', ordered: false, items: ['Not Started: no work has been logged.', 'In Progress: a work session is active.', 'Paused: work is temporarily stopped and can be resumed.', 'Completed: the assigned service work is complete.'] },
      ],
    },
  ], ['repair-management/tracking-repair-progress', 'employees-payroll/employee-compensation', 'repair-management/completing-repairs']),

  'repair-management/tracking-repair-progress': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Repair progress is tracked through vehicle repair records and employee work sessions. Employees are assigned to services, and managers can start, pause, resume, and stop those work sessions as work proceeds.' },
      ],
    },
    {
      id: 'start-repair',
      title: 'Starting the repair',
      blocks: [
        { type: 'paragraph', text: 'A VehicleRepair record is created when repair work starts. It can be Pending, In Progress, Completed, or Delivered. The original repair order must be Accepted; starting also requires the expected work state and active repair conditions.' },
        { type: 'callout', tone: 'warning', title: 'Acceptance does not start work', text: 'Changing a repair order to Accepted only approves the estimate. The vehicle repair workflow starts separately when work is initiated.' },
      ],
    },
    {
      id: 'work-sessions',
      title: 'Managing work sessions',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open the assigned service', text: 'Find the employee assignment under the repair order.' },
          { title: 'Start a work session', text: 'Managers start the employee’s work session when actual work begins.' },
          { title: 'Pause if work stops temporarily', text: 'Pause the session so the duration is not continuously counted as active work.' },
          { title: 'Resume when work continues', text: 'Resume the paused session for the employee and service.' },
          { title: 'Stop or complete the session', text: 'Stop or complete the session when the assigned work is finished. No active session should remain when completion is requested.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/repair-work-progress.png', alt: 'Services and assigned employees with employee details blurred', caption: 'Assigned services and progress appear together in the work-tracking view; employee and repair-order line details are blurred.' },
      ],
    },
    {
      id: 'additional-hours',
      title: 'Additional working hours',
      blocks: [
        { type: 'paragraph', text: 'If actual working duration exceeds the allocated standard labor hours, an employee or manager can request additional hours. The request includes a reason and requested hours. It remains Pending until it is Approved, Partially Approved, or Rejected.' },
      ],
    },
  ], ['repair-management/employee-service-assignment', 'employees-payroll/working-hours', 'repair-management/completing-repairs']),

  'repair-management/completing-repairs': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Completing a repair means the vehicle repair record has reached Completed only after the implemented completion checks pass. Completion finalizes the work stage and allows employee compensation and invoicing steps to proceed.' },
      ],
    },
    {
      id: 'requirements',
      title: 'Completion requirements',
      blocks: [
        { type: 'list', ordered: false, items: ['The repair order must be Accepted and ready for repair.', 'The vehicle repair must exist and be in a checkable in-progress state.', 'No active work sessions may remain for original repair services or amendments.', 'No pending additional-hours requests may remain.', 'No active stock reservations may remain.', 'Employee compensation must be finalized through the implemented compensation workflow.'] },
        { type: 'callout', tone: 'warning', title: 'Stop active sessions first', text: 'The backend returns Active Work Sessions Exist when an employee is still working or the amendment has an active session. Complete or stop those sessions before requesting repair completion.' },
      ],
    },
    {
      id: 'complete',
      title: 'Completing the repair',
      blocks: [
        { type: 'steps', items: [
          { title: 'Review the repair order', text: 'Verify that all accepted and approved work is complete.' },
          { title: 'Resolve work sessions', text: 'Pause or resume sessions where needed, then complete them so none remain active.' },
          { title: 'Review additional hours', text: 'Resolve pending additional-hours requests. Only approved or properly resolved hours should remain.' },
          { title: 'Release or consume stock reservations', text: 'Resolve active stock reservations according to the repair and inventory workflow.' },
          { title: 'Complete the vehicle repair', text: 'Use the Complete action. The system should set Completed only after all checks pass.' },
          { title: 'Finalize compensation', text: 'Use the compensation finalization step for completed work before it is included in payroll calculation.' },
        ] },
      ],
    },
    {
      id: 'after-completion',
      title: 'What happens next',
      blocks: [
        { type: 'paragraph', text: 'After completion, the repair can proceed to invoice creation and vehicle delivery stages as implemented. Employee earnings can be finalized for the relevant employee and monthly payroll period.' },
      ],
    },
  ], ['repair-management/tracking-repair-progress', 'repair-management/generating-invoices', 'payments-reports/customer-payments']),

  'repair-management/generating-invoices': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'A repair order invoice lists the work and charges related to a completed repair. It includes eligible original repair services and parts and approved amendment items. It is not a list of every estimate or every requested amendment.' },
      ],
    },
    {
      id: 'amounts',
      title: 'Understanding invoice amounts',
      blocks: [
        { type: 'list', ordered: false, items: ['Original services: accepted repair order service lines.', 'Original parts: accepted repair order part lines.', 'Additional services: services from approved amendments.', 'Additional parts: parts from approved amendments.', 'Total amount: the sum of the eligible invoice sections.', 'Amount paid: the payment amount recorded against the invoice.'] },
      ],
    },
    {
      id: 'generate',
      title: 'Generating an invoice',
      blocks: [
        { type: 'steps', items: [
          { title: 'Complete the repair', text: 'Use the repair completion workflow and confirm that the repair is Completed.' },
          { title: 'Open the completed repair or repair order', text: 'Navigate to the invoice action available from the completed repair workflow.' },
          { title: 'Create or open the repair invoice', text: 'The system creates an unpaid invoice with an invoice number when it does not already exist.' },
          { title: 'Review eligible items', text: 'Confirm original services and parts and only approved amendment items appear.' },
          { title: 'Record customer payment', text: 'Use the Payments workflow to record a full payment against the unpaid invoice.' },
        ] },
      ],
    },
    {
      id: 'payment-status',
      title: 'Invoice payment status',
      blocks: [
        { type: 'list', ordered: false, items: ['Unpaid: no full payment has been recorded.', 'Paid: full customer payment has been recorded.', 'Cancelled: the invoice was cancelled in the implemented invoice workflow.'] },
        { type: 'callout', tone: 'warning', title: 'V1 uses full customer payments', text: 'The current customer payment implementation records a full invoice payment. Do not describe partial customer invoice payments as supported in V1.' },
      ],
    },
  ], ['repair-management/completing-repairs', 'payments-reports/customer-payments', 'repair-management/repair-amendments']),
}
