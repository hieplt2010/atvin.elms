# ELMS-010C.1 · Báo cáo QA độc lập, xét G5

**Verdict QA: PASS trên mã R2.** Không có phát hiện nào ở mức blocker, critical, high hoặc medium. Có một lần thẻ trình duyệt sập khi chạy tự động, chưa rõ nguyên nhân và không tái hiện (N1). Đây là kết luận QA, không thay cho QC, Security hay quyết định gate của PM.

## 1. Phạm vi và môi trường

- Ngày 29/12/2026, giờ +07. Kết luận dựa trên các lượt R2 từ 22:00 đến 22:17.
- **Mã nguồn:** cây làm việc chưa commit, nền 26957bf. `010C1-R2.sha256` khớp 77/77 lúc 22:00 và 22:17, mã thoát 0.
- **Bản sao thử:** `D:\CLAUDE\elms-verify\qa10c\copy`. Chỉ `src/web/playwright.config.ts` khác R2, vì tôi thêm nơi ghi kết quả JSON.
- **Công cụ:** Windows 11, .NET 10, Node 22.13.0, Edge 159.0.4402.78. TEMP, TMP và LOCALAPPDATA của lượt demo nằm trên D:.
- **Không dùng lại kết quả R1.** Vitest, lint, giao diện và nâng cấp DB đều đã chạy lại trên R2.
- **Sau khi chạy:** không còn tiến trình của `qa10c`, cổng 5080 và 45271 trống. Tôi không sửa tệp dự án và không commit.

## 2. Build và bộ kiểm thử có sẵn (R2)

