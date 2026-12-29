# G7 lượt 2 · ELMS-010B.1 · Kiểm tra lại BUG-003

**Verdict: PASS.** F-01 và F-02 đã khắc phục. **Đóng được ngoại lệ F-01 của G7 cho ELMS-010A.** Không có phát hiện mới mức Trung bình trở lên. Có 2 phát hiện mới mức Thấp và 2 mức Thông tin, không chặn G7.

Security độc lập, ngày 29/12/2026, 10:12–10:35 UTC+07. Không sửa dự án.

## Điều kiện đo

- **Số đo trên ổ C: đã bỏ.** Ổ C: đầy từ khoảng 09:57. Mọi số đo dưới đây lấy lại trên `D:\CLAUDE\elms-verify\sec`, với TEMP/TMP đặt tại đó. Log của các API được quét trong r2 không có lỗi đầy đĩa.
- Mã mới chép từ dự án, khớp từng tệp cả trước khi build và sau khi đo. Mã cũ lấy từ commit b9e9ad3. Cả hai do tôi tự build. SHA-256 của `ELMS.Api.dll`: mới 99f5bb0a…, cũ 530367a2….
- QA và QC chạy cùng lúc nên máy chậm. Độ trễ chỉ dùng để so sánh tương đối.

## Số đo chính: ngắt kết nối

Mỗi mốc 5 lần, chờ nhật ký ngừng tăng rồi mới đếm. "Lượt nhận" suy ra từ số lượt còn lại của giới hạn 5/5 phút. Mỗi ô ghi kết quả đóng thường / đóng RST.

| Ngắt sau | Login sai: đếm → nhật ký (mới) | Login sai (cũ) | Đổi mk sai: lượt nhận → nhật ký (mới) | Đổi mk sai (cũ) |
|---|---|---|---|---|
| 15 ms | 5→5 / 4→4 | 3→0 / 4→0 | 5→5 / 5→5 | 3→0 / 2→0 |
| 30 ms | 5→5 / 5→5 | 4→0 / 5→0 | 5→5 / 5→5 | 5→0 / 5→0 |
| 50 ms | 5→5 / 5→5 | 3→0 / 3→0 | 5→5 / 5→5 | 5→0 / 5→0 |
| 70 ms | 5→5 / 5→5 | 5→0 / 5→0 | 5→5 / 5→5 | 5→0 / 4→0 |
| 100 ms | 5→5 / 5→5 | 5→0 / 5→0 | 5→5 / 5→5 | 5→0 / 5→1 |

Ca 4→4: một yêu cầu bị ngắt trước khi đọc xong thân, nên mật khẩu chưa được kiểm tra.

## Lệnh

Node 22.13.0, .NET SDK 10.0.401, chạy trong `D:\CLAUDE\elms-verify\sec`.

| Lệnh | Giờ +07 | Exit | Kết quả |
|---|---|---|---|
| `dotnet build ELMS.slnx -c Release --no-restore -m:1`, mã cũ và mới | xong 10:12:31 | không ghi riêng | 0 lỗi, 0 cảnh báo ở cả hai |
| `node r2.cjs`, mã mới | 10:12:53–10:17:02 | không ghi riêng | Mọi ca đạt trừ F02, do đếm quá sớm. Thay bằng r3 |
| `node r2.cjs abort orphan flood`, mã cũ | 10:17:03–10:19:53 | không ghi riêng | Đối chứng: F01, F02 thất bại như dự kiến |
| `node r3.cjs`, lần 1 | 10:20:29–10:21:27 | 1 | 25/25 có nhật ký ở mỗi kiểu ngắt. Điều kiện F02 của script trừ trùng, đã sửa |
| `node r3.cjs`, mã mới | 10:21:48–10:22:49 | **0** | Bảng trên |
| `node r3.cjs`, mã cũ | 10:22:49–10:23:48 | 1 | Đối chứng thất bại như dự kiến |
| `ng build` | bắt đầu 10:23:54 | 0 | Có giao diện mới để thử Edge |
| `npm audit` | 10:25:09 | 0 | 0 lỗ hổng |
| `dotnet package list --vulnerable --include-transitive` | 10:25:24 | 0 | Không có gói có lỗ hổng |
| `node g7.cjs`, 12 API cùng lúc | 10:25:58–10:28:04 | **1** | 4 mục lỗi khi máy quá tải, xem bên dưới |
| `node g7b.cjs` | 10:28:10–10:29:41 | 0 | Đạt, gồm Edge |
| `dotnet test -c Release --no-build` | 10:29:48–10:30:34 | 0 | Passed 21, Failed 0, Skipped 0 |
| `node g7.cjs dual`, `revoke`, `abort`, chạy riêng | 10:30:57–10:31:46 | 0, 0, 0 | Đạt |
| `node dual.cjs`, cũ và mới song song | 10:31:51–10:33:12 | không ghi riêng | So tranh khóa ghi, xem bên dưới |
| `node starve.cjs` 0/60/60/150 | 10:33:29–10:34:43 | 0 (lần cuối) | Xem hạn chế (b) |

