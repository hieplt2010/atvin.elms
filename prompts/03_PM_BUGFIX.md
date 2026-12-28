# PROMPT PM-03 — Điều phối xử lý Bug/Defect

PM, xử lý lỗi sau: **[MÔ TẢ LỖI]**. Bằng chứng ban đầu: **[LOG / SCREENSHOT / STEPS / BUG-ID]**.

1. Tạo hoặc liên kết `BUG-n` với Work Item gốc; không tự kết luận nguyên nhân.
2. Giao `dev`/`architect` điều tra theo read-only trước nếu nguyên nhân chưa rõ; yêu cầu reproduction, root cause, impact và phương án.
3. PM duyệt phương án nếu ảnh hưởng schema/API/data/security/scope. Sau đó giao Dev fix với phạm vi file rõ.
4. Dev cung cấp regression test và lệnh thực thi; không xóa test hoặc làm yếu assertion để né lỗi.
5. Giao QA retest lỗi gốc + regression liên quan; QC kiểm tra traceability/change documentation; Security retest nếu có ảnh hưởng.
6. Nếu FAIL/BLOCKED, lặp vòng sửa–retest; nếu không thể tái hiện, ghi rõ môi trường và giới hạn, không tự đánh dấu PASS.
7. PM cập nhật issue, status, handoff và đóng bug khi reviewer tương ứng PASS.
