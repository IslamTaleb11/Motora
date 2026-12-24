const article = (sections, related = []) => ({ sections, related })

export default {
  'inventory-management/spare-parts': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'The Parts page is the spare-parts catalog. It includes part identity, category and brand information, unit cost, quantity in stock, minimum stock level, supplier links, and active status. Use it to keep the inventory available to repair and purchase workflows.' },
    ] },
    { id: 'before-add', title: 'Before adding a part', blocks: [
      { type: 'list', ordered: false, items: ['Choose an existing supplier and confirm its supplier-part relationship.', 'Choose an existing category and brand.', 'Prepare SKU or identifying information if used by the deployed form.', 'Set an appropriate initial quantity and minimum stock level.'] },
    ] },
    { id: 'add-edit', title: 'Adding and editing parts', blocks: [
      { type: 'steps', items: [
        { title: 'Open Parts', text: 'Use the Inventory navigation and open Part Brands or the Parts catalog page.' },
        { title: 'Add or edit a part', text: 'Use Add or Edit, enter the part name and catalog details, and select its category and brand.' },
        { title: 'Set stock controls', text: 'Enter quantity and minimum stock level only when those values are known. These values determine low-stock and out-of-stock reporting.' },
        { title: 'Save and verify', text: 'Save the record and confirm it appears in search and the relevant supplier-parts workflow.' },
      ] },
    ] },
    { id: 'stock', title: 'Understanding stock quantities', blocks: [
      { type: 'paragraph', text: 'Quantity in stock is the quantity currently available. Minimum stock level is the threshold used to identify low stock. Out-of-stock parts have no available quantity. Stock quantities should be changed through stock movements or receiving purchases rather than by editing an estimate.' },
      { type: 'callout', tone: 'warning', title: 'Available quantity is not total catalog quantity', text: 'Reserved stock can reduce what is available for another repair. A reservation is a separate inventory state and must not be mistaken for a completed stock movement.' },
    ] },
    { id: 'common-problems', title: 'Common problems', blocks: [
      { type: 'list', ordered: false, items: ['A part is unavailable for a repair order: confirm it is active and has sufficient available stock.', 'A purchase cannot include the part: confirm the supplier-part link and that the part is active.', 'A part appears low or out of stock: verify stock movements, reservations, minimum stock level, and recent receipt operations.'] },
    ] },
  ], ['inventory-management/categories-and-brands', 'inventory-management/suppliers', 'inventory-management/stock-reservations']),

  'inventory-management/suppliers': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'The Suppliers page maintains procurement vendors. Supplier records include the supplier identity and contact details used when adding supplier parts and creating purchase orders.' },
      { type: 'image', src: '/documentation/screenshots/suppliers-list.png', alt: 'Suppliers list with contact details blurred', caption: 'The supplier directory shows active supplier counts and search; contact and tax details are blurred.' },
    ] },
    { id: 'add', title: 'Adding or editing a supplier', blocks: [
      { type: 'steps', items: [
        { title: 'Open Suppliers', text: 'Select Suppliers in the Inventory sidebar section.' },
        { title: 'Select Add Supplier', text: 'Open the supplier form or drawer.' },
        { title: 'Enter supplier details', text: 'Enter the verified supplier name and any contact or address fields exposed by the form.' },
        { title: 'Save and verify', text: 'The supplier can then be selected in supplier-parts and purchase workflows.' },
      ] },
      { type: 'image', src: '/documentation/screenshots/supplier-create-form.png', alt: 'Add Supplier form with empty fields', caption: 'The form collects supplier identity, tax and contact information, dispatch address, and procurement notes.' },
    ] },
    { id: 'links', title: 'Supplier and part relationships', blocks: [
      { type: 'paragraph', text: 'Supplier parts define which parts are linked to a supplier. A purchase item can only use a supplier-linked active part in the implemented procurement workflow.' },
    ] },
  ], ['inventory-management/spare-parts', 'inventory-management/purchase-orders', 'inventory-management/receiving-parts']),

  'inventory-management/categories-and-brands': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Part categories organize the purpose or function of parts. Part brands identify the manufacturer or brand. Both records help staff find and filter the spare-parts catalog consistently.' },
    ] },
    { id: 'categories', title: 'Managing categories', blocks: [
      { type: 'paragraph', text: 'Open Part Categories and use Add New Category or Edit. The page supports active-category management and includes a deactivate confirmation. Review category filters and status before deactivating a category used by active parts.' },
      { type: 'image', src: '/documentation/screenshots/part-categories.png', alt: 'Part Categories list with category details blurred', caption: 'The category page provides search, active-category filtering, and category actions; category details are blurred.' },
      { type: 'image', src: '/documentation/screenshots/part-category-form.png', alt: 'Add New Category drawer with an empty category field', caption: 'Add a category by entering its unique name; the category tag monogram is generated from that name.' },
    ] },
    { id: 'brands', title: 'Managing brands', blocks: [
      { type: 'paragraph', text: 'Open Parts or Part Brands and use Add New Brand to create a brand. Editing is available from the brand table. Use stable names because they appear in inventory and vehicle parts forms.' },
      { type: 'image', src: '/documentation/screenshots/part-brand-form.png', alt: 'Add New Brand form with an empty brand field', caption: 'Enter a unique brand name; the form previews the monogram used in catalog views.' },
    ] },
    { id: 'common-problems', title: 'Common problems', blocks: [
      { type: 'list', ordered: false, items: ['The category or brand is missing from a form: verify that it is active and saved.', 'Parts appear under the wrong category: edit the part and choose the correct category.', 'A category cannot be deactivated: confirm it is not restricted by active data or the deployed workflow.'] },
    ] },
  ], ['inventory-management/spare-parts', 'inventory-management/suppliers']),

  'inventory-management/purchase-orders': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'The Parts Purchases page creates and manages purchase orders. A purchase has a supplier, purchase date, items, total amount, purchase status, payment status, and optional notes.' },
      { type: 'image', src: '/documentation/screenshots/parts-purchases.png', alt: 'Parts Purchases page with purchase-row details blurred', caption: 'The purchase list summarizes delivery and payment statuses; purchase and supplier details are blurred.' },
    ] },
    { id: 'create', title: 'Creating a purchase', blocks: [
      { type: 'steps', items: [
        { title: 'Open New Purchase', text: 'From Parts Purchases, select New Part Purchase or open the purchase creation route.' },
        { title: 'Choose the supplier', text: 'Select an active supplier.' },
        { title: 'Set purchase date and status', text: 'Enter the purchase date and initial purchase status. A new purchase is normally Pending until it is received or cancelled.' },
        { title: 'Set payment status', text: 'Choose Unpaid, Partially Paid, or Paid according to the purchase and supplier payment record.' },
        { title: 'Add supplier-linked parts', text: 'Select active supplier parts and enter quantity and unit cost. Duplicate parts are not allowed.' },
        { title: 'Review and save', text: 'Verify the total amount and item quantities before saving.' },
      ] },
      { type: 'image', src: '/documentation/screenshots/part-purchase-form.png', alt: 'New Parts Purchase form before supplier and line items are entered', caption: 'Select the supplier and purchase date, set purchase and payment statuses, then add supplier-linked parts. No purchase is submitted in this screenshot.' },
    ] },
    { id: 'statuses', title: 'Purchase and payment statuses', blocks: [
      { type: 'list', ordered: false, items: ['Purchase — Pending: the order is awaiting receipt or cancellation.', 'Purchase — Received: the purchase was received and stock movements were added according to the receiving workflow.', 'Purchase — Cancelled: the purchase is cancelled and should not be received as normal stock.', 'Payment — Unpaid: no supplier payment amount has been recorded.', 'Payment — Partially Paid: a partial supplier payment is represented.', 'Payment — Paid: the supplier purchase is fully paid.'] },
    ] },
  ], ['inventory-management/receiving-parts', 'inventory-management/stock-movements', 'inventory-management/suppliers']),

  'inventory-management/receiving-parts': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Receiving a purchase confirms that the ordered parts were physically received and adds their quantities to stock through the purchase receiving workflow. Receiving and paying a supplier are separate operations.' },
    ] },
    { id: 'receive', title: 'Receiving a purchase', blocks: [
      { type: 'steps', items: [
        { title: 'Find the Pending purchase', text: 'Open Parts Purchases and filter by purchase status Pending.' },
        { title: 'Review the purchase', text: 'Confirm the supplier, items, quantities, purchase date, and purchase status.' },
        { title: 'Select Receive', text: 'Use the purchase receive action when the items have arrived.' },
        { title: 'Verify stock and status', text: 'The purchase status changes to Received and the inventory receives the purchased quantities through the stock movement workflow.' },
      ] },
      { type: 'image', src: '/documentation/screenshots/parts-purchases.png', alt: 'Parts Purchases page with purchase-row details blurred', caption: 'Use the purchase list to confirm receipt and payment statuses after receiving stock; identifying purchase details are blurred.' },
    ] },
    { id: 'separate-payment', title: 'Receiving is not supplier payment', blocks: [
      { type: 'paragraph', text: 'A purchase can be Received while its payment status remains Unpaid or Partially Paid. Update supplier payment separately when the payment has actually occurred.' },
      { type: 'callout', tone: 'warning', title: 'Receive only actual stock', text: 'Do not mark a purchase Received until the listed quantities have been accepted into the workshop inventory.' },
    ] },
  ], ['inventory-management/purchase-orders', 'inventory-management/stock-movements', 'inventory-management/spare-parts']),

  'inventory-management/stock-movements': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Stock quantities are managed through stock movements. Movement types verify how inventory changed: Purchase, Consumption, Return, Damage, or Adjustment.' },
    ] },
    { id: 'movements', title: 'Understanding movement types', blocks: [
      { type: 'list', ordered: false, items: ['Purchase: stock increases after a received purchase.', 'Consumption: stock is consumed for repair work or another operational use.', 'Return: stock is returned and added back according to the workflow.', 'Damage: unusable or damaged stock is removed or adjusted.', 'Adjustment: the quantity is corrected through an inventory adjustment.'] },
    ] },
    { id: 'view', title: 'Viewing stock movements', blocks: [
      { type: 'paragraph', text: 'Open Stock Movements to review quantity changes, source part, movement type, date, and related operation. Use filters and search to investigate a missing or unexpected quantity.' },
      { type: 'image', src: '/documentation/screenshots/stock-movements.png', alt: 'Stock Movements ledger with identifying row details blurred', caption: 'The ledger summarizes purchase, consumption, return, damage, and adjustment movements; row-level identifiers are blurred.' },
    ] },
    { id: 'common-problems', title: 'Common problems', blocks: [
      { type: 'list', ordered: false, items: ['Stock did not increase after a purchase: confirm the purchase reached Received.', 'Available stock is lower than physical stock: check active reservations and consumed quantities.', 'A movement looks incorrect: verify the part, quantity, movement type, and source operation before creating an adjustment.'] },
    ] },
  ], ['inventory-management/spare-parts', 'inventory-management/receiving-parts', 'inventory-management/stock-reservations']),

  'inventory-management/stock-reservations': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Stock reservations reserve parts for repair operations. They help prevent the same available quantity from being treated as available for another repair while it is still needed.' },
    ] },
    { id: 'statuses', title: 'Reservation statuses', blocks: [
      { type: 'list', ordered: false, items: ['Pending: the reservation was created but is not yet active.', 'Active: stock is currently reserved for a repair operation.', 'Released: the reservation is no longer active and stock is released back to availability.', 'Consumed: the reserved stock was used and became a consumption movement.'] },
    ] },
    { id: 'repair-link', title: 'Reservations and repair work', blocks: [
      { type: 'paragraph', text: 'Repair order and approved amendment parts can create reservations. Reservation processing must be resolved before repair completion if active reservations remain. Completing a repair checks for active stock reservations and blocks completion if they exist.' },
    ] },
    { id: 'common-problems', title: 'Common problems', blocks: [
      { type: 'list', ordered: false, items: ['A repair cannot be completed: resolve active stock reservations.', 'Stock was reserved unexpectedly: verify whether an original repair order or amendment used that part.', 'A reservation prevents additional stock: confirm whether it should be released or consumed for the actual repair.'] },
    ] },
  ], ['inventory-management/stock-movements', 'repair-management/completing-repairs', 'repair-management/repair-amendments']),
}
