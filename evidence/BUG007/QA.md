# QA G5 · BUG-007 (gốc ELMS-010A, AC-M1-11)

## Verdict: PASS
Trên bản sửa, mọi từ chối và đăng xuất mà máy chủ đã nhận đều có đúng 1 dòng nhật ký, kể cả khi ngắt ở 0–19 ms. Mã a19929c mất nhật ký trong cùng phép thử. Không có phát hiện mới. ISSUE-015 đã tái hiện được cơ chế, nhưng chưa kết luận được cho lượt gốc.

## Môi trường
- Ngày 29/12/2026, 11:37–11:41 (+07). Windows 11, Node 22.13.0, .NET 10.
- Bản sao `D:\CLAUDE\elms-verify\clone`. `src` khớp dự án lúc đầu và lúc cuối, `scripts` khớp lúc đầu. Khác biệt duy nhất là `playwright.config.ts` (đường ra JSON).
- Mã đối chứng: `git archive a19929c`, build Release 0 lỗi, 0 cảnh báo.
- Ổ C: còn khoảng 4,6 GB, ổ D: còn khoảng 52 GB.

## 1. Bộ kiểm tra của dự án

| Lệnh | Giờ | Exit | Kết quả |
|---|---|---|---|
| `scripts\Start-Demo.ps1 -Test` | 11:38:57–11:39:56 | 0 | 17/17 đạt, 0 bỏ qua, 0 flaky |
| `scripts\Test-Restart.ps1` | 11:39:56–11:40:13 | 0 | PASS |
| `dotnet test ELMS.slnx -c Release --no-build` | 11:39:01–11:39:27 | 0 | 28/28 |
| `npm.cmd test` | 11:40:13–11:40:30 | 0 | 9/9 |
| `npm.cmd run lint` | 11:40:30–11:40:35 | 0 | Không lỗi |
| Mã a19929c với ca thử mới, lọc `Bug007` | 11:39:00–11:39:28 | 1 | 5 trượt, 2 đạt, đúng như dự kiến |

E2E từng ca, tất cả đạt:
- `branches.spec.ts` (8): AC-M1-07 truy cập trực tiếp; AC-M1-08, 09, 10 lọc, phân trang, chi tiết, thoát; AC-M1-03 hai vai trò; AC-M1-09 tập rỗng; từ chối `demo.assigned`, `demo.customer`, `demo.locked`, `demo.inactive`.
- `matrix.spec.ts` (8): chưa xác thực; `demo.global`, `demo.a`, `demo.ab`, `demo.empty`, `demo.assigned`, `demo.customer`; sai mật khẩu và mất kết nối.
- `password.spec.ts` (1): TC-010B-01.

## 2. Ngắt TCP thật, đối chứng mã cũ
Lệnh `node abort7.mjs`, hai bản chạy song song 11:39:39–11:41:03. Bản mới exit 0, mã cũ exit 1 (5 nhóm trượt).

- Mỗi loại gửi 40 lượt ngắt ở 0–19 ms và 16 lượt ở 30, 60, 120, 300 ms. Khoảng 3/4 là RST, còn lại là FIN.
- "Nhận" là có dòng "Request starting" của ASP.NET Core. Tôi đối chiếu từng RequestId với `TraceId` trong AuditLogs.

Ô dưới đây ghi **nhận / có nhật ký**:

