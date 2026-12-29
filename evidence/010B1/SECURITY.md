# G7 · ELMS-010B.1 · Tự đổi mật khẩu

**Verdict: PASS.** Không có phát hiện Nghiêm trọng hoặc Cao. Có 1 phát hiện Trung bình ở mã đăng nhập M1 (F-01) và 1 phát hiện Thấp cùng nguyên nhân ở mã 010B.1 (F-02). Cả hai lệch yêu cầu ghi nhật ký đã duyệt. Đề nghị PM mở defect và sửa trước 010C.1. ISSUE-009: **đã xử lý**.

Security độc lập, ngày 28/12/2026, 17:22–17:28 UTC+07. Không viết phần mã này, không sửa dự án.

## Phạm vi và giả định đe dọa

- Căn cứ: AC-010B-01, AC-IAM-01/02, AC-M1-11, thiết kế `docs/24` mục 1–2, `docs/09`, G7 M1 và ISSUE-009.
- Mã chạy: bản Release trong bản sao riêng. `src/server`, `src/web/src` và `scripts` giống dự án khi so bằng diff. SHA-256 của `ELMS.Api.dll` bắt đầu bằng B96D8CA660FA375D.
- Kẻ tấn công được xét:
  - người chưa đăng nhập gọi được API;
  - người dùng hợp lệ muốn đổi mật khẩu người khác;
  - người chiếm được phiên nhưng không biết mật khẩu.
- Ngoài phạm vi: người có khóa ký JWT, quyền ghi tệp DB hoặc quyền quản trị máy.
- Mọi API thử chạy ở 127.0.0.1, cổng ngẫu nhiên, DB tạm và bí mật sinh ngẫu nhiên.

## Lệnh

Script nằm tại `C:\Users\Administrator\AppData\Local\Temp\claude\s\785202291747\scratchpad\sec`. Node 22.13.0, .NET SDK 10.0.401.

| Lệnh | Giờ UTC+07 | Exit | Kết quả |
|---|---|---|---|
| `dotnet package list --project ELMS.slnx --vulnerable --include-transitive --no-restore` | 17:22:20 | 0 | ELMS.Api và ELMS.Tests không có gói có lỗ hổng theo nguồn hiện tại |
| `npm.cmd audit --fetch-retries=0` | 17:22:25 | 0 | found 0 vulnerabilities |
| `dotnet test ELMS.slnx -c Release --no-build` | 17:22:27–17:22:41 | 0 | Passed 16, Failed 0, Skipped 0 |
| `node --no-warnings g7.cjs` | 17:24:05–17:25:15 | 0 | Mọi ca có kỳ vọng đều đạt |
| `node --no-warnings g7b.cjs` | 17:26:46–17:28:04 | 0 | Mọi ca có kỳ vọng đều đạt. Đo thêm việc ngắt kết nối |
| `node --no-warnings g7c.cjs` | kết thúc 17:28:26 | 0 | Đo rò rỉ qua thời gian khi đóng một chiều kết nối |

## Tình huống và quan sát

