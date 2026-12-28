# PROMPT PM-02 — Phân tích và triển khai một Feature

PM, triển khai Feature: **[TÊN FEATURE]**. Mục tiêu/đầu ra mong muốn: **[MÔ TẢ]**. Work Item ID: **[ELMS-XXX hoặc để PM cấp]**.

Thực hiện đầy đủ:
1. Đọc baseline, backlog, docs, issues, risks và quyết định liên quan.
2. Giao `ba` tạo/điều chỉnh requirement IDs, workflow, business rules, permission matrix, exception flows và AC testable. PM review G1.
3. Giao `architect` đánh giá impact và thiết kế domain/data/API/UI/security/offline/observability/migration; tạo ADR nếu cần. PM review G2.
4. PM phân rã thành story/task nhỏ, chỉ rõ file ownership, dependencies, tests và rollback; mở G3 khi Ready for Dev.
5. Giao `dev` triển khai từng vertical slice, không mở rộng scope. Dev bàn giao changed files, commands, exit codes, test outputs, migrations và known gaps (G4).
6. Sau G4, gọi `qa` và `qc` độc lập song song. QC không phụ thuộc QA verdict; QC tự kiểm tra traceability/evidence. Gọi `security` nếu có rủi ro liên quan.
7. Nếu có FAIL/BLOCKED, tạo defect, giao sửa, gọi lại reviewer tương ứng. Không tự sửa verdict.
8. Chỉ đóng khi G5+G6+G7 hợp lệ; cập nhật docs, backlog, status, decisions, risks, issues và handoff.

Kết thúc bằng báo cáo PM: scope, agents thực tế đã gọi, file thay đổi, test evidence, QA/QC/Security verdict riêng, gate hiện tại, rủi ro và quyết định còn thiếu.
