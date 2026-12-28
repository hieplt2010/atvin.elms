# 13. ROADMAP & ACCEPTANCE CRITERIA

## Phase 0 – Foundation
- Repo, solution, Angular workspace.
- CI, formatting, health checks, OpenAPI.
- EF Core SQLite, migrations, seed dev.
**Exit:** build/test xanh, app chạy local.

## Phase 1 – Identity & Master Data
- Login, roles, branches, employees.
- Customer, contacts, Site.
- ProductModel, ElevatorAsset, QR.
**Exit:** quản lý được khách hàng/site/asset; data scope có test.

## Phase 2 – Sales & Contract
- Lead/opportunity, quotation.
- Contract, contract items, contract-asset coverage.
**Exit:** hợp đồng thể hiện chính xác tài sản và phạm vi.

## Phase 3 – Project & Installation
- Project, tasks, installation checklist, inspection, handover.
- Tạo asset chính thức sau bàn giao.
**Exit:** trace được từ contract → project → asset.

## Phase 4 – Warranty & Service
- Warranty registration/claim.
- Maintenance plan/occurrences.
- Service orders, assignment, execution, checklist.
**Exit:** bảo trì định kỳ và sửa chữa phát sinh end-to-end.

## Phase 5 – Technician PWA & Offline
- PWA shell, IndexedDB, bootstrap, sync queue.
- QR/GPS, photos, customer confirmation.
**Exit:** demo offline hoàn chỉnh và sync idempotent.

## Phase 6 – Warehouse, Cost & Technician Performance
- Item catalog, warehouses, stock ledger, receipt/issue/transfer/count/reservation/return.
- Material usage from service/project, technician custody.
- Estimated/actual service/project costs, approval and reconciliation.
- Technician KPI and operational reports.
**Exit:** stock ledger reconciles; costs trace to source; KPI formulas tested.

## Phase 7 – Customer Portal, Notification & Reports
- Portal access grants.
- Asset/service history, service request.
- Dashboard KPI cơ bản.
**Exit:** khách hàng chỉ xem tài sản được cấp.

## Phase 8 – Functional completion and end-to-end demo
- Complete every use case in `15_FUNCTIONAL_CATALOG.md`.
- Seed profiles and all E2E scenarios in docs 16 and 20.
- Requirement traceability matrix complete; no static/hardcoded feature masquerading as implemented.
**Exit:** all critical E2E pass, QA/QC independent PASS, PM accepts.

## Acceptance criteria tổng thể
- AC-01: Customer cá nhân/tổ chức tạo/sửa/tìm kiếm được.
- AC-02: Một customer nhiều site.
- AC-03: Một site nhiều asset.
- AC-04: AssetCode unique.
- AC-05: External-installed asset vẫn bảo trì được.
- AC-06: Contract coverage theo asset.
- AC-07: Maintenance plan sinh occurrence không trùng.
- AC-08: Service order có phân công.
- AC-09: Technician chỉ truy cập việc được cấp.
- AC-10: Checklist bắt buộc được kiểm tra server-side.
- AC-11: QR không chứa PII và có thể rotate.
- AC-12: GPS lưu accuracy và timestamp.
- AC-13: Offline operations không mất khi refresh/reopen.
- AC-14: Duplicate sync không tạo dữ liệu trùng.
- AC-15: Conflict hiển thị rõ.
- AC-16: Customer portal scope đúng.
- AC-17: Audit log ghi thao tác trọng yếu.
- AC-18: Backup/restore được kiểm chứng.
- AC-19: Build/test pass.
- AC-20: Có tài liệu cài đặt, vận hành, tài khoản demo và kịch bản nghiệm thu.

## Release checklist
- [ ] Chốt version SDK/package.
- [ ] Review migrations.
- [ ] Kiểm thử role/data scope.
- [ ] Kiểm thử offline trên thiết bị thật.
- [ ] Kiểm thử backup/restore.
- [ ] Cấu hình HTTPS/secrets.
- [ ] Kiểm tra log không lộ PII/token.
- [ ] UAT với kinh doanh, điều phối, kỹ thuật, khách hàng.

## Scope interpretation
Roadmap phase order is delivery sequencing only; it does not remove a function from the agreed product scope. A feature may use mock data/adapters, but all required business behavior must persist in SQLite and be testable.
