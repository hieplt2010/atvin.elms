# Chuẩn bằng chứng và nghiệm thu

Mọi handoff/verdict phải có tối thiểu:
1. Work Item ID, Agent, thời điểm, gate và phạm vi kiểm tra.
2. Danh sách tài liệu/file/commit đã xem hoặc sửa; nêu rõ file/line/symbol khi có thể.
3. Command thực thi nguyên văn, môi trường/version, exit code và output tóm tắt.
4. Test case ID liên kết requirement ID và kết quả từng test; test không chạy phải ghi NOT RUN + lý do.
5. Findings theo severity, reproduction, expected/actual, evidence và owner xử lý.
6. Known limitations, assumptions, dependency và câu hỏi mở.
7. Verdict: PASS/FAIL/BLOCKED/N/A/WAIVED đúng định nghĩa.

## Không chấp nhận
- “Build thành công” nếu không có command/exit code/output.
- “Đã test” nếu chỉ đọc code hoặc viết test nhưng chưa chạy.
- “QA PASS” do Dev tự ghi.
- “QC PASS” do PM tự suy ra từ QA report.
- “Agent đã chạy” nếu không có subagent execution result trong Codex session.
- “Release ready” khi thiếu backup/restore/rollback evidence hoặc gate G5/G6/G7.

## Nghiệm thu PM
PM tổng hợp evidence và chịu trách nhiệm final delivery; không được sửa verdict chuyên môn. Nếu chủ dự án chấp thuận ngoại lệ, ghi WAIVED với approver, lý do, risk, expiry và compensating control.
