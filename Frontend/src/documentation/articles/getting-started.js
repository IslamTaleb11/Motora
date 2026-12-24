const article = (sections, related = []) => ({ sections, related })

export default {
  'getting-started/initial-workshop-setup': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Initial workshop setup means preparing the reference records that other Motora workflows use. The current application organizes that setup through customers and vehicles, parts brands and categories, suppliers, services, employees, payment methods, and account settings.' },
        { type: 'paragraph', text: 'Complete the records that your workshop uses before starting check-ins and repair orders. A complete reference record prevents the wrong vehicle, price, employee, or payment method from being selected during daily work.' },
      ],
    },
    {
      id: 'before-you-begin',
      title: 'Before you begin',
      blocks: [
        { type: 'list', ordered: false, items: ['Confirm that you can sign in and navigate the required ERP pages.', 'Prepare accurate vehicle brands and models, service names and standard labor hours, and part names and stock details.', 'Identify the employees who need compensation and account setup.', 'Confirm the supplier and customer payment methods used by the workshop.'] },
        { type: 'callout', tone: 'warning', title: 'Do not rely on assumed setup', text: 'This guide intentionally does not claim that Motora has a single workshop configuration wizard. Use the module pages shown below unless your deployed version exposes a verified setup feature.' },
      ],
    },
    {
      id: 'recommended-order',
      title: 'Recommended setup order',
      blocks: [
        { type: 'steps', items: [
          { title: 'Set up inventory reference data', text: 'Open Part Brands and Part Categories, then create the brands and categories used by your parts catalog.' },
          { title: 'Add suppliers and parts', text: 'Open Suppliers and create the vendors used for procurement. Use the Parts pages to register spare parts and confirm their quantities and minimum-stock settings.' },
          { title: 'Prepare service data', text: 'Open Services and confirm the repair services, quantities, and prices used by inspections and repair orders.' },
          { title: 'Add employees and compensation', text: 'Open Employees to create employee records and configure compensation when that employee is eligible for repair work or payroll.' },
          { title: 'Configure payment methods', text: 'Open Payment Methods and keep only the methods that your workshop will use for customer or employee payments.' },
          { title: 'Verify customer and vehicle records', text: 'Open Customers and Vehicles and confirm that real customer and vehicle records exist before check-ins begin.' },
        ] },
      ],
    },
    {
      id: 'what-happens-next',
      title: 'What happens next',
      blocks: [
        { type: 'paragraph', text: 'After reference data exists, staff can register vehicle arrivals with check-ins, document inspections, create repair orders, assign employees, manage stock reservations and purchases, and record payments.' },
        { type: 'paragraph', text: 'If a later form cannot find a brand, supplier, part, service, employee, or payment method, return to the related module and verify that the reference record is active and correctly linked.' },
      ],
    },
    {
      id: 'common-problems',
      title: 'Common problems',
      blocks: [
        { type: 'list', ordered: false, items: ['A repair order cannot find a part or service: confirm that the item is active and sufficiently available.', 'An employee cannot be assigned: verify the employee is active and compensation is configured.', 'A purchase cannot be linked to a part: confirm the supplier-part relationship and that the part is active.', 'A customer or vehicle does not appear in a workflow: confirm it exists, is active, and is associated in the registry.'] },
      ],
    },
  ], ['getting-started/introduction', 'workshop-management/managing-customers', 'inventory-management/spare-parts']),

  'getting-started/user-roles-permissions': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Motora accounts use role values to identify the application area and responsibility assigned to a user. The implemented role enum contains Pending, Admin, Manager, Mechanic, Receptionist, and Accountant.' },
        { type: 'paragraph', text: 'An account that is still Pending is not yet confirmed as an operational role. Active employees and role assignments are separate concepts: an employee account may need to be associated with its employee and compensation setup before it can perform payroll or repair assignments.' },
      ],
    },
    {
      id: 'roles',
      title: 'Understanding the roles',
      blocks: [
        { type: 'list', ordered: false, items: ['Admin: system-level administration responsibility. Exact page restrictions depend on the deployed authorization configuration.', 'Manager: operational supervision, including workshop, approval, employee, and repair oversight when permissions are granted.', 'Mechanic: repair and inspection work, including work-session activity and employee assignments that the interface authorizes.', 'Receptionist: customer-facing intake, check-in, appointment, and vehicle/repair coordination when authorized.', 'Accountant: financial, invoice, payment, purchase, and payroll operations where permissions allow.', 'Pending: the account has not been assigned an operational role or is awaiting role setup.'] },
        { type: 'callout', tone: 'warning', title: 'Do not assume page-level permissions', text: 'The role enum is verified, but this documentation does not claim that every route is currently restricted to a specific role unless the deployed backend explicitly enforces that rule.' },
      ],
    },
    {
      id: 'employee-access',
      title: 'Employee access',
      blocks: [
        { type: 'paragraph', text: 'Open Employees to review or manage employee records. The employee view can show active or inactive status and the employee’s compensation model. Use account administration or employee setup only for records that have been verified.' },
      ],
    },
    {
      id: 'common-problems',
      title: 'Common problems',
      blocks: [
        { type: 'list', ordered: false, items: ['The account cannot open a page: verify that it is authenticated and that its role has permission.', 'The employee cannot be assigned: verify active status and configured compensation.', 'The account remains Pending: an administrator or authorized account manager must assign the intended operational role.', 'You cannot complete an operation despite having the role: refresh the session and verify whether an account, employee, or compensation setup is missing.'] },
      ],
    },
  ], ['getting-started/initial-workshop-setup', 'administration/user-accounts', 'administration/roles-and-permissions']),
}