| Tình huống | Quan sát | Kết luận |
|---|---|---|
| 15 biến thể token: alg none, sai khóa, HS512, sai issuer/audience, hết hạn, thiếu exp, nbf tương lai, sub người khác, thiếu hoặc sai sid, sửa payload, thiếu token, chuỗi rác | Đều 401, DB không đổi. Đối chứng ký đúng: 200. Token trong query: 401 | Đạt |
| Trường thừa (userId, id, userName, securityStamp, Working), query userId, sai kiểu, JSON rỗng/null, 1.025 ký tự, 17 KB, sai Content-Type | 400, 413 hoặc 415. Không phản chiếu giá trị, trạng thái giữ nguyên | Đạt |
| Gửi kèm X-User-Id của người khác | Chỉ 1 tài khoản (chính mình) đổi hash. Phiên người khác vẫn 200 | Đạt |
| Thu hồi 4 phiên song song | Cả 4 trả 401, 0 phiên chưa thu hồi. Mật khẩu cũ 401, mới 200. Phiên cũ không đổi mật khẩu hay đăng xuất được | Đạt |
| Khóa rồi hết khóa (sửa cột khóa trong DB tạm), khởi động lại | Phiên đã thu hồi vẫn 401 | Đạt |
| Đổi mật khẩu đua với 6 lần đăng nhập bằng mật khẩu cũ | 120 vòng, 47 phiên được cấp trong lúc đua, **0 phiên cũ còn sống** | Đạt |
| Hai lệnh đổi đồng thời | 12/12 cặp là 204 + 401. Chỉ mật khẩu của lệnh thắng dùng được, 12 dòng nhật ký đổi | Đạt |
| Đổi mật khẩu đua với đăng nhập sai | 30/30 trả 204, không lệch trạng thái | Đạt |
| 5 lần sai qua 2 phiên, nhiều IP, rồi đăng nhập lại | Lần thứ 6 nhập đúng vẫn 429. Bộ đếm giữ nguyên sau khi đổi thành công và đăng nhập lại | Đạt |
| Đoán sai mật khẩu hiện tại 5 lần | AccessFailedCount = 0, không khóa tài khoản | Đúng thiết kế |
| Khởi động lại API khi đang 429 | Bộ đếm mất, yêu cầu tiếp theo được xử lý (400) | Xem R-01 |
| Lỗi ghi nhật ký thành công | 500, hoàn tác đủ mật khẩu và phiên, có 1 dòng từ chối mã 500 | Đạt |
| Mọi lệnh ghi nhật ký đều lỗi | 500 cho cả đổi đúng, sai mật khẩu và không token. Mật khẩu, phiên giữ nguyên. Bỏ lỗi thì đổi được (204) | Đạt, đóng an toàn |
| Ngắt kết nối giữa lệnh đổi | 55 lần: 46 giữ nguyên, 9 hoàn tất, 0 dở dang | Đạt |
| Ngắt kết nối khi bị từ chối | Có thể không có nhật ký | F-01, F-02 |
| Đóng chiều gửi, vẫn chờ đọc phản hồi | Ngắt sau 15 ms: 0 byte phản hồi, thời gian đúng/sai chồng lấn (15–34 ms). Không dùng để dò mật khẩu được | Đạt |
| Quét bí mật | 595 giá trị (mật khẩu, token, khóa) trong log, DB và WAL của 14 API: 0 lần trùng. Nhật ký chỉ có trường định trước. Lỗi chỉ gồm mã công khai và traceId | Đạt |
| Tiêu đề API ở mã 200/204/401/405 | Đủ no-store, nosniff, DENY và CSP. Không có Server. CORS không mở cho origin lạ | Đạt |
| HTTP ở Production và Demo | Đăng nhập và đổi mật khẩu đều 400, kể cả khi giả X-Forwarded-Proto. Production không tạo tài khoản mẫu | Đạt |
| Edge với bản dist | 0 mục trong cookie, localStorage, sessionStorage, IndexedDB và Cache. 0 giá trị nhạy cảm trong URL, history, DOM, console. Token cũ 401, nút Back về /login | Đạt |

## ISSUE-009 · Đã xử lý

- Hàm `Assert-DemoPassword` được trích từ `Start-Demo.ps1` và so với API thật trên 14 ca, **lệch 0**.
- 5 ký tự và 1.025 ký tự bị chặn. 6, 11, 12 và 1.024 ký tự được nhận. Thiếu một nhóm ký tự bị chặn. Khoảng trắng và chữ có dấu được tính là ký tự đặc biệt ở cả hai phía.
- Đọc mã: nhập tay và biến môi trường cùng qua dòng 138. Hướng dẫn đã ghi tối thiểu 6, khuyến nghị 12.
- Dự án chọn thống nhất ở mức 6, nên điều kiện "nếu chọn 12" của G7 cũ không áp dụng.

## Phát hiện lệch yêu cầu hoặc thiết kế đã duyệt

**F-01 · Trung bình · Khóa được tài khoản mà không để lại nhật ký (mã M1, có trước 010B.1)**
- Điều kiện: chỉ cần biết tên đăng nhập và gọi được API.
- Quan sát: gửi 5 lần đăng nhập sai và ngắt kết nối sau 15–70 ms. Tài khoản bị khóa, nhật ký ghi **0/5** lần. Ngắt sau 100 ms thì ghi 2/5. Khi tài khoản bị khóa, phiên đang dùng của nạn nhân cũng trả 401.
- Nguyên nhân: Identity ghi số lần sai mà không theo tín hiệu hủy, còn nhật ký dùng `ctx.RequestAborted`. Vị trí: `src/server/ELMS.Api/Program.cs:123-125`, cùng bộ lọc ở dòng 100.
- Lệch AC-M1-11 (đăng nhập thất bại phải có nhật ký lưu bền). Kết luận G7 M1 về nhật ký của ELMS-010A cần bổ sung ngoại lệ này.
- Cách sửa: ghi nhật ký từ chối bằng `CancellationToken.None` hoặc token có hạn ngắn riêng (ví dụ 5 giây). Ghi cả khi yêu cầu bị hủy sau bước kiểm tra mật khẩu.
- Kiểm tra lại: ngắt ở 15, 30, 50, 70, 100 ms, mỗi mốc 5 lần. Số dòng Login 401 không được ít hơn số lần sai đã tính.

