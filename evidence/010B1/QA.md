# QA G5 · ELMS-010B.1 Tự đổi mật khẩu

## Verdict: PASS, kèm 4 phát hiện mức low
Không có lỗi blocker, critical, high hoặc medium. Đạt AC-010B-01, TC-010B-01 và phần áp dụng của AC-IAM-01/02. Lần chạy đầu của bộ thử riêng exit 1 với 5 dòng FAIL. Tôi đã truy nguyên từng dòng ở mục "Các lần FAIL".

## Môi trường
- Ngày 28/12/2026, UTC+07. Windows 11, .NET runtime 10.0.16, Node 22.13.0, Playwright 1.66.1 với Edge.
- Bản clone commit b9e9ad3. Chỉ `playwright.config.ts` khác commit (đổi reporter, có sẵn trước khi tôi nhận).
- Phép thử riêng dùng tiến trình `ELMS.Api.dll` Release thật qua HTTP, cổng ngẫu nhiên, DB SQLite tạm và khóa ngẫu nhiên cho từng nhóm.
- Mã và log thử nằm trong `C:\Users\Administrator\AppData\Local\Temp\claude\s\785202291747\scratchpad\qa`:
  - `api.mjs` là bản đã sửa phép thử, `api-run1.mjs` là bản chạy lần đầu.
  - `ui.mjs`, `probe415.mjs`, `window.log`, `r-race.log`, `r-limits.log`, `r-invalid.log`.
- Kết quả lần đầu, đối chứng sai và `ui.mjs` chỉ in ra màn hình, không có tệp log trong `qa`.

## Lệnh đã chạy
Ba lệnh đầu chạy song song.

| Lệnh | Giờ | Exit | Kết quả |
|---|---|---|---|
| `dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=normal"` (src\server) | 17:20:31–17:20:52 | 0 | 16/16 đạt |
| `npm.cmd test` (src\web) | 17:20:31–17:20:50 | 0 | 7/7 đạt, 2 tệp |
| `npm.cmd run lint` (src\web) | ngay sau `npm test`, không ghi giờ riêng | 0 | Không lỗi |
| `powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test` (LOCALAPPDATA trỏ vào `qa\lad`) | 17:20:31–17:21:30 | 0 | Build 0 cảnh báo, 0 lỗi. E2E 17/17, 0 skipped, 0 flaky (`e2e.json`) |
| `node --no-warnings api.mjs` (lần 1) | 17:22:53–17:23:09 | 1 | 67 kiểm tra, 5 FAIL |
| `node --no-warnings api.mjs --negative` | 17:23:09–17:23:12 | 1 (mong đợi) | 3/5 FAIL đúng chỗ đã tiêm lỗi |
| `node --no-warnings ui.mjs` | 17:23:05–17:23:27 | 0 | 21/21 |
| `node --no-warnings api.mjs --window` | 17:22:53–17:28:04 | 0 | 8/8, gồm chờ hết cửa sổ 5 phút |
| `node --no-warnings api.mjs --only=race` (sau khi sửa phép thử) | 17:25:28–17:25:54 | không ghi riêng | 6/6 |
| `node --no-warnings api.mjs --only=limits` (sau khi sửa phép thử) | 17:25:28–17:25:39 | không ghi riêng | 5/6, còn QA-02 |
| `node --no-warnings api.mjs --only=invalid` | 17:25:28–17:25:46 | không ghi riêng | 38/39, còn QA-01 |
| `node --no-warnings probe415.mjs` | sau 17:25:54, không ghi giờ | không ghi riêng | Xác nhận QA-01 |

### Các lần FAIL
- **Lỗi của phép thử, đã sửa và chạy lại đạt (3 dòng):**
  - Cắt đôi emoji tạo JSON không hợp lệ, API trả 400.
  - Nhóm cạnh tranh gửi hơn 30 lượt đăng nhập/phút tới một API. Vòng 5 và bước tiếp theo nhận 429 của đăng nhập, sinh 2 dòng FAIL. Đã chia ra nhiều API.
- **Hành vi thật của sản phẩm, vẫn FAIL khi chạy lại (2 dòng):** QA-01 và QA-02.

## AC và tình huống

