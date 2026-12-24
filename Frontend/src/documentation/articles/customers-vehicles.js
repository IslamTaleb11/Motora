export default {
  related: [
    'workshop-management/vehicle-check-ins',
    'workshop-management/vehicle-inspections',
    'getting-started/introduction',
  ],
  sections: [
    {
      id: 'find-a-customer',
      title: 'Find a customer',
      blocks: [
        { type: 'paragraph', text: 'Open Customers to work with the customer directory. Search by a customer name, phone number, or customer code, and use the status tabs or advanced sorting to narrow the list. Select View on a row to open that customer’s profile.' },
        { type: 'paragraph', text: 'The profile brings the customer’s contact information and associated vehicles together. Use it to confirm you have the right customer before continuing with vehicle or workshop records.' },
        { type: 'image', src: '/documentation/screenshots/customer-directory-controls.png', alt: 'Customers directory with identifying row details blurred', caption: 'Search and open a customer profile from the directory; identifying customer details are blurred.' },
      ],
    },
    {
      id: 'create-a-customer',
      title: 'Create a customer',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open the customer form', text: 'From Customers, select Add Customer.' },
          { title: 'Enter required details', text: 'Provide the customer’s first name, last name, and phone number. Secondary phone, email, address, and notes are available as additional contact or service details.' },
          { title: 'Save the customer', text: 'Submit the form to create the customer record. The form also offers an option to prompt you to add a vehicle immediately after creation.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/customer-directory-controls.png', alt: 'Customers page with the Add Customer action', caption: 'Select Add Customer from the Customers page to open the entry form.' },
        { type: 'image', src: '/documentation/screenshots/customer-create-form.png', alt: 'Add Customer form with empty fields', caption: 'The form marks first name, last name, and phone number as required; other contact fields are optional.' },
        { type: 'callout', tone: 'info', title: 'Keep records accurate', text: 'Search for an existing customer before creating a new record to help avoid duplicates.' },
      ],
    },
    {
      id: 'manage-associated-vehicles',
      title: 'Manage associated vehicles',
      blocks: [
        { type: 'paragraph', text: 'Open a customer profile to review the vehicles associated with that customer. The profile includes an Add Vehicle action for creating a vehicle record and associating it with the customer.' },
        { type: 'image', src: '/documentation/screenshots/vehicle-directory-controls.png', alt: 'Vehicles page header with Export CSV and Add Vehicle actions', caption: 'The Vehicles page heading and Add Vehicle action; vehicle and owner records are intentionally not shown.' },
        { type: 'image', src: '/documentation/screenshots/vehicle-create-form.png', alt: 'Add Vehicle drawer with customer results blurred', caption: 'The Add Vehicle drawer collects vehicle identity, specifications, and customer associations. Customer results are blurred.' },
        { type: 'paragraph', text: 'Vehicle information is used by later workshop steps, including check-ins and inspections. Confirm the selected vehicle belongs to the correct customer before recording work against it.' },
        { type: 'callout', tone: 'warning', title: 'Vehicle and customer records are linked', text: 'A vehicle check-in records an arrival; it is not a substitute for maintaining the vehicle’s customer association.' },
      ],
    },
    {
      id: 'continue-the-workflow',
      title: 'Continue the workshop workflow',
      blocks: [
        { type: 'paragraph', text: 'After confirming the customer and vehicle records, record the vehicle’s arrival with a check-in. Inspections document diagnostic findings and recommended work before a repair order is created from a completed inspection.' },
      ],
    },
  ],
}