**F-02 · Thấp · Lần đổi mật khẩu bị từ chối có thể không có nhật ký (mã 010B.1)**
- Điều kiện: có phiên hợp lệ, ngắt kết nối sớm.
- Quan sát: ngắt ở 15–50 ms, nhật ký ghi 0/2 lần mỗi mốc. Người gửi không nhận được kết quả đúng/sai và vẫn mất lượt thử. Lần đổi **thành công** luôn có nhật ký.
- Vị trí: `Program.cs:214-215` và bộ lọc ở dòng 100. Lệch AC-IAM-02 (ghi nhận từ chối).
- Cách sửa và kiểm tra lại: như F-01, với `auth.password.denied`. Kèm hồi quy hoàn tác khi lỗi nhật ký.

## Khuyến nghị tăng cường, không lệch thiết kế

| Mã | Mức | Nội dung | Đề nghị |
|---|---|---|---|
| R-01 | Thấp | Giới hạn đổi mật khẩu nằm trong RAM (`Program.cs:81-83`), khởi động lại là mất. Thiết kế không yêu cầu lưu bền, README đã ghi rõ | Lưu bền khi lên production hoặc chạy nhiều tiến trình |
| R-02 | Thấp | Người chiếm phiên có khoảng 5 lần đoán mỗi 5 phút trong tối đa 15 phút. 5 yêu cầu JSON hỏng cũng khiến chủ tài khoản bị 429 | Cảnh báo khi gặp chuỗi từ chối. Không cần tính vào khóa tài khoản: thiết kế giữ nguyên quy tắc khóa, và tính vào sẽ thêm một đường khóa nạn nhân |
| R-03 | Thấp | Yêu cầu bị từ chối vẫn ghi DB không giới hạn: 300 yêu cầu không token tạo 300 dòng, 200 yêu cầu quá hạn tạo 200 dòng mã 429. Có thể làm đầy đĩa và chiếm khóa ghi SQLite | Giới hạn chung theo nguồn, gộp dòng 401/429 lặp, theo dõi dung lượng trước khi mở ra mạng |
| R-04 | Thấp | Chính sách 6 ký tự, không chặn mật khẩu phổ biến | Chủ dự án cân nhắc 12 ký tự trở lên và danh sách chặn trước production |
| R-05 | Thông tin | Chưa có HSTS và cấu hình proxy TLS tin cậy. Chưa có máy chủ phục vụ Angular để đánh giá CSP của trang | Chốt trong thiết kế triển khai |

## Hồi quy G7 M1

- Vẫn đúng khi thử lại: xác thực JWT, thu hồi phiên, phiên gắn người dùng, chặn HTTP ngoài Development, không tạo dữ liệu mẫu ở Production, no-store, nhật ký không chứa bí mật, mã phiên chỉ ở RAM.
- 16 kiểm thử tự động đạt, gồm ma trận phạm vi chi nhánh và giới hạn đăng nhập.
- Ngoại lệ duy nhất là F-01.

## Chưa kiểm tra

- HTTPS thật với chứng chỉ, proxy ngược, HTTP từ địa chỉ ngoài loopback ở Development (chỉ đọc mã).
- Chạy trọn `Start-Demo.ps1` và nhập tay qua Read-Host (chỉ thử hàm kiểm tra và đọc mã).
- Mất điện hoặc dừng tiến trình đúng lúc commit, đĩa đầy thật. Lỗi nhật ký được mô phỏng bằng trigger SQLite.
- Khóa hết hạn theo đồng hồ thật sau 5 phút, cửa sổ 429 tự mở lại sau 5 phút.
- Trình duyệt ngoài Edge. Khôi phục và đặt lại mật khẩu (010B.2).