| Tình huống | Quan sát được | Kết quả |
|---|---|---|
| Đổi thành công | 204, thân rỗng, `no-store` | Đạt |
| Thu hồi mọi phiên | Hai phiên đều 401 ở `users/me`; phiên thứ hai 401 ở `branches` và `change-password`. SQLite còn 0 phiên sống | Đạt |
| Tài khoản khác | Phiên và mật khẩu cũ vẫn 200. Hash và SecurityStamp của 7 tài khoản không đổi | Đạt |
| Mật khẩu cũ / bản bị cắt khoảng trắng / bản nguyên | 401 / 401 / 200, giống hệt sau khi khởi động lại API với seed bật | Đạt |
| Phiên sau khởi động lại | Phiên đã thu hồi vẫn 401, phiên người khác 200 | Đạt |
| Sai mật khẩu hiện tại, kể cả dư khoảng trắng | 400 `password_invalid` | Đạt |
| Yếu: 5 ký tự; thiếu hoa, thường, số hoặc ký tự đặc biệt | 400 `password_policy` | Đạt |
| Trùng cũ | 400 `password_unchanged` | Đạt |
| Lệch hoa/thường, khoảng trắng cuối, NFC/NFD | 400 `password_mismatch` | Đạt |
| Trống, toàn khoảng trắng, null, thiếu từng trường, `{}` | 400 `password_required` | Đạt |
| Trường thừa, query thừa, sai kiểu, mảng, JSON hỏng, thân rỗng | 400 `invalid_request` | Đạt |
| Các ca bị từ chối ở trên | Hash không đổi, phiên vẫn 200 | Đạt |
| Không token, token rác, chữ ký sai | 401 `session_invalid`, nhật ký không gán người | Đạt |
| Ngừng làm việc hoặc bị khóa giữa phiên | 401, 401 | Đạt |
| Biên 1024 / 1025 | 1024 đổi và đăng nhập được, sai ký tự cuối thì 401. 1025 ở từng trường: 400 `password_too_long` | Đạt |
| Đúng 6 ký tự; chữ Hán và emoji đủ 1024 đơn vị; tiếng Việt | 204, đăng nhập lại 200 | Đạt |
| Giới hạn 5 lượt/5 phút | 5 lượt chung 3 phiên: 400. Lượt 6 và 7 dữ liệu đúng: 429. Phiên mới cùng tài khoản: 429. Tài khoản khác: 204 | Đạt |
| 429 không gây tác dụng phụ | Phiên và mật khẩu giữ nguyên, có nhật ký 429 | Đạt |
| 12 lượt đồng thời | Đúng 5 lượt 400, 7 lượt 429 | Đạt |
| Hết cửa sổ | Giây 285 còn 429, giây 304 đổi được (204) | Đạt |
| 4 lệnh đổi và 1 đăng nhập cũ đồng thời, 5 vòng | Mỗi vòng đúng một 204, còn lại 401. Hai lượt đăng nhập cũ kịp nhận 200 thì phiên đó sau đấy 401. Chỉ mật khẩu thắng dùng được, một dòng nhật ký đổi | Đạt |
| Lỗi ghi nhật ký (trigger SQLite) | 500. Phiên vẫn 200, mật khẩu mới 401, cũ 200, hash không đổi. Bỏ trigger thì đổi được | Đạt |
| Nhật ký | Một `auth.password.changed` 204 đúng người. Từ chối khớp traceId, status và người ở 31/32 lượt | Đạt, trừ QA-01 |
| Bí mật | Không thấy mật khẩu hoặc token trong DB, WAL, nhật ký, stdout; phản hồi không phản chiếu mật khẩu | Đạt |

**Giao diện, trên Edge thật:**

| Tình huống | Quan sát được | Kết quả |
|---|---|---|
| Chưa đăng nhập, vào `/account/change-password` và `/account` | Về `/login`, không hiện form đổi | Đạt |
| `demo.customer`, `demo.assigned` (không có `branch.read`) | Thấy "Bạn không có quyền xem chi nhánh", mở được liên kết và đổi thành công 204 | Đạt |
| Sau khi đổi | Về `/login` có thông báo, không tự đăng nhập. Trình duyệt thứ hai bị đưa về `/login`. Đăng nhập cũ 401, mới 200 | Đạt |
| Trống, lệch, trùng cũ | Báo lỗi tiếng Việt, không gửi yêu cầu | Đạt |
| Sai hiện tại, yếu, lượt thứ 6 | Báo lỗi tiếng Việt, ở lại trang | Đạt |
| Đang gửi | Nút khóa, nhấn Enter không gửi lặp | Đạt |
| Mất kết nối | Về `/login`, báo chưa xác nhận được kết quả | Đạt |
| Lưu giữ giá trị | Rời trang rồi quay lại thì ô trống. localStorage, sessionStorage và cookie rỗng, console không lộ | Đạt |

