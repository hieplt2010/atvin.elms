# Stage Gates và điều kiện chuyển bước

## 1. Danh mục gate chuẩn — dùng thống nhất toàn bộ dự án

| Gate | Tên chuẩn | Điều kiện đầu vào | Chủ trì / reviewer | Điều kiện PASS |
|---|---|---|---|---|
| G0 | Initiation & Baseline | Yêu cầu khởi động | PM; chủ dự án xác nhận điểm cần quyết định | Workspace đã audit; mục tiêu/phạm vi/assumption/risks/backlog baseline có trạng thái rõ; không giả định đã có code hoặc test |
| G1 | Business Requirements | G0 PASS | BA soạn; PM duyệt | Actor, use case, workflow, business rules, data, exceptions, permissions và AC có ID; blocker được giải quyết hoặc chuyển thành câu hỏi cần chủ dự án quyết định |
| G2 | Architecture & Design | G1 PASS | Architect soạn; PM duyệt | Thiết kế module/domain/ERD/API/auth/NFR/offline/migration có liên kết yêu cầu; ADR được ghi nhận |
| G3 | Ready for Development | G1 và G2 PASS (G2 có thể N/A có lý do) | PM | Story đủ nhỏ; AC testable; dependency, file ownership, test approach, migration và rollback rõ; không còn điểm Dev phải tự đoán |
| G4 | Implementation Handoff | G3 PASS | Dev bàn giao; PM kiểm tra đầu vào | Code và docs hoàn tất trong phạm vi; build/lint/unit/integration test phù hợp đã chạy; raw command/output/evidence được lưu; known gaps khai báo |
| G5 | QA Verification | G4 PASS | QA độc lập | Test theo AC gồm positive/negative/boundary/role/regression; có môi trường, dữ liệu, lệnh và kết quả; verdict PASS/FAIL/BLOCKED |
| G6 | QC Compliance & Traceability | G4 PASS; chạy độc lập song song với G5 | QC độc lập | Traceability requirement→design→code→test evidence; docs/standards/contracts/migrations/handoff đầy đủ; QC không phụ thuộc verdict QA để kết luận phần QC thuộc phạm vi |
| G7 | Security Review | G4 PASS và threat scope được xác định | Security độc lập | PASS hoặc N/A có lý do; finding có severity, evidence, remediation và retest |
| G8 | Release Readiness | G5 + G6 PASS; G7 PASS/N/A hợp lệ | DevOps cung cấp evidence; PM quyết định | Build artifact, config, migration, backup/restore, rollback, smoke test, release note và phê duyệt release đủ điều kiện |
| G9 | Closure | G8 PASS hoặc bàn giao nội bộ được chấp thuận | PM | Known issues, tài liệu, backlog, decision/risk/handoff log cập nhật; Work Item đóng có evidence |

## 2. Quy tắc QA và QC
- G5 (QA) và G6 (QC) là hai gate độc lập, cùng có đầu vào G4; có thể chạy song song sau khi Dev bàn giao.
- QC không chờ QA PASS để thực hiện audit của QC. QC có thể kiểm tra việc có test evidence, nhưng không thay QA đánh giá kết quả kiểm thử chức năng.
- QA không được kết luận thay QC về traceability, chuẩn tài liệu hay quy trình.
- PM chỉ tổng hợp hai verdict độc lập; không được sửa verdict, gộp hai gate hoặc coi một gate là bằng chứng cho gate còn lại.
- G8 chỉ PASS khi G5 và G6 đều PASS, G7 PASS/N/A hợp lệ, cùng các điều kiện release khác.

## 3. Verdict chuẩn
- `PASS`: đã kiểm tra đầy đủ trong phạm vi và có bằng chứng tái kiểm tra được.
- `FAIL`: phát hiện không phù hợp/lỗi có bằng chứng.
- `BLOCKED`: không thể kiểm tra vì thiếu môi trường, dữ liệu, quyền hoặc đầu vào.
- `N/A`: tiêu chí không áp dụng; phải nêu lý do và PM chấp thuận. Không dùng để che việc chưa kiểm tra.
- `WAIVED`: ngoại lệ được chủ dự án/người có thẩm quyền chấp thuận bằng văn bản, nêu phạm vi, lý do, rủi ro, biện pháp bù và thời hạn. WAIVED không biến FAIL thành PASS.
- Thiếu bằng chứng = `NOT VERIFIED`, không phải PASS.

## 4. Vòng sửa và retest
1. QA/QC/Security FAIL hoặc BLOCKED → PM tạo `BUG-n`/corrective item và ghi liên kết Work Item gốc.
2. Dev sửa đúng phạm vi, cập nhật evidence và chỉ rõ phần ảnh hưởng.
3. QA retest các test fail và regression liên quan; QC retest non-conformity và traceability; Security retest finding bảo mật.
4. PM chờ đầy đủ reviewer cần thiết, cập nhật gate. Không tự đổi verdict và không đóng item nếu còn finding blocker/critical/high.

## 5. Không có gate tự động chỉ nhờ tên file
Gate là quyết định dựa trên evidence trong phiên Codex và trạng thái project-control. Việc tồn tại tài liệu, prompt, cấu hình hoặc báo cáo do chính Agent tạo không tự động chứng minh gate PASS. PM phải kiểm tra lệnh đã thực thi, output thực tế và kết quả của reviewer độc lập.
