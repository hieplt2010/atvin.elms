# 04. DATABASE DESIGN – SQLITE + EF CORE

## 1. Nguyên tắc
- EF Core Code First, migrations được commit vào Git.
- SQLite provider: `Microsoft.EntityFrameworkCore.Sqlite`.
- Một DbContext ban đầu có thể dùng chung, nhưng cấu hình entity theo module.
- Tách configuration classes: `IEntityTypeConfiguration<T>`.
- Tên bảng số ít hoặc PascalCase phải thống nhất; khuyến nghị snake_case.
- Mọi FK có index.
- Unique constraints cho mã nghiệp vụ.

## 2. MVP tables
### Identity & Organization
`users`, `roles`, `user_roles`, `branches`, `departments`, `teams`, `employees`, `employee_assignments`.

### Customer & Site
`customers`, `customer_contacts`, `sites`, `site_contacts`.

### Asset
`product_models`, `elevator_assets`, `asset_status_histories`, `asset_location_histories`, `asset_ownership_histories`.

### Sales & Contract
`leads`, `opportunities`, `quotations`, `quotation_items`, `contracts`, `contract_items`, `contract_assets`, `service_agreements`, `service_agreement_assets`.

### Project & Installation
`projects`, `project_tasks`, `installation_orders`, `installation_inspections`, `handover_records`.

### Warranty & Service
`warranty_policies`, `warranty_registrations`, `warranty_claims`, `maintenance_plans`, `maintenance_occurrences`, `service_orders`, `service_order_assets`, `service_assignments`, `service_executions`, `checklist_template_versions`, `checklist_items`, `checklist_results`.

### Warehouse, spare parts & cost
`items`, `item_categories`, `units_of_measure`, `warehouses`, `warehouse_locations`, `stock_documents`, `stock_document_lines`, `stock_transactions`, `stock_reservations`, `technician_stock_custody`, `material_usages`, `labor_rates`, `expense_categories`, `service_costs`, `cost_approvals`.

### CRM, project and operations extensions
`lead_activities`, `surveys`, `survey_checklist_results`, `quotation_versions`, `quotation_approvals`, `contract_amendments`, `project_milestones`, `project_risks`, `project_issues`, `installation_tasks`, `installation_materials`, `punch_list_items`, `warranty_policies`, `warranty_claim_activities`, `repair_requests`, `service_sla_policies`, `service_order_events`, `technician_availability`, `technician_skills`, `checklist_template_items`.

### Cross-cutting
`attachments`, `audit_logs`, `status_histories`, `notifications`, `notification_outbox`, `customer_portal_accounts`, `customer_portal_grants`, `sync_batches`, `sync_operations`, `import_jobs`, `import_errors`, `number_sequences`, `system_settings`, `approval_requests`.

## 3. Common columns
```text
id TEXT PRIMARY KEY
created_at_utc TEXT NOT NULL
created_by TEXT NULL
updated_at_utc TEXT NULL
updated_by TEXT NULL
is_deleted INTEGER NOT NULL DEFAULT 0  -- only where soft-delete is justified
```
Use ISO-8601 UTC timestamps consistently. GUIDs stored as canonical strings for portability, or use provider-supported GUID mapping consistently.

## 4. Key constraints and indexes
- `customers.customer_code` UNIQUE.
- `sites.site_code` UNIQUE.
- `product_models.product_code` UNIQUE.
- `elevator_assets.asset_code` UNIQUE.
- `elevator_assets.serial_number` indexed; unique only if manufacturer guarantees global uniqueness.
- `contracts.contract_no` UNIQUE.
- `service_orders.order_no` UNIQUE.
- Index all foreign keys.
- Composite index `(status, planned_start_utc)` on service_orders.
- Composite index `(site_id, current_status)` on elevator_assets.
- Composite index `(customer_id, status)` on contracts.
- Unique `(service_agreement_id, elevator_asset_id)` on service_agreement_assets.
- Unique `(contract_item_id, elevator_asset_id)` on contract_assets.

## 5. Referential delete behavior
- Master records referenced by operational history: Restrict.
- Dependent detail rows with no independent lifecycle: Cascade only where safe.
- Audit/history: never cascade-delete because parent is removed.
- Use soft delete for customer/site only when legally and operationally acceptable; inactive status is often preferable.

## 6. EF Core setup
Packages:
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef
```
Commands:
```bash
dotnet ef migrations add InitialCreate --project backend/src/ELMS.Infrastructure --startup-project backend/src/ELMS.Api
dotnet ef database update --project backend/src/ELMS.Infrastructure --startup-project backend/src/ELMS.Api
```
The exact project flags may be adjusted to the chosen design-time DbContext factory.

## 7. SQLite operational settings
- `PRAGMA foreign_keys = ON`.
- Evaluate `journal_mode=WAL` for local disk deployments.
- Set busy timeout.
- Keep write transactions short.
- Back up using SQLite online backup API or a safe consistent snapshot; do not blindly copy an active DB file without considering WAL files.
- Never place the DB file on a shared network folder for concurrent application instances.

## 8. Migration discipline
1. Change entity/configuration.
2. Generate migration.
3. Inspect generated SQL and constraints.
4. Run migration against empty DB.
5. Run migration against previous-version fixture DB.
6. Run integration tests.
7. Update this document and seed data if needed.
8. Do not edit an already-applied production migration; add a new migration.

## 9. Ledger and costing constraints
- `stock_transactions` là append-only; không update/delete giao dịch đã post. Sai sót dùng reversal/adjustment transaction.
- Stock balance phải có thể đối soát từ ledger; reservation tách biệt on-hand.
- Chọn một costing method (moving average hoặc standard cost) trước khi code; ghi ADR và test rounding.
- Service cost actual phải tham chiếu source (issue/labor/expense) và không cộng reservation/draft/rejected.
- Index theo item+warehouse+occurred_at, source_type+source_id, status+due date, branch+created_at.

## 10. Future portability
- Avoid SQLite-only data types/functions in domain logic.
- Avoid provider-specific raw SQL except isolated Infrastructure adapters.
- Use decimal mapping with tests; SQLite does not enforce fixed precision like server RDBMS.
- Use explicit transactions and test concurrency.
- Before switching DB, review case sensitivity, date/time, decimal, GUID, collation, generated keys and concurrency behavior.
