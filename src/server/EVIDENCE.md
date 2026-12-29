# Nhật ký Dev API · 28/12/2026

ELMS-002A/006A/010A. Môi trường Windows 10.0.26300 x64, PowerShell, .NET SDK 10.0.401, ASP.NET Core 10.0.16, SQLite trên tệp tạm riêng. Các mốc giờ UTC+07. Thư mục chạy `src/server`. Các kết quả dưới đây thuộc kiểm tra của Dev.

## Chuẩn bị, migration và phụ thuộc

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 15:03:43–15:03:58 | `dotnet new tool-manifest`, `dotnet tool install dotnet-ef --version 10.0.16`, `dotnet restore ELMS.slnx` | 0 | Tạo manifest và cài công cụ. Hai dự án restore có cảnh báo NU1903, Microsoft.Bcl.Cryptography 10.0.2 bắc cầu. |
| 15:04:44–15:05:20 | `$env:ELMS_DB_PATH=Join-Path $env:TEMP 'elms-design.db'` rồi `dotnet ef migrations add InitialIdentity --project ELMS.Api --output-dir Infrastructure/Migrations` | 0 | Build succeeded, Done. |
| 15:05:33–15:06:58 | `dotnet restore ELMS.slnx` rồi `dotnet package list --project ELMS.slnx --vulnerable --include-transitive --no-restore` | 0, 0 | PM và Architect duyệt ghim Microsoft.Bcl.Cryptography 10.0.16. Cả ELMS.Api và ELMS.Tests đều báo “has no vulnerable packages given the current sources”. |
| 15:08:33–15:10:31 | `dotnet build ELMS.slnx --no-restore` | 0 | 0 cảnh báo, 0 lỗi. |
| 15:10:37–15:11:59 | `dotnet test ELMS.slnx --no-restore -m:1 --logger "console;verbosity=minimal"` | 0 | 11/11 đạt, 0 bỏ qua trước bổ sung theo dõi thay đổi. |
| 15:12:08–15:12:41 | `dotnet ef migrations add TrackingFields --project ELMS.Api --output-dir Infrastructure/Migrations --no-connect` | 1 | Build failed. |
| 15:12:48–15:13:03 | `dotnet build ELMS.Api --no-restore -m:1 -p:UseAppHost=false` | 1 | Tệp DLL Debug bị khóa bởi phiên ELMS.Api thử giao diện. Chuyển sang Release riêng. |
| 15:13:05–15:13:22 | `dotnet build ELMS.Api --no-restore -c Release -m:1` rồi `dotnet ef migrations add TrackingFields --project ELMS.Api --output-dir Infrastructure/Migrations --configuration Release --no-build` | 0, 0 | Cùng biến đường dẫn thiết kế ở trên. Build 0 cảnh báo, 0 lỗi. Migration tạo thành công. |

## Truy vết ca kiểm thử

| AC-M1 | Ca trong ELMS.Tests | Phạm vi |
|---|---|---|
| 03, 08, 09 | RuleTests, ScopeMatrixAndQueries | Hợp phạm vi, tham số, phân trang, tìm chữ hoa tiếng Việt, phép đọc theo từng vai trò, thu hồi quyền. |
| 06, 09, 10, 11 | RestartAndRevokedSessions | Migration và seed lần hai, giữ ID và thu hồi phạm vi, phiên hết hạn, đăng xuất, gửi lại, nhật ký đã lọc. |
| 07, 11 | DenialsLockoutAndRateLimit | Sai, trống, khóa, nghỉ việc, giới hạn tần suất, Problem Details. |
| 06, 07, 09 | LiveAccountAndContract, ProductionDoesNotSeed | OpenAPI, chống gửi thêm trường, thu hồi khi ngừng làm việc, WAL, khóa ngoại và ngăn khởi tạo demo ở Production. |
| 12 | Bộ thử Dev | Phần máy chủ. QA độc lập kiểm thử lại và thực hiện đối chứng, giao diện và E2E-10 theo kế hoạch PM. |

## Bản bàn giao

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 15:13:48–15:14:25 | `dotnet restore ELMS.slnx --locked-mode` | 0 | Khôi phục theo hai tệp packages.lock.json. |
| 15:14:25–15:15:42 | `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 0 | Build succeeded. 0 Warning(s), 0 Error(s). |
| 15:15:42–15:17:18 | `dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=minimal"` | 0 | Failed 0, Passed 12, Skipped 0, Total 12, Duration 1 m 5 s. |

Chưa kiểm thử nâng cấp từ phiên bản trước hoặc tải đồng thời lớn. Đây là bằng chứng kiểm tra của Dev API, chờ đánh giá độc lập.

## ELMS-010B.1 · Đổi mật khẩu cá nhân

