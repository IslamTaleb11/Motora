export default {
  related: [
    'workshop-management/vehicle-inspections',
    'repair-management/customer-repair-approval',
    'repair-management/repair-amendments',
    'repair-management/generating-invoices',
  ],
  sections: [
    {
      id: 'where-repair-orders-start',
      title: 'Where repair orders start',
      blocks: [
        { type: 'paragraph', text: 'A repair order is created from a completed vehicle inspection. The inspection documents diagnostic findings, inspection items, services, and required parts; the repair order presents eligible work for customer approval.' },
        { type: 'callout', tone: 'info', title: 'Use the inspection as the source', text: 'Complete the inspection first so the repair order reflects the findings and recommended work for that visit.' },
        { type: 'image', src: '/documentation/screenshots/repair-orders-list.png', alt: 'Repair Orders list with identifying row details blurred', caption: 'The Repair Orders page summarizes order statuses and provides search, filtering, and order actions; identifying row details are blurred.' },
      ],
    },
    {
      id: 'create-and-review-an-order',
      title: 'Create and review an order',
      blocks: [
        { type: 'steps', items: [
          { title: 'Complete the vehicle inspection', text: 'Confirm the inspection findings, items, services, and required parts are documented.' },
          { title: 'Create the repair order from that inspection', text: 'Use the completed inspection as the source for the repair order.' },
          { title: 'Review the proposed work', text: 'Check the customer, vehicle, services, parts, and estimate details before the order enters the approval process.' },
          { title: 'Follow the order status', text: 'Repair orders can be Approval Pending, Accepted, Rejected, or Cancelled.' },
        ] },
      ],
    },
    {
      id: 'customer-approval-and-repair-start',
      title: 'Customer approval and repair start',
      blocks: [
        { type: 'paragraph', text: 'The customer’s decision determines whether the estimate is accepted or rejected. An accepted repair order means the estimate was approved; it does not mean repair work has started.' },
        { type: 'image', src: '/documentation/screenshots/repair-order-approval.png', alt: 'Repair Orders filtered to Approval Pending with the order row blurred', caption: 'The status filter helps locate an order awaiting a customer decision; identifying row details are blurred.' },
        { type: 'callout', tone: 'warning', title: 'A repair record begins when work starts', text: 'Motora creates a vehicle repair record when repair work starts, not simply when the customer accepts the estimate.' },
      ],
    },
    {
      id: 'unexpected-additional-work',
      title: 'Unexpected additional work',
      blocks: [
        { type: 'paragraph', text: 'If unexpected work is identified after the original estimate, represent that additional work with a repair amendment. Amendments have their own customer approval process; do not treat them as silently approved changes to the original estimate.' },
      ],
    },
    {
      id: 'invoices-and-payments',
      title: 'Invoices and payments',
      blocks: [
        { type: 'paragraph', text: 'Invoices include eligible approved repair services and parts. Record customer payments against the repair order invoice so the payment is associated with the work being billed.' },
        { type: 'callout', tone: 'info', title: 'Inventory is tracked separately', text: 'Parts use inventory stock movements and reservations. Recording an estimate or invoice should not be confused with recording a stock movement.' },
      ],
    },
  ],
}
