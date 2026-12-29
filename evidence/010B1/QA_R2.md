# QA G5 lượt 2 · ELMS-010B.1 (chạy lại trên ổ D:)

## Verdict: PASS
BUG-003, BUG-005 và BUG-006 đạt trên mã hiện tại. Đối chứng cho kết quả ngược lại đúng ở từng lỗi. Còn hai điểm PM cần biết:
- **QA-05 (lỗi có từ trước):** `GET /branches` bị 403 rồi ngắt sớm thì mất nhật ký. Lần sửa này không gây ra lỗi đó.
- **QA-06 (chưa giải thích được):** 1 lượt đổi mật khẩu bị ngắt không để lại dòng nhật ký nào. Tôi không tái hiện được.

## Môi trường
- Ngày 29/12/2026, 10:13–10:51 (UTC+07). Windows 11, Node 22.13.0, .NET 10, Edge 159.0.4402.78.
- Bản sao thử là `D:\CLAUDE\elms-verify\clone`. `src` và `scripts` khớp dự án khi đối chiếu lại lúc 10:51, trừ `playwright.config.ts` đã đổi đường ra JSON.
- Ổ C: còn 647 MB lúc đầu và 716 MB lúc cuối. Ổ D: còn khoảng 54 GB.
- Lượt E2E 09:57 hỏng do môi trường. Theo PM là 10 ca thất bại, 7 ca bỏ qua vì ENOSPC. Lượt đó không phải bằng chứng về sản phẩm.

## Bộ kiểm tra của dự án

| Lệnh | Giờ | Exit | Kết quả |
|---|---|---|---|
| `scripts\Start-Demo.ps1 -Test` | 10:13:31–10:15:57 | 0 | 17/17 đạt, 0 bỏ qua, 0 flaky |
| `scripts\Test-Restart.ps1` | 10:15:58–10:16:21 | 0 | PASS |
| `dotnet test ELMS.slnx -c Release --no-build` | 10:16:21–10:17:30 | 0 | 21/21 |
| `npm.cmd test` | 10:17:30–10:18:43 | 0 | 9/9 |
| `npm.cmd run lint` | 10:18:44–10:18:57 | 0 | Không lỗi |

E2E từng ca, tất cả đạt:
- `branches.spec.ts` (8): AC-M1-07 truy cập trực tiếp và trường bắt buộc; AC-M1-08, 09, 10 lọc, phân trang, chi tiết; AC-M1-03 hai vai trò trên thiết bị nhỏ; AC-M1-09 tập rỗng; từ chối `demo.assigned`, `demo.customer`, `demo.locked`, `demo.inactive`.
- `matrix.spec.ts` (8): chưa xác thực; `demo.global`, `demo.a`, `demo.ab`, `demo.empty`, `demo.assigned`, `demo.customer`; sai mật khẩu và mất kết nối.
- `password.spec.ts` (1): TC-010B-01.

## BUG-003: nhật ký khi sai Content-Type hoặc ngắt sớm
**415 qua HTTP thật** (`p415.mjs`): 9/9 biến thể có đúng 1 dòng `auth.password.denied` 415, đúng traceId và đúng người. Các biến thể gồm bốn kiểu Content-Type, gạch chéo cuối, chữ hoa, `%2D`, không token và token rác. Mã cũ chỉ đạt 1/9.

**Ngắt bằng TCP thật, RST và FIN, 12 mốc từ 0 ms đến 1,2 lần thời gian đăng nhập** (`abort.mjs`):

| Phép thử | Mã mới (`abort-new2.log`, 10:38–10:41, exit 0) | Mã cũ (`abort-old.log`, exit 1) |
|---|---|---|
| Đăng nhập sai, 48 lượt | Identity tính 46, nhật ký 46 | Identity 46, nhật ký 7 |
| Đăng nhập đúng, 48 lượt | 46 phiên, 46 dòng | 20 phiên, 20 dòng |
| Đổi sai, 60 lượt | 60 dòng 400, không đổi nhầm | 17 dòng |
| Đổi đúng, 48 lượt | 34 lượt hoàn tất, mỗi lượt 1 dòng 204 và thu hồi hết phiên; 14 lượt không đổi | 4 lượt hoàn tất |
| traceId trùng | 0 trên 283 dòng | 0 trên 126 dòng |

- Trong 14 lượt không đổi, 13 lượt có 1 dòng 400. Lượt còn lại ngắt ở 1 ms và không có dòng nào, có thể chưa tới máy chủ.
- Thêm 192 lượt đổi đúng rồi ngắt khi CPU bị ép tải (`stress-new.log`): 192/192 có đúng 1 dòng khớp kết quả thật.

**Lượt ngắt đầu tiên của tôi báo 1 FAIL** (`abort-new.log`, exit 1), khi máy còn chạy `dotnet test` song song. Có 6 lượt lệch:
- Tiêu chí ban đầu của tôi quá chặt: nó coi "không đổi kèm 1 dòng 400" là sai. Dòng 400 này là kết quả đúng khi máy chủ chưa đọc hết thân yêu cầu. Tôi đã sửa tiêu chí rồi chạy lại.
- Một lượt không thuộc trường hợp trên, xem QA-06.