Ngày 28/12/2026 UTC+07, cùng môi trường và thư mục như trên. Dev API từ 15:25:29. Giữ nguyên lược đồ và gói.

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 15:26:46–15:26:56 | `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 0 | Bản API và hồi quy OpenAPI 6 đường dẫn. 0 cảnh báo, 0 lỗi. |
| 15:27:47–15:27:51 | `dotnet restore ELMS.slnx --locked-mode` | 0 | All projects are up-to-date for restore. |
| 15:27:51–15:27:57 | `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 0 | Bản đầy đủ. 0 cảnh báo, 0 lỗi. |
| 15:27:57–15:28:42 | `dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=minimal"` | 0 | Failed 0, Passed 16, Skipped 0, Total 16, Duration 37 s. |

AC-010B-01, AC-IAM-02, TC-010B-01 trong [PasswordTests.cs](ELMS.Tests/PasswordTests.cs), cùng 12 ca hồi quy trước gồm ma trận AC-M1-03.

- TwoSessionsRevokedAndExact1024CharactersSurviveRestart kiểm tra 1.025 ký tự bị từ chối, 1.024 có khoảng trắng được giữ nguyên, cả hai phiên cũ mất quyền, tài khoản khác còn hiệu lực, nhật ký và đăng nhập lại sau khởi động lại.
- InvalidRequestsNeverRevokeAndShareRateLimitAcrossSessions kiểm tra 401, mật khẩu sai, yếu, trùng, lệch xác nhận, trống, gửi thêm ID, 429 chung tài khoản, giữ phiên và mật khẩu.
- ConcurrentChangesAndOldLoginLeaveNoLiveOldSession chạy hai lệnh đổi và một đăng nhập đồng thời, đúng một lệnh đổi thành công, không có phiên cũ còn hiệu lực. Đây là một lịch thực thi đồng thời, chưa phải kiểm thử tải.
- FailedAuditRollsBackIdentityAndRevocations dùng trigger SQLite trong DB thử biệt lập để chặn ghi nhật ký thành công. API trả 500, cả hai phiên và mật khẩu cũ còn hiệu lực, giao dịch được hoàn tác. Nhật ký từ chối lưu qua ngữ cảnh khác.

Kiểm tra máy chủ của Dev, chờ đánh giá độc lập và kết quả giao diện.

## ELMS-010B.1 · Sửa BUG-003 và BUG-006

Ngày 29/12/2026 UTC+07, cùng môi trường, chạy từ thư mục gốc dự án. "Mã cũ" là bản sao src/server tại commit b9e9ad3 trong thư mục tạm, chỉ thay các tệp ELMS.Tests bằng bản mới.

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 09:48:36–09:49:13 | `dotnet test src/server/ELMS.slnx -c Release --no-build` | 0 | Failed 0, Passed 21, Skipped 0, Total 21, Duration 32 s. |
| 09:52:29–09:52:33 | `dotnet build src/server/ELMS.slnx -c Release --no-restore -m:1` | 0 | Chạy lại để ghi giờ, mã nguồn không đổi. 0 cảnh báo, 0 lỗi. |
| 09:50:07–09:51:52 | `powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test` | 0 | LOCALAPPDATA trỏ vào thư mục tạm. Playwright hoàn tất, mã 0. |
| 09:50:16–09:50:46 | Mã cũ, `dotnet test ELMS.slnx -c Release --no-build --filter` theo ba ca Bug003, ca Bug006 và ca 409 | 1 | Failed 3, Passed 2. Cả ba ca Bug003 thất bại như mong đợi. |
| 09:50:16–09:50:57 | Bỏ so sánh SecurityStamp trong Sessions.Login, chạy ca Bug006 ba lần | 1, 1, 1 | Cả ba lần thất bại, nhận 200 thay vì 401. |

Lượt chạy mã cũ và đột biến lúc 09:48:53 dùng bộ lọc sai tên thuộc tính nên không chọn được ca nào, không tính là bằng chứng. Đã sửa bộ lọc và chạy lại như bảng trên.

Phép thử HTTP thật trên Kestrel, cổng ngẫu nhiên, DB tạm mới. Mỗi mốc dùng một tài khoản, gửi đủ thân yêu cầu với mật khẩu sai rồi đóng socket, lặp 5 lần.

| Ngắt sau | Identity đếm, bản mới | Login 401, bản mới | Identity đếm, mã cũ | Login 401, mã cũ |
|---|---|---|---|---|
| 15 ms | 5, đã khóa | 5 | 5, đã khóa | 0 |
| 30 ms | 5, đã khóa | 5 | 5, đã khóa | 0 |
| 50 ms | 5, đã khóa | 5 | 5, đã khóa | 0 |
| 70 ms | 5, đã khóa | 5 | 5, đã khóa | 0 |
| 100 ms | 5, đã khóa | 5 | 5, đã khóa | 1 |