**Về lượt exit 1 của `g7.cjs`:**
- Cặp đổi mật khẩu đồng thời có lỗi 500. Chạy riêng: 12/12 cặp là 204 + 401.
- Khi cố ý gây quá tải, cả mã cũ và mới đều trả 500, lệnh chậm nhất 5,8–7,8 giây. Điều này phù hợp với hạn chờ khóa SQLite 5 giây. Trong 8 lượt chạy xong, không cặp nào có hai lệnh cùng thành công hoặc sai mật khẩu hiện hành. Một số lượt khác dừng vì đăng nhập chuẩn bị trả 500.
- Phần `abort` và `revoke` chạy riêng đều đạt. Phần `evade` không chạy riêng, nhưng E1–E5 của `g7b.cjs` đo cùng nội dung.
- Kết luận: do tải và SQLite, không thấy dấu hiệu do bản sửa.

## Hồi quy

| Tình huống | Kết quả |
|---|---|
| Lỗi ghi nhật ký thành công, giữ kết nối và ngắt sau 120 ms | Hoàn tác đủ, mỗi yêu cầu đúng 1 dòng từ chối 500, không trùng traceId |
| Ngắt kết nối quanh lệnh đổi | 55 lần (25 + 30), 0 dở dang. Nay phần lớn hoàn tất thay vì hoàn tác, đúng với chủ đích sửa |
| Đua với đăng nhập mật khẩu cũ | 120 vòng (8 vòng trả 500 do tải), 0 phiên cũ còn sống |
| Token giả, trường thừa, thu hồi phiên, giới hạn thử, HTTP ngoài Development, ISSUE-009 | Đạt như lượt 1 |
| Edge với giao diện mới | 0 mục lưu trữ, 0 giá trị nhạy cảm trong URL/history/DOM/console, token cũ 401 |
| Quét bí mật trong log và DB | 0 lần trùng |

## Rủi ro do chính bản sửa

**1. Cạn tài nguyên.** Có tăng, mức Thấp (N-01). `IsActive` là một truy vấn đọc ngắn, không thấy vấn đề. Phần tăng nằm ở hàng đợi đăng nhập theo tên.

| 300 đăng nhập cùng một tên, từ nhiều nguồn | Mã cũ | Mã mới |
|---|---|---|
| Ngắt sau 1,5 giây: người dùng thật cùng tên phải chờ | 0,4 giây | **63 giây** |
| Giữ kết nối: người dùng thật cùng tên phải chờ | 79 giây | 67 giây |
| Người dùng tên khác | khoảng 0,25 giây | 0,26–0,35 giây |

RAM của mã mới tăng từ 117 MB lên tối đa 177 MB.

**2. Hạn 5 giây và CommandTimeout.** Khi DB bị khóa ghi 13 giây, đăng nhập trả 500 sau 5,5 giây và đổi mật khẩu sau 10,4 giây (chờ giao dịch rồi chờ nhật ký). Nguồn chặn thực tế là CommandTimeout 5 giây: hạn của nhật ký không ngắt được lượt chờ SQLite đang chạy. Thời gian vẫn có giới hạn, không treo. Trong ca này mật khẩu không đổi, Identity không đếm và không có dòng nhật ký.

**3. So khớp đường dẫn.** Thử 17 biến thể, không né được.
- Chữ hoa, dấu / cuối, `%63`, `%2D`, `x/../`, query thừa, URI tuyệt đối: vào đúng xử lý và ghi đúng 1 dòng `auth.password.denied 400`.
- `//` đầu hoặc giữa, `%2F`, `;x=1`, `%20`, ký tự ſ: 404, ghi `AccessDenied 404`.
- `change-password//`: 404 nhưng ghi `auth.password.denied 404`. Chỉ sai nhãn, vô hại.
- `%00`: 400 không có nhật ký. Không vào xử lý đổi mật khẩu.

**4. Phiên mồ côi.** Ngắt sau khi đăng nhập đúng: 4/5 lần để lại phiên, mỗi phiên có dòng Login 200, hạn 15 phút. Không ai nhận được token. Đổi mật khẩu thu hồi hết. Mức Thông tin, chấp nhận được.

## Hai hạn chế Dev khai