**Đối chứng sai:** sau khi đổi thành công, tôi xóa `RevokedAtUtc` và chèn mật khẩu thử vào AuditLogs của DB tạm. Bộ thử báo FAIL ở đúng ba chỗ: phiên cũ trả 200,200,403,400; còn 2 phiên sống; 1 lần lộ bí mật. Như vậy bộ thử phát hiện được lỗi thu hồi phiên và lộ bí mật.

## Phát hiện

**QA-01 · low · Yêu cầu sai Content-Type không có nhật ký từ chối.**
- Tái hiện: POST `/api/v1/auth/change-password` với `Content-Type: text/plain`, có token hợp lệ.
- Kết quả: 415, không có dòng `auth.password.denied`. Không token cũng nhận 415 thay vì 401. Bảy lượt như vậy không tính vào giới hạn 5 lượt.
- Ảnh hưởng: mật khẩu không được kiểm tra và không có gì thay đổi, nên không mở đường dò mật khẩu.
- Nguyên nhân (suy từ mã, chưa gỡ lỗi): định tuyến thay endpoint nên `IsPasswordChange` trả false. `src/server/ELMS.Api/Program.cs:118-119` và `207-208`.

**QA-02 · low · Giới hạn thân 16 KiB mâu thuẫn với giới hạn 1.024 đơn vị mỗi trường.**
- Tái hiện: ba trường đều 1.024 đơn vị, client mã hóa ký tự dạng `\uXXXX` (khoảng 18 KB).
- Kết quả: 413 `invalid_request`, dù từng trường hợp lệ theo README. Giao diện Angular gửi UTF-8, tối đa khoảng 9 KB, nên không gặp.
- Vị trí: `src/server/ELMS.Api/Program.cs:88`. Nên tăng giới hạn hoặc ghi rõ trong README.

**QA-03 · low · Giao diện cắt mật khẩu quá dài mà không báo.**
- Tái hiện: chèn 1.104 ký tự vào ô mật khẩu mới. Ô chỉ giữ 1.024 và không có cảnh báo.
- Ảnh hưởng (suy từ mã, chưa chạy trọn luồng): ô xác nhận có cùng giới hạn nên vẫn khớp và đổi thành công. Ô đăng nhập không có `maxlength`, nên dán lại chuỗi gốc sẽ bị từ chối.
- Vị trí: `src/web/src/app/change-password.ts:29,33,38`. Nên bỏ `maxlength` và báo lỗi quá dài.

**QA-04 · low · Phản hồi 429 không có header `Retry-After`.**
- Không trái AC. Giao diện đã hướng dẫn đợi 5 phút.
- Vị trí: `src/server/ELMS.Api/Program.cs:75-84`.

## Chưa kiểm tra
- Mã 409 `password_conflict`: không xuất hiện trong các vòng cạnh tranh, lệnh thua đều nhận 401. Chưa xác minh nhánh này ở API và giao diện.
- Phiên hết hạn tự nhiên sau 15 phút.
- Mất kết nối sau khi máy chủ đã commit. Chỉ thử trường hợp yêu cầu bị chặn trước khi tới API.
- Môi trường Demo/Production qua HTTPS, trình duyệt ngoài Edge, thiết bị di động thật, trình đọc màn hình, tải lớn.
- Giới hạn lượt thử nằm trong bộ nhớ tiến trình theo README. Tôi không thử việc bộ đếm về 0 khi khởi động lại.
- Security G7 và QC G6 không thuộc phạm vi này.

## Dọn dẹp
- Không ghi gì vào `D:\CLAUDE\ELMS_Codex_Agent_Team`, không commit hoặc push.
- Thư mục `%LOCALAPPDATA%\ELMS\Demo` thật không có mục mới; mục gần nhất lúc 15:29.
- Không còn tiến trình API hoặc `ng serve` của tôi. Cổng 5080 và 45271 đã trống.
- DB tạm còn trong `qa\db-*` và `qa\lad`, chỉ chứa dữ liệu giả lập.