## BUG-005: giao diện trên Edge thật
`ui2.mjs`: mã mới 6/6, exit 0. Giao diện cũ trượt 4/6.
- Chèn 1.025 ký tự vào từng ô: không cắt, báo "Mỗi trường tối đa 1.024 ký tự.", gửi 0 yêu cầu.
- Đúng 1.024 ký tự: đổi 204. Đăng nhập thiếu 1 ký tự 401, đủ ký tự 200.
- 409 giả lập: về `/login`, báo "Mật khẩu chưa được đổi…", gửi đúng 1 lần. Mật khẩu cũ vẫn dùng được.
- Tôi chèn văn bản bằng Playwright `insertText`, không dùng Ctrl+V để tránh ghi vào clipboard của người dùng.

## BUG-006 và đối chứng bằng bộ .NET
- Bỏ điều kiện so `SecurityStamp` khi đăng nhập: 2/9 ca `PasswordTests` trượt, gồm ca BUG-006 (nhận 200 thay vì 401) và ca đồng thời. Ca thử mới bắt đúng lỗi.
- Chạy ca thử mới trên mã `b9e9ad3`: đúng 3 ca BUG-003 trượt, 6 ca còn lại đạt.

## Hồi quy
- API (`api.mjs`): 70/71, exit 1. Ca trượt duy nhất là QA-02: ba trường 1.024 ký tự viết dạng `\uXXXX` vượt 16 KiB nên nhận 413. Hành vi này đã ghi trong docs\24.
- Giao diện (`ui.mjs`): 21/21, exit 0.
- Không lộ mật khẩu hay token trong DB, WAL, nhật ký và stdout ở các lần dò.

## Phát hiện

| Mã | Mức đề xuất | Trạng thái |
|---|---|---|
| QA-01 (BUG-003) | – | Đã sửa, đạt |
| QA-02 (413 khi dùng `\uXXXX`) | low | Giữ nguyên, đã có tài liệu |
| QA-03 (BUG-005) | – | Đã sửa, đạt |
| QA-04 (429 không có `Retry-After`) | low | Vẫn mở |
| **QA-05** | medium | Mới ghi nhận, có từ trước |
| **QA-06** | theo dõi | Chưa rõ nguyên nhân |

**QA-05: từ chối 403 rồi ngắt sớm không có nhật ký, trái AC-M1-11.**
- Tái hiện: đăng nhập `demo.customer`, gửi `GET /api/v1/branches`, ngắt RST sau 0–19 ms. Mã mới ghi 5/40 dòng, mã cũ 0/40.
- `GET /branches/{id}` cũng bị, đã thử với truy vấn quyền làm chậm: ngắt ở 5 ms, mã mới 0/10, mã cũ 1/10.
- Khi ngắt muộn, từ 45 ms trở đi với `/branches`, cả hai bản ghi đủ 10/10.
- Nguyên nhân theo đọc mã: hai endpoint này vẫn truyền token hủy theo kết nối vào truy vấn quyền, và bộ bắt lỗi bỏ qua yêu cầu đã ngắt.
- Lần sửa này không làm nặng hơn. Riêng 401 không token đã tốt lên: 40/40 so với 34/40 ở mã cũ.
- Người gọi không nhận được phản hồi nên không lộ dữ liệu. Đề xuất mở lỗi riêng cho M1, không chặn 010B.1.

**QA-06: một lượt đổi đúng, ngắt sau 325 ms, không có dòng nào và mật khẩu không đổi.**
- Xảy ra khoảng 10:32 trong lượt đầu (DB `db-zh0eWX`, giữa dòng 202 và 203).
- Dữ liệu vẫn nhất quán. Giả thuyết: RST tới trước khi máy chủ đọc yêu cầu. Tôi chưa chứng minh được.
- Không gặp lại trong 228 lượt sau có mốc ngắt từ 5 ms (36 lượt ở `abort-new2` và 192 lượt ép tải).

**Ghi nhận thêm:** `POST /auth/login` sai Content-Type nhận 415 và không có nhật ký, ở cả hai bản. Yêu cầu chưa tới bước xác thực; PM/BA quyết định có cần ghi không.

## Hai hành vi mới
Đã quan sát thật, không thấy trái AC:
- Đổi đúng rồi ngắt vẫn hoàn tất, kèm nhật ký và thu hồi phiên.
- Đăng nhập đúng rồi ngắt để lại phiên có nhật ký 200. Theo mã, phiên hết hạn sau 15 phút.

## Chưa kiểm
- 409 từ máy chủ qua HTTP thật. Hiện chỉ có ca .NET và 409 giả lập trên Edge.
- Ngắt sớm khi đăng xuất. Endpoint này vẫn hủy theo kết nối.
- Hết cửa sổ giới hạn 5 phút: không chạy lại ở lượt này.

## Dọn dẹp và tệp
- Tôi không sửa tệp nào trong dự án và không commit. Cổng 5080 và 45271 đã trống.
- Script, log, DB thử, mã cũ và bản đột biến nằm trong `D:\CLAUDE\elms-verify\qa`, chỉ có dữ liệu giả lập. `qa\old\src\web\node_modules` là bản sao, xóa được.

## Dòng checklist đề nghị PM ghi
ELMS-010B.1 · QA · hoàn thành 29/12/2026 10:51 · **PASS** · bằng chứng `D:\CLAUDE\elms-verify\qa\*.log`, `e2e.json` · còn mở QA-04, QA-05, theo dõi QA-06.
