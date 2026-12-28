# PROMPT PM-01 — Giao một yêu cầu duy nhất cho PM

PM, hãy tiếp nhận yêu cầu sau và tự điều phối toàn bộ Agent Team theo `AGENTS.md`, `governance/` và Codex runtime. Tôi chỉ muốn làm việc với PM, không muốn tự gọi Agent chuyên môn.

**Yêu cầu:** [MÔ TẢ FEATURE / BUG / THAY ĐỔI / MỤC TIÊU]

Trước hết đối chiếu yêu cầu với `docs/15_FUNCTIONAL_CATALOG.md`–`docs/20_END_TO_END_ACCEPTANCE.md`; nếu là chức năng mới hoặc gap, tạo/cập nhật use case và traceability. Không thu hẹp nghiệp vụ chỉ vì MVP giới hạn công nghệ. Với nguồn ngoài, dùng simulator/seed nhưng vẫn triển khai logic và persistence SQLite thật.

Tự thực hiện: đọc tài liệu và trạng thái; xác định hoặc tạo Work Item ID; phân tích yêu cầu; gọi BA/Architect/Dev/QA/QC/Security/DevOps theo đúng phạm vi; mở gate theo G0-G9; giao việc tuần tự/song song hợp lý; kiểm tra handoff; yêu cầu sửa và retest khi FAIL; cập nhật tài liệu và project-control.

Chỉ báo cáo DONE khi có evidence và các gate bắt buộc PASS. Nếu thiếu bằng chứng, ghi NOT VERIFIED/BLOCKED. Nếu cần quyết định vượt thẩm quyền PM, dừng đúng điểm và hỏi tôi. Không yêu cầu tôi chọn Agent hoặc nhắc lại quy trình.
