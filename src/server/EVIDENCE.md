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
