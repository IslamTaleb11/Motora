export default {
  related: [
    'getting-started/dashboard-overview',
    'workshop-management/vehicle-inspections',
    'repair-management/repair-orders',
  ],
  sections: [
    {
      id: 'what-motora-does',
      title: 'What Motora does',
      blocks: [
        { type: 'paragraph', text: 'Motora brings workshop records and day-to-day operations into one place. Teams can keep customer and vehicle information together, record arrivals, document inspection findings, coordinate repair work, and follow invoices and payments.' },
        { type: 'paragraph', text: 'Use the guides in this Help Center to understand each part of the workflow. The instructions describe the current Motora workflow and avoid assuming options that have not been verified.' },
      ],
    },
    {
      id: 'main-navigation',
      title: 'Find your way around Motora',
      blocks: [
        { type: 'paragraph', text: 'Use the application sidebar to open Motora modules. Support & Docs opens this Help Center; scroll the sidebar to reach additional modules.' },
        { type: 'image', src: '/documentation/screenshots/main-navigation.png', alt: 'Motora sidebar showing the primary modules and Support & Docs link', caption: 'The application sidebar links to the main Motora modules and Support & Docs.' },
        { type: 'image', src: '/documentation/screenshots/main-navigation-lower.png', alt: 'Lower Motora sidebar showing inventory, finance, and administration modules', caption: 'Scroll the sidebar to reach Inventory, Finance, and Administration.' },
      ],
    },
    {
      id: 'the-workshop-workflow',
      title: 'The workshop workflow',
      blocks: [
        {
          type: 'steps',
          items: [
            { title: 'Register the arrival', text: 'Create a vehicle check-in when a vehicle arrives at the workshop.' },
            { title: 'Document findings', text: 'Use a vehicle inspection to record diagnostic findings, inspection items, recommended services, and required parts.' },
            { title: 'Prepare the estimate', text: 'Create a repair order from a completed inspection and send its work through the customer approval process.' },
            { title: 'Start and track work', text: 'When repair work actually starts, a vehicle repair record is created. Customer acceptance by itself does not start the repair record.' },
            { title: 'Handle changes and billing', text: 'Unexpected additional work is handled through a repair amendment with its own customer approval process. Invoices include eligible approved repair services and parts.' },
            { title: 'Record payment', text: 'Record customer payments against the repair order invoice.' },
          ],
        },
        { type: 'callout', tone: 'warning', title: 'Approval is not repair start', text: 'An accepted estimate does not itself create a vehicle repair record. That record is created when repair work starts.' },
      ],
    },
    {
      id: 'how-to-use-this-help-center',
      title: 'How to use this Help Center',
      blocks: [
        { type: 'paragraph', text: 'Browse topics from the left navigation or search by a page name or a phrase from an article. On an article page, use the contents panel to jump to a section, and use the previous, next, and related links to continue learning.' },
        { type: 'list', ordered: false, items: ['Start with the Dashboard Overview for a tour of the main summary.', 'Read Vehicle Inspections and Creating and Managing Repair Orders to understand the core service workflow.', 'Articles marked TODO are planned guides whose detailed steps are not yet verified.'] },
      ],
    },
  ],
}
