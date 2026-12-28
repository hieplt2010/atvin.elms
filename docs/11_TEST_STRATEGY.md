# 11. TEST STRATEGY & QUALITY GATES

## 1. Test pyramid
- Unit tests: Domain rules, state transitions, calculations.
- Application tests: use cases, permissions, validation.
- Integration tests: API + EF Core + SQLite test DB.
- Frontend unit tests: components, services, guards, validators.
- E2E: critical user journeys.
- Manual exploratory: PWA offline/online, camera, GPS, mobile browser.

## 2. Mandatory scenarios
1. Tạo Customer cá nhân và tổ chức.
2. Một Customer có nhiều Site.
3. Một Site có nhiều ElevatorAsset.
4. Một Contract chỉ bao phủ một phần Asset trong Site.
5. Asset do đơn vị khác lắp đặt vẫn tạo được maintenance plan.
6. Tạo kế hoạch và sinh occurrence không trùng.
7. Điều phối và phân công ServiceOrder.
8. Technician không được xem lệnh ngoài phạm vi.
9. Chặn đóng lệnh khi thiếu checklist bắt buộc.
10. Ghi nhận GPS accuracy và ngoại lệ.
11. QR token sai/đã rotate/không có quyền.
12. Offline tạo operation rồi sync online.
13. Gửi lại cùng clientEventId không tạo bản ghi trùng.
14. Conflict được trả rõ ràng.
15. Audit log không chứa secret/PII không cần thiết.
16. Backup/restore DB và file.
17. Lead pipeline, quotation versioning, approval limits and contract lifecycle.
18. Project tasks/milestones, installation punch-list and handover guard.
19. Warranty eligibility, rejection reason and claim history.
20. SLA clock, pause/resume, escalation and business calendar.
21. Warehouse receipt/issue/transfer/reservation/return/adjustment ledger.
22. Negative stock prevention, idempotent issue and reversal transaction.
23. Service material usage, technician custody and unresolved parts close guard.
24. Estimated vs actual cost, approval segregation and no double counting.
25. KPI formulas, filters, drill-down and branch data scope.
26. Seed idempotency, demo reset guard and all end-to-end scenarios.
27. Import preview, row validation, partial error handling and commit safety.

## 3. Additional functional test requirements
- Every use case in `15_FUNCTIONAL_CATALOG.md` has at least one positive and one negative test.
- Every state machine has transition tests including forbidden transitions.
- Every role/data scope has authorization tests.
- Every report/KPI has formula and source reconciliation tests.
- Mock adapters must be tested through the same application use cases as real adapters.

## 4. Definition of Done
- Code format/analyzer pass.
- Backend build pass.
- Frontend build pass.
- Automated tests pass.
- Migration apply được trên DB rỗng và DB phiên bản trước.
- API OpenAPI cập nhật.
- UI có loading/empty/error states.
- Authorization/data scope được test.
- Không có secret trong repo.
- Tài liệu liên quan được cập nhật.
- Có hướng dẫn chạy và demo.

## 5. Quality gates
Không chuyển phase nếu:
- Build lỗi.
- Test critical fail.
- Có lỗi authorization/IDOR mức nghiêm trọng.
- Migration không chạy được.
- Luồng chính chưa có E2E hoặc checklist test thủ công.
