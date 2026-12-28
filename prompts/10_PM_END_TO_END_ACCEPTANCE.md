# PROMPT PM-10 — Điều phối nghiệm thu end-to-end

PM, hãy điều phối QA, QC, Security và DevOps thực hiện nghiệm thu theo `docs/20_END_TO_END_ACCEPTANCE.md`. Dev chỉ được gọi để sửa lỗi đã được ghi nhận, không được tự xác nhận lỗi đã hết.

Yêu cầu:
1. Xác nhận môi trường, DB migration, seed profile và phiên bản build.
2. Chạy E2E-01 đến E2E-11; ghi rõ lệnh, exit code, log/evidence và dữ liệu test.
3. Kiểm tra business state, stock ledger, cost reconciliation, KPI drill-down và authorization/data scope.
4. Kiểm tra PWA offline/online, duplicate sync và conflict.
5. QA kết luận chức năng; QC đối chiếu requirement traceability; Security kết luận security findings; DevOps kiểm tra backup/restore và deploy readiness.
6. FAIL/BLOCKED phải tạo defect, giao Dev, retest bởi Agent kiểm tra ban đầu.
7. Không bỏ qua kịch bản; nếu không thể chạy, ghi NOT RUN/BLOCKED và lý do.
8. PM chỉ đưa ra release recommendation khi evidence đầy đủ; quyết định release cuối cùng theo quyền chủ dự án.
