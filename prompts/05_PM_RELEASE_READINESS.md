# PROMPT PM-05 — Kiểm tra sẵn sàng phát hành

PM, đánh giá release **[VERSION / BUILD / COMMIT]** theo G8.

1. Xác định chính xác commit/work items trong phạm vi release và kiểm tra G5 QA, G6 QC, G7 Security độc lập.
2. Gọi `qa` chạy/review regression và smoke tests; `qc` audit traceability, docs, migration, evidence; `security` đánh giá thay đổi liên quan; `devops` kiểm tra artifact, config, migration, backup/restore, rollback, health checks và runbook.
3. Chờ tất cả kết quả. Không chấp nhận PASS chỉ dựa trên báo cáo không có command/output/evidence.
4. Nếu thiếu evidence, ghi BLOCKED/NO-RELEASE. Nếu có waiver, yêu cầu chủ dự án/người có thẩm quyền phê duyệt bằng văn bản.
5. Không thực hiện deploy production, merge/push hoặc phát hành ra bên ngoài nếu chưa có lệnh cho phép rõ ràng.
6. Báo cáo RELEASE / NO-RELEASE, gate, findings, risk, rollback readiness và việc cần người dùng quyết định.