| Hạn chế | Trái yêu cầu? | Mức | Chặn G7? |
|---|---|---|---|
| (a) Đăng nhập 415 không có dòng Login | **Không trái** AC-M1-11 hay AC-IAM-02. Thân không được đọc, Identity không đếm (đo được 0). Chỉ thiếu nhất quán vì 400 và 413 có dòng | Thông tin | Không |
| (b) DB lỗi sau khi Identity đã đếm thì thiếu dòng 401 | **Lệch AC-M1-11 trong tình huống sự cố.** Không trái phần "thay đổi thành công có nhật ký cùng giao dịch" của AC-IAM-02 | Thấp | Không |

Với (b): khi mọi lệnh ghi nhật ký lỗi, API trả 500, Identity đếm 1 và traceId có trong log ứng dụng. Tôi thử tự gây mất dòng bằng 25 lệnh đổi sai đồng thời kèm tới 150 luồng không phiên. Cả 4 lượt đều cho đếm 4, nhật ký 4. Chưa thấy cách khai thác từ bên ngoài, nhưng chưa loại trừ hoàn toàn khi tải nặng hơn.

## Trạng thái phát hiện

| Mã | Trạng thái |
|---|---|
| F-01 | **Đóng.** Số dòng Login 401 bằng số lần Identity đếm ở mọi mốc |
| F-02 | **Đóng.** Mọi lượt máy chủ nhận đều có dòng từ chối |
| R-01 | Còn mở: khởi động lại vẫn xóa bộ đếm |
| R-02 | Còn mở, không đổi |
| R-03 | Còn mở: 1.026 yêu cầu không token tạo 1.026 dòng trong 21 giây. Vài yêu cầu ngập trả 500 khi tranh khóa ghi |
| R-04, R-05 | Còn mở, thuộc quyết định trước production |

## Phát hiện mới

**N-01 · Thấp · Yêu cầu đăng nhập đã bỏ vẫn chiếm hàng đợi theo tên**
- Điều kiện: biết tên đăng nhập và có nhiều địa chỉ nguồn, vì mỗi nguồn chỉ được 30 lượt/phút. Kẻ tấn công không còn phải giữ kết nối. Khóa tài khoản bằng 5 lần sai vẫn rẻ hơn, nên mức là Thấp.
- Vị trí: `Program.cs:166`, `Infrastructure/Sessions.cs:24`.
- Cách sửa: cho riêng `gate.WaitAsync` hủy theo `RequestAborted` hoặc có hạn chờ ngắn. Lúc này mật khẩu chưa được kiểm tra nên không mất dấu vết. Các bước sau giữ `CancellationToken.None`.
- Kiểm tra lại: 300 yêu cầu ngắt sau 1,5 giây, người dùng cùng tên chờ gần mức mã cũ, và bảng F-01 vẫn khớp.

**N-02 · Thấp · Hạn chế (b)**
- Cách sửa: ghi `AccessFailedAsync` và dòng Login 401 trong cùng giao dịch ở `Sessions.cs:33-37`.
- Kiểm tra lại: chặn ghi nhật ký bằng trigger, số lần đếm không được tăng.

**N-03 · Thông tin · GET bị cấm rồi ngắt sớm.** `GET /branches` bằng tài khoản không có quyền, ngắt sau 0–19 ms: 2/20 lần có dòng 403. Bước đọc quyền vẫn hủy theo kết nối, nên yêu cầu có thể dừng trước khi ra quyết định. Tôi chưa xác định từng yêu cầu dừng ở bước nào. Không có dữ liệu trả về. Nên áp dụng cách ghi mới cho các lệnh thay đổi dữ liệu ở 010C.

**N-04 · Thông tin · Đăng nhập 415 không có nhật ký** (hạn chế a). Có thể so đường dẫn như với đổi mật khẩu nếu muốn nhất quán.

Đề nghị PM ghi N-01 và N-02 vào backlog, xử lý trước khi mở ra mạng ngoài máy cục bộ.

## Chưa kiểm được

- HTTPS thật, proxy ngược, HTTP từ địa chỉ ngoài loopback.
- Chạy trọn `Start-Demo.ps1`, vì cổng 5080 và 45271 do QA dùng.
- Đĩa đầy đúng lúc commit, mất điện, hết 5 phút khóa theo đồng hồ thật.
- Nhánh 409: chỉ qua kiểm thử của Dev, không tạo được bằng HTTP thật do SQLite tuần tự hóa ghi.
- Trình duyệt ngoài Edge.

Script và log còn tại `D:\CLAUDE\elms-verify\sec`. Đã xóa các DB tạm và gỡ liên kết `node_modules`. Không còn tiến trình `dotnet` hoặc `node` nào chạy từ thư mục này.
