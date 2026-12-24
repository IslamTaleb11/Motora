const article = (sections, related = []) => ({ sections, related })

export default {
  'workshop-management/managing-customers': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'The Customers page is the customer directory for Motora. It provides a searchable directory, status tabs, pagination, sorting, and a customer profile flow. Use the directory to maintain contact information and open the vehicles and workshop history associated with a customer.' },
        { type: 'paragraph', text: 'A customer profile is the starting point for a customer’s vehicles and later service records. It should be used to verify identity and contact information before creating a check-in or repair order.' },
      ],
    },
    {
      id: 'fields',
      title: 'Understanding customer fields',
      blocks: [
        { type: 'list', ordered: false, items: ['First name and last name: identify the customer; both are required by the Add Customer form.', 'Phone number: the primary contact number and a required field.', 'Secondary phone number: optional backup contact.', 'Email: optional email address.', 'Address: optional physical address.', 'Notes: optional workshop or service notes.', 'Active/Inactive status: indicates whether the customer record is available for current use.'] },
      ],
    },
    {
      id: 'add',
      title: 'Adding a customer',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open Customers', text: 'Open the Customers module from the sidebar.' },
          { title: 'Select Add Customer', text: 'The right-side drawer opens the customer form.' },
          { title: 'Enter required details', text: 'Enter a first name, last name, and phone number. Add a secondary phone, email, address, and notes only when accurate.' },
          { title: 'Choose vehicle setup', text: 'The form offers to prompt for an immediate vehicle addition after creation. Enable this only if you are ready to record a vehicle now.' },
          { title: 'Create the customer', text: 'Select Create Customer. Motora will return the customer to the directory or vehicle prompt according to the selected workflow.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/customer-directory-controls.png', alt: 'Customers page with the Add Customer action', caption: 'Select Add Customer from the Customers page to open the entry form.' },
        { type: 'image', src: '/documentation/screenshots/customer-create-form.png', alt: 'Add Customer form with empty fields', caption: 'Required identity and phone fields are marked in the customer form.' },
      ],
    },
    {
      id: 'search-filter',
      title: 'Search and filter customers',
      blocks: [
        { type: 'paragraph', text: 'The search field supports name, phone number, or customer code. Use All, Active, or Inactive tabs to filter status. Advanced Filters provides sorting by Customer ID, Name, Last visit, or Vehicles. Pagination controls the number of records shown and the active page.' },
      ],
    },
    {
      id: 'view-edit',
      title: 'Viewing and editing customer information',
      blocks: [
        { type: 'paragraph', text: 'Select View to open the customer detail page. The detail page presents profile information, associated vehicles, repair history, payments, and available account actions. Use the Edit action from the relevant customer interface when you need to update the record.' },
        { type: 'callout', tone: 'info', title: 'Verify before changing history', text: 'Updating contact details does not move or recreate existing vehicle, repair, inspection, or payment records. Confirm that the profile is the correct one before saving changes.' },
      ],
    },
    {
      id: 'what-happens-next',
      title: 'What happens next',
      blocks: [
        { type: 'paragraph', text: 'After a customer exists, associate a vehicle and record its arrival through Vehicle Check-ins. The customer and vehicle will then be available for inspections and repair orders.' },
      ],
    },
    {
      id: 'common-problems',
      title: 'Common problems',
      blocks: [
        { type: 'list', ordered: false, items: ['The customer is missing from search: check the search term, status filter, and active page.', 'The phone or email was rejected: verify the format and required fields.', 'The wrong customer profile opens: confirm the customer code and name before selecting View.', 'Vehicles are missing: open the customer profile and verify that the vehicle is associated with that customer.'] },
      ],
    },
  ], ['workshop-management/customers-and-vehicles', 'workshop-management/managing-vehicles', 'workshop-management/vehicle-check-ins']),

  'workshop-management/managing-vehicles': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'The Vehicles page maintains the vehicle registry. A vehicle record can include its make, model, plate number, year, mileage, fuel types, active status, and associated customers. Use a vehicle record to keep the vehicle identity stable across check-ins, inspections, repair orders, and history.' },
        { type: 'image', src: '/documentation/screenshots/vehicles-list.png', alt: 'Vehicles registry with vehicle and owner details blurred', caption: 'The registry provides vehicle search and filters; vehicle, plate, and owner details are blurred.' },
        { type: 'image', src: '/documentation/screenshots/vehicle-directory-controls.png', alt: 'Vehicles page header with Export CSV and Add Vehicle actions', caption: 'The Vehicles page actions; vehicle and owner records are intentionally not shown.' },
      ],
    },
    {
      id: 'before-you-begin',
      title: 'Before you begin',
      blocks: [
        { type: 'list', ordered: false, items: ['Identify the customer or customers associated with the vehicle.', 'Have the make, model, plate number, year, mileage, and supported fuel types available.', 'Confirm whether the vehicle should be active for current workshop use.'] },
      ],
    },
    {
      id: 'add',
      title: 'Adding a vehicle',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open Vehicles or a customer profile', text: 'Use the Vehicles module or the Add Vehicle action in a customer profile.' },
          { title: 'Enter vehicle identity', text: 'Choose the make and model, enter the plate number, year, and mileage, and select applicable fuel types.' },
          { title: 'Associate customers', text: 'Choose the customer or customers that own or use the vehicle.' },
          { title: 'Save the vehicle', text: 'Create or save the vehicle. It will become available to check-in and inspection workflows.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/vehicle-create-form.png', alt: 'Add Vehicle drawer with customer results blurred', caption: 'The vehicle form captures identity, specifications, and customer associations; customer results are blurred.' },
      ],
    },
    {
      id: 'active-status',
      title: 'Active and inactive vehicles',
      blocks: [
        { type: 'paragraph', text: 'Vehicles can be active or inactive. The registry provides activation and deactivation actions. Deactivating a vehicle keeps its record and history but removes it from active workshop use according to the deployed interface behavior.' },
        { type: 'callout', tone: 'warning', title: 'Do not deactivate a vehicle during active work', text: 'Confirm that the vehicle is not required by an open check-in, inspection, repair order, or delivery process before changing its active status.' },
      ],
    },
    {
      id: 'history',
      title: 'Viewing vehicle history',
      blocks: [
        { type: 'paragraph', text: 'Open a vehicle profile or the vehicle information in a check-in to review associated customer details and workshop activity. Vehicle history helps staff confirm previous visits and avoid duplicating existing work.' },
      ],
    },
    {
      id: 'common-problems',
      title: 'Common problems',
      blocks: [
        { type: 'list', ordered: false, items: ['The vehicle does not appear in a check-in: verify it is active and correctly associated with the customer.', 'The wrong make or model appears: open Edit and verify the brand and model selections.', 'Plate or mileage is rejected: verify required fields and use a valid numeric mileage value.', 'The vehicle cannot be associated: confirm the customer record exists and the vehicle relationship is allowed.'] },
      ],
    },
  ], ['workshop-management/managing-customers', 'workshop-management/vehicle-check-ins', 'workshop-management/vehicle-inspections']),

  'workshop-management/vehicle-check-ins': article([
    {
      id: 'overview',
      title: 'Overview',
      blocks: [
        { type: 'paragraph', text: 'Vehicle check-in records a vehicle arriving at the workshop. It captures the vehicle, customer, mileage, fuel level, intake source, and operational status. The check-in is the intake record used before vehicle inspections and later repair work.' },
        { type: 'paragraph', text: 'Check-ins do not by themselves create a repair order or inspection. They establish that the vehicle arrived and provide the workshop visit data.' },
      ],
    },
    {
      id: 'statuses',
      title: 'Check-in statuses',
      blocks: [
        { type: 'list', ordered: false, items: ['Awaiting: the vehicle has been registered but work has not advanced.', 'In Progress: the check-in is being processed in the workshop.', 'Cancelled: the check-in was cancelled.', 'Completed: the check-in has finished and is available for the inspection workflow when applicable.'] },
      ],
    },
    {
      id: 'fuel-level',
      title: 'Understanding fuel level',
      blocks: [
        { type: 'paragraph', text: 'The fuel level is recorded as Empty, 1/4, 1/2, 3/4, or Full. Record the condition at arrival because it helps the workshop compare the vehicle state and avoid disputes.' },
      ],
    },
    {
      id: 'register',
      title: 'Registering a check-in',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open Vehicle Check-Ins', text: 'Use the Vehicles section in the sidebar and select Vehicle Check-Ins.' },
          { title: 'Select New Check-In', text: 'Open the check-in form or dialog.' },
          { title: 'Select the customer and vehicle', text: 'Choose the correct customer and vehicle. Confirm the plate number and associated owner details.' },
          { title: 'Enter arrival details', text: 'Enter mileage, fuel level, intake source, and any workshop-required check-in information.' },
          { title: 'Save the check-in', text: 'Submit the form and verify the new record in the table.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/vehicle-checkin-form.png', alt: 'New Vehicle Check-In form with customer results blurred', caption: 'The intake form records the customer and vehicle, complaints, fuel level, and check-in time; customer results are blurred.' },
      ],
    },
    {
      id: 'manage',
      title: 'Managing check-ins',
      blocks: [
        { type: 'paragraph', text: 'Use search and filters for check-in number, plate, customer, phone, status, intake type, and date. Open a check-in detail page to review or update the visit. Available actions depend on the check-in status and the user’s permissions.' },
        { type: 'image', src: '/documentation/screenshots/vehicle-checkins-list.png', alt: 'Vehicle Check-Ins list with identifying row details blurred', caption: 'The list provides arrival summary cards, search and status filters, and check-in records; identifying row details are blurred.' },
      ],
    },
    {
      id: 'common-problems',
      title: 'Common problems',
      blocks: [
        { type: 'list', ordered: false, items: ['The wrong vehicle appears: verify the customer-vehicle association before saving.', 'The check-in is not complete: confirm the required status transition and required detail fields.', 'No inspection can be created: verify the check-in and vehicle are available and open an inspection from the intended workflow.', 'Fuel level or mileage is incorrect: correct the recorded arrival detail if the interface permits updating the check-in.'] },
      ],
    },
  ], ['workshop-management/managing-vehicles', 'workshop-management/vehicle-inspections', 'workshop-management/managing-customers']),
}