| Loại | Mới, 0–19 ms | Mới, 30–300 ms | Cũ, 0–19 ms | Cũ, 30–300 ms |
|---|---|---|---|---|
| 403 list | 39/39 | 16/16 | 39/**5** | 16/16 |
| 403 detail | 38/38 | 16/16 | 39/**11** | 16/16 |
| 404 ngoài phạm vi | 39/39 | 16/16 | 40/**7** | 16/**15** |
| 401 không token | 39/39 | 16/16 | 40/40 | 16/16 |
| 401 phiên đã thu hồi (detail) | 39/39 | 16/16 | 40/40 | 16/16 |
| Đăng xuất | 37/37, thu hồi 37 phiên | 16/16, thu hồi 16 | 37/**1**, thu hồi 1 | 16/16, thu hồi 16 |
| List được phép | 38/0, đúng mong đợi | 16/0 | 38/0 | 16/0 |
| Detail được phép | 38/0, đúng mong đợi | 16/0 | 36/0 | 16/0 |

- **Bản mới:** 327 từ chối và đăng xuất đã nhận, 327 dòng nhật ký. Không trùng, không có dòng lạc, không có log mức Error.
- Mọi dòng đúng hành động, mã, người, tài nguyên và `ResourceId`. Dòng 401 không gán người.
- **Chưa nhận khác với mất:** ở nhóm 0–19 ms, 1–3 lượt mỗi loại không có "Request starting" dù kết nối đã được chấp nhận. Tôi không tính các lượt này là mất nhật ký.
- Mã cũ còn sinh 5 log Error khi đăng xuất bị ngắt sớm. Bản mới không có.

## 3. Hồi quy phạm vi
`node scope.mjs`, bản mới 11:39:00–11:39:10, exit 0, 15/15. Mã cũ cho kết quả giống hệt, nên không thấy thay đổi hành vi thông thường.

| Ca | Kết quả |
|---|---|
| Ma trận 6 tài khoản: list, A, B, mã sai dạng | Đúng; 15 từ chối, 15 dòng |
| Tổng sau khi lọc quyền, tìm kiếm, phân trang (7 truy vấn) | Đúng; `demo.a` tìm DEMO-B ra tổng 0 |
| Bỏ phân công B của `demo.ab`, cùng token | B 200→404, tổng 2→1 ngay |
| Bỏ vai trò của `demo.a` | 403 ngay |
| Bỏ `branch.read` của GlobalReader | 403 ngay |
| Đăng xuất rồi đăng xuất lần hai | 204, 401; đúng 1 dòng Logout; phiên khác vẫn 200 |
| 8 lệnh đăng xuất đồng thời cùng phiên | Đúng 1 lệnh 204, bảy lệnh 401, thêm 1 dòng Logout |
| Tham số sai với người không có quyền | Vẫn 400 |

Không thấy mật khẩu hoặc token trong DB, WAL, nhật ký và stdout ở `scope.mjs`. Ở `abort7.mjs`, phép dò chỉ kiểm mật khẩu, không kiểm token.

## 4. ISSUE-015 (QA-06)
**Cơ chế Dev nêu tái hiện được. Nguyên nhân của lượt gốc chưa kết luận.** `issue15.mjs` tạm dừng tiến trình API thử, gửi lệnh đổi mật khẩu đúng, ngắt sau 325 ms rồi cho chạy tiếp. Mỗi dòng 3 lượt:

| Máy chủ | Kiểu ngắt | Kết nối nhận | Yêu cầu nhận | Nhật ký | Mật khẩu đổi |
|---|---|---|---|---|---|
| Tạm dừng | RST | 3 | **0** | **0** | 0 |
| Tạm dừng | FIN | 3 | 3 | 3 (từ chối 400) | 0 |
| Bình thường | RST | 3 | 3 | 3 (204) | 3 |
| Bình thường | FIN | 3 | 3 | 3 (204) | 3 |

- Dòng đầu khớp triệu chứng gốc: không nhật ký, mật khẩu không đổi. Yêu cầu chưa tới ứng dụng nên không phải mất nhật ký.
- Lượt gốc chạy khi máy đang tải nặng, nhưng không bật log "Request starting" nên không thể chứng minh.
- Đề xuất PM đóng ISSUE-015 với ghi chú "nguyên nhân khả dĩ, không xác nhận được", hoặc giữ mức theo dõi.

## Phát hiện
- QA-05 (BUG-007): **đã sửa, đạt.**
- Phát hiện mới: không có.

## Chưa kiểm
- Việc hủy truy vấn đếm và phân trang của list được phép: qua HTTP tôi chỉ xác nhận không có dòng nhật ký hay log Error. Bằng chứng truy vấn thật sự dừng là ca .NET của Dev, đạt trong lượt chạy của tôi. Tôi không lặp lại phép đột biến của Dev.
- Ngắt sớm `GET /users/me`. README ghi endpoint này vẫn dừng theo kết nối.
- Ngắt sớm dưới tải CPU cao cho các endpoint chi nhánh.

## Dọn dẹp
- Tôi không sửa tệp nào trong dự án và không commit. Các tiến trình tôi tạo đã dừng, cổng 5080 và 45271 mở lại được lúc 11:41:27.
- Script, log, DB thử và mã đối chứng nằm trong `D:\CLAUDE\elms-verify\qa7`, chỉ có dữ liệu giả lập.

## Dòng checklist đề nghị PM ghi
BUG-007 (ELMS-010A) · QA · hoàn thành 29/12/2026 11:41 · **PASS** · bằng chứng `D:\CLAUDE\elms-verify\qa7\*.log`, `e2e.json` · không có phát hiện mới; ISSUE-015 chờ PM quyết định đóng hay theo dõi.
