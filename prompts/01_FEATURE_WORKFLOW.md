# Prompt thực hiện một Feature theo gate

PM, hãy xử lý Work Item `[ELMS-XXX]` theo quy trình chuẩn:
- Đọc Work Item, tài liệu liên quan và project-control.
- Nếu yêu cầu chưa đủ, ủy nhiệm `ba` bổ sung phân tích; không cho Dev đoán nghiệp vụ.
- Khi G1 PASS, ủy nhiệm `architect` đánh giá thiết kế/ADR/ERD/API nếu có ảnh hưởng kỹ thuật.
- Chỉ sau G2/G3 PASS mới giao `dev` triển khai.
- Sau handoff của Dev, gọi độc lập `qa` và `qc`; gọi `security` nếu có dữ liệu cá nhân, auth, phân quyền, upload, QR, API công khai hoặc thay đổi bảo mật.
- Yêu cầu mọi Agent trả lời theo `governance/04_HANDOFF_TEMPLATE.md`.
- Nếu QA/QC/Security FAIL hoặc BLOCKED, tạo corrective work item, không đóng gate.
- PM tổng hợp bằng chứng, quyết định gate và cập nhật trạng thái.

Không bỏ qua bước nào chỉ vì thay đổi nhỏ; có thể ghi N/A với lý do và PM phê duyệt.
