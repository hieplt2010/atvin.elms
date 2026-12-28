# 17. INVENTORY, SPARE PARTS & SERVICE COST MODEL

## 1. Data entities
- `items`: SKU, name, category, base_uom, tracking_mode (None/Batch/Serial), compatible_models, reorder_level, active.
- `warehouses`, `warehouse_locations`.
- `stock_documents`, `stock_document_lines`: Receipt, Issue, Transfer, Adjustment, Count, Return.
- `stock_transactions`: append-only ledger, item, warehouse/location, qty_in, qty_out, unit_cost, source document, source type/id, actor, timestamp.
- `stock_reservations`: WorkOrder/Project allocation, quantity, status, expiry.
- `technician_stock_balances` or custody records for parts issued to technician.
- `material_usages`: ServiceExecution/ProjectTask, item, qty, serial/batch, issue transaction, returned qty.
- `labor_rates`, `expense_categories`, `cost_rate_versions`.
- `service_costs`: source type/id, cost type, quantity, unit, unit cost, amount, billable flag, warranty/contract classification, approval status.
- `cost_approvals`, `cost_attachments`.

## 2. Inventory rules
- Không sửa trực tiếp quantity on hand; số lượng phát sinh từ ledger.
- Receipt increases stock; Issue decreases; Transfer creates paired out/in transactions; Return reverses or creates inbound transaction linked to original issue; Adjustment requires reason and approval.
- Reserve reduces available but not on-hand. Available = on-hand - active reservations.
- Prevent negative available/on-hand unless explicit override permission and audit.
- Cancel/void document must create reversal transactions; never delete posted ledger rows.
- Serial-tracked items require unique serial and state/location tracking.
- Stock valuation MVP: moving average or standard cost must be selected by PM/Architect before implementation; do not mix methods. Use decimal and test rounding.

## 3. Service material lifecycle
Request parts → check availability → reserve → approve → issue to technician/WorkOrder → record actual use → return unused/defective → reconcile. WorkOrder cannot close if mandatory issued parts are unresolved unless supervisor exception with reason.

## 4. Cost rules
- Estimated cost and actual cost are separate.
- Actual material cost comes from posted issue/usage cost; labor from approved time × effective labor rate; travel/other costs require evidence/category.
- Avoid double counting reservation and issue; reservation is not cost.
- Warranty-covered cost remains internal cost but is classified as warranty/non-billable unless policy says otherwise.
- Contract-covered service and out-of-contract charge are distinguished.
- Approval threshold is configurable; creator cannot approve own cost if segregation policy enabled.
- Reversal/correction uses adjustment entry and audit, not overwrite.

## 5. Required screens
Item catalog; warehouse/location; stock on hand; receipt; issue; transfer; count/adjustment; reservation queue; technician custody; material usage/return; low-stock report; stock ledger; service/project cost detail; cost approval queue; estimated-vs-actual report.

## 6. Required API families
`/items`, `/warehouses`, `/stock/receipts`, `/stock/issues`, `/stock/transfers`, `/stock/counts`, `/stock/adjustments`, `/stock/balances`, `/stock/ledger`, `/stock/reservations`, `/service-orders/{id}/materials`, `/service-orders/{id}/costs`, `/cost-approvals`, `/reports/costs`.

## 7. Acceptance tests
- Receipt 10, reserve 4 → on-hand 10, available 6.
- Issue 3 of reserved 4 → on-hand 7, reservation remainder 1 or released by explicit policy; available calculated correctly.
- Return unused 1 → ledger and balance reconcile.
- Transfer 2 between warehouses → total company stock unchanged.
- Duplicate issue request with same idempotency key does not double deduct.
- Reject negative stock without override; override audited.
- Cost report equals approved source cost lines and excludes reservation/draft/rejected lines.
- Reverse posted transaction by compensating entry; original remains visible.
