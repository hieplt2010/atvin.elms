# 18. KPI & REPORTING CATALOG

## 1. General requirements
- Mỗi KPI phải có tên, mục đích, công thức, đơn vị, kỳ tính, bộ lọc, data scope, nguồn dữ liệu, xử lý null/denominator=0 và test.
- Dashboard không hardcode số liệu. Dữ liệu phải query từ SQLite qua backend.
- Drill-down đến bản ghi nguồn; tổng dashboard và danh sách chi tiết phải đối soát.
- Chỉ hiển thị KPI người dùng có quyền xem.

## 2. Sales
- Lead count theo nguồn/trạng thái/chi nhánh.
- Conversion rate = số opportunity won / số opportunity đã đóng (won + lost) trong kỳ.
- Pipeline value = tổng weighted value của opportunity đang mở.
- Win rate = won / (won + lost); ghi rõ cohort/date rule.
- Quotation aging, approval time, quotation accepted/rejected/expired.

## 3. Project & installation
- Project completion = weighted completed tasks / total planned task weight.
- Milestone on-time rate; overdue tasks; installation defects/punch-list open; handover on-time.

## 4. Asset & warranty
- Installed/managed asset count by status/model/branch/site.
- Warranty expiring in 30/60/90 days; active claims; average claim resolution time.

## 5. Maintenance & service
- PM compliance = occurrences completed within allowed window / occurrences due in period.
- Overdue maintenance count; missed visits.
- SLA response compliance and SLA resolution compliance; clock pause rules must be explicit.
- First-time-fix = service orders resolved in first execution without reopen/follow-up / eligible completed orders.
- Reopen rate; backlog aging; emergency count; average response/resolve duration.

## 6. Warehouse & cost
- On-hand/reserved/available by item/warehouse; low-stock; inventory movement; consumption by project/service/asset.
- Estimated vs actual cost; cost per service order/asset/branch; warranty vs billable cost.
- Stock valuation report must use the single costing method selected in inventory design.

## 7. Technician
- Assigned/completed/overdue orders; on-time completion; first-time-fix; rework/reopen; productive hours; travel hours; workload distribution.
- KPI must avoid unfair scoring from customer no-show, waiting parts, force majeure or approved pauses; exclusions must be explicit.

## 8. Required UI and export
Dashboard cards/charts + filter bar + drill-down table + detail link. Export CSV respects current filters and data scope. For MVP, do not add a separate BI platform; calculate using API/SQLite queries with pagination and indexes.

## 9. Acceptance
- Each KPI has unit tests for formula and boundary conditions.
- Seed/demo scenario changes source transactions and KPI changes accordingly.
- Branch user cannot see global/other-branch figures unless granted.
- KPI definitions are documented in UI help or report catalog.
