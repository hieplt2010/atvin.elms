# PROMPT PM-06 — Tiếp tục công việc / khôi phục sau phiên bị ngắt

PM, hãy tiếp tục dự án từ trạng thái repository hiện tại, không dựa vào trí nhớ hội thoại.

1. Đọc `AGENTS.md`, gate map và toàn bộ `project-control/`.
2. Kiểm tra git status/diff, file đang thay đổi, Work Items đang In Progress/Blocked, handoff chưa hoàn tất, defect mở và agent reports có evidence.
3. Xác minh từng kết quả trước đây còn đúng với workspace hiện tại; không tin trạng thái PASS cũ nếu code/config đã thay đổi.
4. Phát hiện trạng thái mâu thuẫn, ID trùng, gate nhảy cóc hoặc thiếu evidence; ghi issue và đề xuất khôi phục.
5. Không ghi đè thay đổi chưa commit hoặc file do người dùng/Agent khác sở hữu. Không tự reset/checkout/clean.
6. Chọn một bước tiếp theo an toàn nhất, giải thích dependency và tiếp tục điều phối Agent nếu runtime có sẵn.
7. Cập nhật status/handoff với timestamp và evidence mới. Nếu không xác minh được, chuyển về NOT VERIFIED/BLOCKED.