| Lệnh | Thời điểm | Mã thoát | Kết quả |
|---|---|---|---|
| `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 22:00:57–22:01:07 | 0 | 0 cảnh báo, 0 lỗi |
| `dotnet build ELMS.slnx -c Debug --no-restore -m:1` | 22:01:08–22:01:13 | 0 | 0 cảnh báo, 0 lỗi |
| `scripts\Start-Demo.ps1 -Test` | 22:01:39–22:03:33 | 0 | **E2E 18/18**, 0 bỏ qua, 0 chập chờn |
| `scripts\Test-Restart.ps1` | 22:03:34–22:03:49 | 0 | Phiên đã thu hồi 401, phiên còn hiệu lực 200, đăng nhập mới 200 |
| `npm.cmd test` | 22:03:49–22:04:37 | 0 | **Vitest 30/30**, 4 tệp |
| `npm.cmd run lint` | 22:04:37–22:04:41 | 0 | Đạt |
| `dotnet test ELMS.slnx -c Release --no-build` | 22:04:44–22:05:52 | 0 | **.NET 59/59**, 0 bỏ qua |

### Từng ca E2E trên API thật

Nguồn: `qa10c\e2e.json`.

| # | Tệp | Ca | Kết quả |
|---|---|---|---|
| 1 | admin | TC-010C-01a, 01c, 02a, 02b và R1: quản trị người dùng, vai trò, phạm vi | PASS |
| 2 | branches | AC-M1-07 không truy cập trực tiếp, trường bắt buộc | PASS |
| 3 | branches | AC-M1-08, 09, 10 lọc, phân trang, chi tiết, thoát, đổi phạm vi | PASS |
| 4 | branches | AC-M1-03 phạm vi hợp hai vai trò trên thiết bị nhỏ | PASS |
| 5 | branches | AC-M1-09 tập rỗng | PASS |
| 6 | branches | AC-M1-09 từ chối demo.assigned | PASS |
| 7 | branches | AC-M1-09 từ chối demo.customer | PASS |
| 8 | branches | AC-M1-07 từ chối demo.locked | PASS |
| 9 | branches | AC-M1-07 từ chối demo.inactive | PASS |
| 10 | matrix | Chưa xác thực: danh sách và hai ID thật | PASS |
| 11 | matrix | demo.global: 200, A 200, B 200 | PASS |
| 12 | matrix | demo.a: 200, A 200, B 404 | PASS |
| 13 | matrix | demo.ab: 200, A 200, B 200 | PASS |
| 14 | matrix | demo.empty: 200, A 404, B 404 | PASS |
| 15 | matrix | demo.assigned: 403, 403, 403 | PASS |
| 16 | matrix | demo.customer: 403, 403, 403 | PASS |
| 17 | matrix | AC-M1-07 sai mật khẩu, AC-M1-08 mất kết nối và thử lại | PASS |
| 18 | password | TC-010B-01 tự đổi mật khẩu, thu hồi hai phiên | PASS |

## 3. Kiểm thử do QA tự viết (R2)

Chạy bằng `node <tệp>.mjs` trong `D:\CLAUDE\elms-verify\qa10c`. Mỗi kịch bản dùng DB và cổng riêng.

| Kịch bản | Nội dung | Thời điểm | Mã thoát | Kết quả |
|---|---|---|---|---|
| s1 | C01–C21 | 22:01:39–22:02:00 | 0 | 57/57 |
| s5 | BUG-009 | 22:02:00–22:02:05 | 0 | 16/16 |
| s2 | Biên, mã lỗi, thứ tự lỗi, danh sách, phạm vi, hồi quy | 22:02:06–22:02:22 | 0 | 171/171 |
| s3 | Quyền trên phiên cũ, đồng thời, nhật ký, ngắt kết nối, khởi động lại | 22:06:40–22:08:09 | 0, 0, 0 | 50/50, ba lượt liên tiếp |
| s4 | Nâng cấp DB | 22:04:55–22:05:53 | 0 | 17/17 |
| s6 | Giao diện Edge | 22:09:44–22:17:11 | 0 ở 5 lượt trọn vẹn | 31/31 mỗi lượt. Một lượt bị ngắt không tính (N1) |

Log dùng để kết luận:
- `s1.log`, `s2.log`, `s4.log`, `s5.log`
- `s3-1.log`, `s3-2.log`, `s3-3.log`. Tệp `s3.log` là bản cũ, không dùng.
- `s6-1.log`, `s6-r1.log` đến `s6-r4.log`. Lượt bị ngắt nằm ở `s6-crash.log`.

### C01–C21

Với lệnh ghi bị từ chối, tôi kiểm tra mã lỗi, dữ liệu các bảng nghiệp vụ không đổi và đúng một dòng nhật ký từ chối. Với lệnh ghi thành công, tôi kiểm tra mã trả về và đúng một dòng nhật ký.

| Ca | Kết quả đo được | Kết luận |
|---|---|---|
| C01, C02, C03, C07, C17 | 204 | PASS |
| C04, C05, C06, C08, C09 | 403 grant_exceeds_authority | PASS |
| C10 | 400 branch_unknown và 400 role_unknown | PASS |
| C11 | 403 target_exceeds_authority | PASS |
| C12 | 404, thân giống nhau trừ traceId ở bốn loại đích | PASS |
| C13 | 403 self_grant | PASS |
| C14 | 403 self_role | PASS |
| C15 | 403 forbidden trên các API vai trò và ma trận | PASS |
| C16 | 403 role_exceeds_authority, có đối chứng 204 | PASS |
| C18, C19 | 409 last_global_admin, có đối chứng 204 | PASS |
| C20 | 400 branch_required và 400 scope_required | PASS |
| C21 | 204, người nhận vẫn 403 và access rỗng | PASS |

C16, C18 và C19 cần khóa ủy nhiệm. API không có lệnh đặt khóa này nên tôi chèn trực tiếp vào DB thử.

### BUG-009: khóa quản trị gốc bằng đăng nhập sai thật

Sau 5 lần sai, mật khẩu đúng cũng trả 401.

| Tình huống | Kết quả | Kết luận |
|---|---|---|
| Gốc duy nhất đang khóa: gỡ vai trò, hoặc hạ xuống chi nhánh A | 409 last_global_admin | PASS |
| Gốc duy nhất đang khóa: bỏ `grant.update` hoặc `permission.update` khỏi vai trò gốc | 409 last_global_admin | PASS |
| Đối chứng: bỏ `branch.update`, thêm vai trò cho gốc đang khóa, cấp gốc thứ hai | 204 | PASS |
| Một gốc mở, một gốc khóa: gỡ gốc mở | 409 last_global_admin | PASS |
| Một gốc mở, một gốc khóa: gỡ gốc khóa | 204 | PASS |
| Hai gốc cùng khóa: gỡ một, rồi gỡ gốc cuối | 204, rồi 409 | PASS |
| Khóa đã hết hạn, gốc duy nhất: gỡ | 409 last_global_admin | PASS |

Thời điểm hết khóa được mô phỏng bằng cách sửa `LockoutEnd` trên DB thử, không chờ thời gian thật.

### Các phần khác

- **Thứ tự lỗi:** 401, 400, 403, 404, 409, 413 và 415 đúng thiết kế. Lệnh vượt 30 lượt/phút trả 429; việc đọc và tài khoản khác không bị ảnh hưởng.
- **Danh sách:** phân trang đủ và không trùng, sắp xếp hai chiều. Tham số sai trả 400. Quản trị chi nhánh A chỉ thấy và chỉ đếm tài khoản của A.
- **Tám tài khoản hồi quy:** sáu tài khoản đăng nhập được đều nhận 403 trên 14 API mới. `demo.locked` và `demo.inactive` nhận 401 khi đăng nhập.
- **Quyền trên phiên cũ:** thêm hoặc bỏ quyền có hiệu lực ở lần gọi kế tiếp. Gỡ vai trò đọc cuối trả 403.
- **Hai người cùng version, mỗi lượt:** grants 8/8, vai trò 5/5, chi nhánh 5/5 đều có một 204 và một 409. Hai gốc duy nhất gỡ nhau đồng thời thì còn đúng một.
- **Hoàn tác:** khi cố ý làm hỏng việc ghi nhật ký, cả sáu lệnh ghi trả 500 và dữ liệu không đổi.
- **Ngắt kết nối (RST 0–19 ms):** 213 yêu cầu đã được máy chủ nhận trong ba lượt đều có đúng một dòng nhật ký, dữ liệu khớp nhật ký.
- **Khởi động lại:** dữ liệu, grants, phiên và mật khẩu giữ nguyên.
- **Rò rỉ:** không thấy mật khẩu hoặc token trong DB, WAL, stdout. `Summary` và `ChangesJson` không có tên đăng nhập.

### Giao diện

- **Trạng thái:** đang tải, rỗng, lỗi 500 và thử lại đều đúng ở danh sách người dùng và vai trò.
- **Xem trước:** nội dung thêm, bỏ và lưu ý đúng. Sửa sau khi xem trước thì phải xem lại.
- **409 và mất mạng:** giữ biểu mẫu, khóa nút lưu, cho tải bản mới. Bấm đúp chỉ gửi một lệnh.
- **403:** mất quyền giữa chừng thì xóa dữ liệu đang hiện và cập nhật menu. Người chỉ xem không có lệnh ghi.
- **Không có quyền quản trị:** ba tài khoản thử không thấy menu, mở thẳng đường dẫn thì bị từ chối và không lộ dữ liệu.
- **Bàn phím:** tạo người dùng và lưu ma trận được, có viền tiêu điểm.
- **390 px:** bảy màn hình không tràn ngang, không có điều khiển thiếu nhãn.

### Nâng cấp DB

- 7/7 bản sao DB demo cũ lên 3 migration: sáu từ 2 migration, một từ 1 migration.
- Số dòng giữ nguyên, riêng nhật ký thêm 1 do lượt dò 401. Khóa ngoại và toàn vẹn đạt, sáu dòng ma trận khớp.
- DB tạo mới bằng mã 26957bf cũng nâng cấp đúng, phiên cũ vẫn dùng được.
- Mã băm toàn thư mục 7 DB gốc giống nhau trước và sau lượt thử.

## 4. Kết luận theo AC

| AC | Kết luận | Bằng chứng chính |
|---|---|---|
| AC-IAM-01 | PASS trong phạm vi 010C.1 | s2, s6, E2E 1, 3, 10–16 |
| AC-IAM-02 | PASS trong phạm vi 010C.1 | s1, s2, s3 |
| AC-010C-01 | PASS, trừ hai vế liên kết hồ sơ chuyển sang 010D.1 (DEC-010C-01) | s2, s6, E2E 1 |
| AC-010C-02 | PASS | s3, s6, E2E 1 |
| AC-010C-03 | PASS | s1, s2, s5, E2E 10–16 |
| AC-010C-04 | PASS với danh bạ chi nhánh. Phần F02, F09, F13 chưa thể kiểm | s3 |

**TC-010C-01d: PASS** qua HTTP và giao diện. Tài khoản mới đăng nhập được, access và vai trò rỗng. Bốn API đã thử (`branches`, `branches/{A}`, `users`, `permissions`) đều trả 403. Ca này vẫn chưa có trong E2E của dự án.

## 5. Phát hiện và ghi nhận

**N1 · Chưa phân loại, không chặn.** Thẻ Edge do Playwright điều khiển báo "Target crashed" trong một lượt giao diện khoảng 22:11, ở bước lọc danh sách người dùng.
- Cách thử lại: `node s6.mjs`. Lượt trước đó và bốn lượt sau đều đạt 31/31.
- Chưa xác định do trình duyệt, môi trường hay ứng dụng. Nhật ký Windows tôi xem không có bản ghi giải thích.
- Đề nghị theo dõi, mở lỗi nếu gặp lại.

**N2 · Thông tin.** Lỗi 500 của API được ghi vào Windows Application Event Log của máy chạy. Nên xét khi làm hướng dẫn vận hành.

**Các lần FAIL không tính là lỗi sản phẩm.** Trong quá trình chạy có các phép thử FAIL do kịch bản của tôi:
- s2 và s6: gửi URL chưa mã hóa, chuyển tới đúng trang đang mở, đọc nút trước khi màn hình vẽ lại.
- s3: gửi nội dung trùng bản đang lưu (thiết kế trả 204 và không ghi nhật ký), và so với số lượng cố định.
- s1 và s6: dựng dữ liệu chạm giới hạn 30 lệnh/phút. Với s6 đây là suy luận: hai ca lỗi hết sau khi tôi làm mới bộ giới hạn.

Tôi sửa kịch bản rồi chạy lại trọn vẹn. Vitest ở R1 thoát mã 1 vì 4 lỗi hết giờ khi khởi động và không chạy ca nào. Trên R2 đạt 30/30.

## 6. Phần chưa kiểm

- Liên kết hồ sơ nhân viên (010D.1); quyền trên khách hàng, công việc được giao, cổng khách hàng (F02, F09, F13).
- Trình duyệt ngoài Edge, thiết bị di động thật, trình đọc màn hình.
- Phiên tự hết hạn sau 15 phút và khóa tạm tự hết theo thời gian thật.
- HTTPS, tải lớn, mất điện khi đang ghi.

## 7. Dòng checklist đề nghị PM ghi

> ELMS-010C.1 · QA · Hoàn thành · 29/12/2026 22:17 +07 · PASS trên R2 · .NET 59/59, Vitest 30/30, E2E 18/18, C01–C21 57/57, BUG-009 16/16, hộp đen 171/171, chuỗi quyền và đồng thời 50/50 (3 lượt), giao diện 31/31 (5 lượt trọn vẹn), nâng cấp 17/17 gồm 7/7 bản sao DB · Bằng chứng: `D:\CLAUDE\elms-verify\qa10c` (TIEN_DO.md, e2e.json, log) · Còn theo dõi N1, thẻ Edge sập một lần không tái hiện · Bước tiếp: PM xét G5, nên đưa TC-010C-01d vào E2E.
