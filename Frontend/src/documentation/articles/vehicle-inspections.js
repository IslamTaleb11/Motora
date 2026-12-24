export default {
  related: [
    'workshop-management/vehicle-check-ins',
    'repair-management/repair-orders',
    'workshop-management/customers-and-vehicles',
  ],
  sections: [
    {
      id: 'purpose-of-an-inspection',
      title: 'Purpose of an inspection',
      blocks: [
        { type: 'paragraph', text: 'A vehicle inspection records diagnostic findings after a vehicle arrives at the workshop. It organizes inspection items, services, and required parts so the workshop can document what was found and what work may be needed.' },
        { type: 'paragraph', text: 'Use the inspection record to capture findings; use the repair order workflow for the customer-facing repair estimate and its approval.' },
        { type: 'image', src: '/documentation/screenshots/inspections-list.png', alt: 'Vehicle Inspections list with identifying row details blurred', caption: 'The inspections page shows review and work status summaries; identifying inspection, vehicle, and customer details are blurred.' },
      ],
    },
    {
      id: 'before-you-begin',
      title: 'Before you begin',
      blocks: [
        { type: 'list', ordered: false, items: ['Confirm the vehicle and its customer record are correct.', 'Record the vehicle’s arrival with a vehicle check-in.', 'Have the diagnostic findings and the relevant inspection items, services, and parts ready to document.'] },
      ],
    },
    {
      id: 'record-inspection-findings',
      title: 'Record inspection findings',
      blocks: [
        { type: 'steps', items: [
          { title: 'Open Vehicle Inspections', text: 'Review the inspection list or start a new inspection from the page.' },
          { title: 'Link the correct arrival and vehicle', text: 'Use the appropriate vehicle and check-in information for the inspection so the findings belong to the correct workshop visit.' },
          { title: 'Document the inspection', text: 'Record diagnostic findings using the inspection items, services, and required parts relevant to the vehicle.' },
          { title: 'Complete the inspection', text: 'Finish the inspection record before creating its repair order.' },
        ] },
        { type: 'image', src: '/documentation/screenshots/inspection-create-form.png', alt: 'New Vehicle Inspection wizard review step', caption: 'The final review step summarizes vehicle, checklist, parts, services, and price before submission. No inspection is submitted in this screenshot.' },
        { type: 'callout', tone: 'info', title: 'Keep findings distinct from repair work', text: 'An inspection documents findings and recommendations. A vehicle repair record is created later, when the repair work actually starts.' },
      ],
    },
    {
      id: 'inspection-item-statuses',
      title: 'Inspection item statuses',
      blocks: [
        { type: 'list', ordered: false, items: ['Not Inspected: the item has not yet been evaluated.', 'Good: the item was inspected and found acceptable.', 'Needs Attention: the item requires monitoring or follow-up.', 'Needs Repair: the item requires repair work and may lead to a recommended service or part.'] },
        { type: 'paragraph', text: 'Each checklist item can also have notes. Use notes to explain a condition, document evidence, or clarify why an item needs attention or repair.' },
      ],
    },
    {
      id: 'recommended-services-parts',
      title: 'Recommended services and required parts',
      blocks: [
        { type: 'paragraph', text: 'The inspection form can include recommended services and required parts in the inspection record. Review quantities and active parts before completing. These findings become the basis for creating a repair order from the completed inspection.' },
        { type: 'callout', tone: 'warning', title: 'Inspection recommendations are not customer approval', text: 'Adding a service or part to an inspection does not approve it or start work. It becomes proposed work only when carried into a repair order.' },
      ],
    },
    {
      id: 'create-a-repair-order',
      title: 'Create the repair order',
      blocks: [
        { type: 'paragraph', text: 'Repair orders are created from completed inspections. The resulting order carries eligible inspected services and parts into the estimate and approval workflow.' },
        { type: 'callout', tone: 'warning', title: 'Do not skip the completed inspection', text: 'The workshop workflow uses a completed inspection as the source for a repair order. Acceptance of that estimate still does not mean repair work has started.' },
      ],
    },
  ],
}
