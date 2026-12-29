# E2E lượt 2 · ELMS-010B.1

Trích tự động từ kết quả JSON của Playwright do QA chạy bằng Start-Demo.ps1 -Test trên bản sao khớp mã nguồn, bắt đầu 2026-12-29 10:15:08 +07.

- Đạt: 17. Không đạt: 0. Bỏ qua: 0. Không ổn định: 0.
- Lượt 09:57 trước đó hỏng vì ổ C: đầy (ENOSPC, 10 ca không mở được trình duyệt, 7 ca bỏ qua), không dùng làm bằng chứng.

| Tệp | Ca | Kết quả |
|---|---|---|
| branches.spec.ts | AC-M1-07 không truy cập trực tiếp, kiểm tra trường bắt buộc | passed |
| branches.spec.ts | AC-M1-08,09,10 lọc, phân trang, chi tiết, thoát và đổi phạm vi | passed |
| branches.spec.ts | AC-M1-03 phạm vi hợp hai vai trò trên thiết bị nhỏ | passed |
| branches.spec.ts | AC-M1-09 tập rỗng | passed |
| branches.spec.ts | AC-M1-09 từ chối demo.assigned | passed |
| branches.spec.ts | AC-M1-09 từ chối demo.customer | passed |
| branches.spec.ts | AC-M1-07 từ chối demo.locked | passed |
| branches.spec.ts | AC-M1-07 từ chối demo.inactive | passed |
| matrix.spec.ts | AC-M1-03/09 chưa xác thực · danh sách và hai ID thật | passed |
| matrix.spec.ts | AC-M1-03/09/10 demo.global · danh sách 200, A 200, B 200 | passed |
| matrix.spec.ts | AC-M1-03/09/10 demo.a · danh sách 200, A 200, B 404 | passed |
| matrix.spec.ts | AC-M1-03/09/10 demo.ab · danh sách 200, A 200, B 200 | passed |
| matrix.spec.ts | AC-M1-03/09/10 demo.empty · danh sách 200, A 404, B 404 | passed |
| matrix.spec.ts | AC-M1-03/09/10 demo.assigned · danh sách 403, A 403, B 403 | passed |
| matrix.spec.ts | AC-M1-03/09/10 demo.customer · danh sách 403, A 403, B 403 | passed |
| matrix.spec.ts | AC-M1-07 sai mật khẩu, AC-M1-08 mất kết nối và thử lại | passed |
| password.spec.ts | TC-010B-01 tự đổi, thu hồi hai phiên, kiểm tra mật khẩu cũ và mới | passed |