Bản mới chạy 09:48:36–09:48:59, exit 0. Mã cũ chạy 09:50:47–09:51:09, exit 1. Cùng lượt, năm lệnh đổi mật khẩu sai bị ngắt ở năm mốc trên và hai yêu cầu 415 (có và không có phiên) để lại auth.password.denied 400 năm dòng, 415 hai dòng ở bản mới, không có dòng nào ở mã cũ. Thân 17.000 byte trả 413 và có một dòng ở cả hai bản. Không có traceId trùng.

- Bug003AbortedLoginsAreAuditedForEveryIdentityCount ngắt đúng sau khi Identity kiểm tra mật khẩu, so từng lần đếm với nhật ký tới khi khóa, thêm lượt đúng mật khẩu.
- Bug003AbortedPasswordChangesAreAuditedOnce kiểm tra mật khẩu sai, lỗi ghi nhật ký thành công và đổi đúng khi đã ngắt. Mỗi yêu cầu một dòng.
- Bug003WrongContentTypeIsAuditedAsPasswordDenial kiểm tra 415 có và không có phiên.
- Bug006OldLoginVerifiedBeforeChangeCommitsGetsNoSession cố định thứ tự kiểm tra mật khẩu cũ, commit lệnh đổi, rồi cấp phiên.
- ConflictingAccountUpdateReturns409AndRollsBack kiểm tra nhánh 409. SQLite khóa ghi suốt giao dịch nên bên ghi khác được mô phỏng trên chính kết nối đó.

Điểm chèn chỉ nằm trong ELMS.Tests, qua thay IPasswordHasher. Đây là kiểm tra của Dev, chờ đánh giá độc lập.

## ELMS-010A · Sửa BUG-007

Ngày 29/12/2026 UTC+07, AC-M1-11. "Mã cũ" là bản sao tại commit a19929c trong thư mục kiểm chứng riêng ngoài dự án, chỉ thay các tệp ELMS.Tests bằng bản mới.

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 11:32:21–11:32:34 | `dotnet build src/server/ELMS.slnx -c Release --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi. |
| 11:33:10–11:33:34 | `dotnet test src/server/ELMS.slnx -c Release --no-build` | 0 | Failed 0, Passed 28, Skipped 0, Total 28, Duration 20 s. |
| 11:32:35–11:33:02 | Mã cũ, `dotnet test ELMS.slnx -c Release --no-build --filter 'FullyQualifiedName~Bug007'` | 1 | Failed 5, Passed 2. Bốn ca từ chối không có dòng AccessDenied, ca đăng xuất có RevokedAtUtc rỗng. Hai ca âm đạt. |
| 11:32:35–11:33:02 | Đột biến cho truy vấn dữ liệu của List không hủy, cùng bộ lọc | 1 | Failed 2, Passed 5. Đúng hai ca âm thất bại. |

Phép thử HTTP thật trên Kestrel, cổng ngẫu nhiên, DB tạm mới, 40 lượt mỗi dòng, gửi RST sau 0–19 ms. Số nhận lấy từ nhật ký "Request starting" của ASP.NET Core, đối chiếu từng RequestId với TraceId trong AuditLogs. Bản mới 11:33:36–11:34:07, exit 0. Mã cũ 11:33:36–11:34:12, exit 1. Lệnh `node --no-warnings probe.js <đường dẫn ELMS.Api.dll> new|old`, script và log ở D:\CLAUDE\elms-verify\dev7, ngoài dự án.

| Yêu cầu | Bản mới, nhận | Bản mới, có nhật ký | Mã cũ, nhận | Mã cũ, có nhật ký |
|---|---|---|---|---|
| 403 GET /branches | 40 | 40 | 40 | 16 |
| 403 GET /branches/{id} | 39 | 39 | 39 | 12 |
| 404 GET /branches/{id} | 39 | 39 | 40 | 1 |
| POST /auth/logout | 40 | 40, thu hồi 40 phiên | 40 | 15, thu hồi 15 phiên |
| 200 GET /branches, được phép | 40 | 0 như mong đợi | 39 | 0 |

Bản mới không có dòng trùng và không có log mức Error. Mã cũ có 3 log Error về giao dịch khi đăng xuất bị ngắt.

Các ca trong [AbortTests.cs](ELMS.Tests/AbortTests.cs) ngắt kết nối ngay trước một câu SQL xác định bằng interceptor của EF Core, chỉ nằm trong ELMS.Tests, không dựa vào đồng hồ.

- Bug007AbortedDenialIsAuditedOnce gồm 403 danh sách (ngắt ở truy vấn vai trò và ở truy vấn phân công), 403 chi tiết, 404 ngoài phạm vi (ngắt ở truy vấn chi nhánh).
- Bug007AbortedLogoutStillRevokesAndAudits kiểm tra thu hồi phiên và một dòng Logout 204.
- Bug007AllowedListIsCanceledWithoutDenialOrError ngắt ở bước đếm và bước phân trang, truy vấn phải bị hủy, không có dòng nhật ký hay log Error.

Đây là kiểm tra của Dev, chờ đánh giá độc lập.
