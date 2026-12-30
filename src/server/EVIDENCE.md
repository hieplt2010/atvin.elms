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

## ELMS-010C.1 · API quản trị người dùng, vai trò và quyền

Ngày 29/12/2026 UTC+07, theo [tài liệu 24 mục 3A](../../docs/24_IAM_ADMIN_DESIGN.md), nền là commit 26957bf. TEMP và TMP đặt tại D:\CLAUDE\elms-verify\dev10c\tmp. Lần chốt chạy trong `src/server`.

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 15:11:37 | `dotnet ef migrations add IamAdministration --project ELMS.Api --output-dir Infrastructure/Migrations --configuration Release --no-build` | 0 | Sau đó sửa tay theo 3A.7. |
| 15:12:21–15:12:54 | `dotnet test ELMS.slnx -c Release --no-build` | 0 | Mốc bước 1, trước khi có lệnh ghi. Passed 28, Total 28. |
| 15:27:39–15:27:40 | `dotnet restore ELMS.slnx --locked-mode` | 0 | All projects are up-to-date for restore. |
| 15:27:40–15:27:45 | `dotnet build ELMS.slnx -c Release --no-restore -m:1 --no-incremental` | 0 | 0 cảnh báo, 0 lỗi. |
| 15:27:45–15:27:49 | `dotnet build ELMS.slnx -c Debug --no-restore -m:1 --no-incremental` | 0 | 0 cảnh báo, 0 lỗi. |
| 15:27:50–15:29:01 | `dotnet test ELMS.slnx -c Release --no-build` | 0 | Failed 0, Passed 56, Skipped 0, Total 56, Duration 1 m 2 s. Gồm 28 ca cũ và 28 ca mới. |
| 15:29:01–15:29:09 | `dotnet ef migrations has-pending-model-changes --project ELMS.Api --configuration Release --no-build` | 0 | No changes. |
| 15:29:09–15:29:13 | `dotnet ef migrations script TrackingFields IamAdministration --project ELMS.Api --configuration Release --no-build -o D:\CLAUDE\elms-verify\dev10c\iam2.sql` | 0 | 0 dòng có `ef_temp_` hoặc `PRAGMA foreign_keys`, một giao dịch. |

Kiểm thử cũ chỉ đổi một kỳ vọng, số đường dẫn OpenAPI từ 6 thành 15. AbortTests chuyển hàm ngắt kết nối vào SqlProbe để dùng chung, nội dung kiểm tra không đổi.

### Truy vết

Các ca ở [AdminTests.cs](ELMS.Tests/AdminTests.cs) và [AdminWriteTests.cs](ELMS.Tests/AdminWriteTests.cs).

| Ca đặc tả | Kiểm thử |
|---|---|
| TC-010C-01a, 01d | Tc01a01dUsersAndRolesSurviveRestartAndStartWithoutAccess |
| TC-010C-01b | Tc01bUserValidationAndDuplicates, Tc01bRoleAndNameValidationAndDuplicates |
| TC-010C-01c | Tc01cDirectoryIsScopedAndRegressionAccountsAreDenied |
| TC-010C-02a, C01 | Tc02aGrantChainAppliesToExistingSession |
| TC-010C-02b | Tc02bMatrixRoundTripTakesEffectImmediately |
| TC-010C-03a, 04e | DB nâng cấp: Tc03a04eUpgradeFromTrackingFieldsKeepsDataAndScopeMatrix. DB mới: ScopeMatrixAndQueries (ca cũ) |
| C02–C09, C11–C13, C15 | Tc03bBranchAdministratorCases |
| C10, C13, C14, C17, C20, C21 | Tc03bGlobalAdministratorCases |
| C16, C18, C19 | Tc03bDelegationAndLastAdministratorCases |
| TC-010C-03c | Tc03cMissingScopeRowShapesAndLimits |
| TC-010C-03d | Tc03dMissingAndOutOfScopeTargetsAreIdentical |
| TC-010C-04a, 04d | Tc04a04dSuccessAuditNamesActorTargetScopeAndChanges |
| TC-010C-04b | Tc04bAbortedCommandsStillDecideAndAudit. Đúng một dòng cho mỗi lần từ chối còn được AdminLab.Deny kiểm tra ở mọi ca |
| TC-010C-04c | Tc04cFailedSuccessAuditRollsBackEverything |
| R1, R2, R3, R7 | InterleavedWriteMakesFirstCommandConflict |
| R4, R5, R6 | AuthorityIsCheckedAgainInsideTransaction |
| R8 | R8FailedLoginKeepsNewGrantsVersion |
| 3A.2 hàm thuần | AssignableCoverageNeverExceedsDelegationOrGrantScope |
| 3A.8 giới hạn tần suất | WritesShareOneRateLimitPerAccount |
| 3A.9 | AdminSeedIsOptInAndNeverRestoresRevokedRights |

AdminLab.Deny so toàn bộ các bảng, trừ nhật ký, trước và sau mỗi lệnh bị từ chối.

### Thử đột biến

15:24:02–15:27:29, `node mutate.js`, exit 0. Script sửa từng chỗ trên bản sao src/server ngoài dự án rồi chạy `dotnet test -c Release` với bộ lọc liên quan. Cả bảy đột biến đều làm kiểm thử đỏ.

| Đột biến | Ca đỏ |
|---|---|
| Không kiểm lại quyền trong giao dịch | R4, R5 |
| Không kiểm lại phiên trong giao dịch | R6 |
| Bỏ cấu hình Ignore của GrantsVersion | R8 |
| Bỏ quyền ủy nhiệm khỏi điều kiện cấp | Tc03bBranchAdministratorCases, AssignableCoverageNeverExceedsDelegationOrGrantScope |
| Bỏ bước G5 | Tc03bBranchAdministratorCases |
| Bỏ chốt quản trị gốc cuối cùng | Tc03bDelegationAndLastAdministratorCases |
| Commit cả khi lệnh bị từ chối | Tc03bDelegationAndLastAdministratorCases |

### Nâng cấp bản sao DB demo cũ

15:26:54–15:27:27, `node --no-warnings upgrade.js`, exit 0. Sao chép 7 DB trong %LOCALAPPDATA%\ELMS\Demo rồi chạy API Release thật tại 127.0.0.1:5093. Lần chạy đầu lúc 15:23:40 exit 1 do script chờ 401 qua HTTP trong Production, môi trường bắt buộc HTTPS. Đổi script sang Development, không sửa sản phẩm.

- Sáu DB từ 2 lên 3 migration, một DB từ 1 lên 3. Cả bảy có 8 tài khoản, MembershipScopes 9/9, foreign_key_check rỗng, integrity_check ok, DisplayName bằng Name.
- Số dòng Users, Roles, UserRoles, RoleClaims, Assignments, Sessions, Branches không đổi. AuditLogs tăng đúng 1 do lượt gọi 401 dùng để chờ API sẵn sàng.
- Bật ELMS_SEED_ADMIN_DEMO trên bản đã nâng cấp: demo.admin đăng nhập 200, GET /users đếm 10, access có 11 khóa.
- SHA-256 của các tệp DB gốc trước và sau giống nhau.
- Sáu dòng ma trận tài liệu 22 không chạy trên 7 bản sao này vì không có mật khẩu cũ. Phần đó được chứng minh bằng DB dựng ở mức TrackingFields trong kiểm thử.

### Chưa xác minh

- Start-Demo.ps1 mới được kiểm tra cú pháp bằng PowerShell 5.1 (0 lỗi) và BOM. Chưa chạy -Admin hoặc -Test vì cổng 5080 và 45271 dành cho bước ghép nối.
- Chưa chạy giao diện hoặc E2E trên API này. Chưa đo tải.
- Lượt bị 429 rồi ngắt sớm có thể thiếu nhật ký như BUG-008, lát này không sửa.
- Liên kết hồ sơ nhân viên chuyển sang 010D.1 theo 3A.5.

Đây là kiểm tra của Dev, chờ đánh giá độc lập.

## ELMS-010C.1 · Sửa BUG-009

Ngày 29/12/2026 UTC+07, AC-010C-03, chạy từ thư mục gốc dự án. Chốt quản trị gốc cuối cùng nay áp dụng cho cả tập gốc không xét khóa tạm, theo tài liệu 24 mục 3A.2. `RootLevel` thay `HasRoot`: 2 là còn gốc không bị khóa, 1 là chỉ còn gốc đang bị khóa, 0 là không còn. Lệnh làm giảm mức nhận 409 last_global_admin.

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 21:44:36–21:45:00 | Mã cũ, `dotnet test src/server/ELMS.slnx -c Release --no-build --filter FullyQualifiedName~Bug009` | 1 | Failed 2, Passed 1. C18 và C19 đều nhận 204 thay vì 409. |
| 21:46:32–21:46:36 | `dotnet build src/server/ELMS.slnx -c Release --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi. |
| 21:46:36–21:46:40 | `dotnet build src/server/ELMS.slnx -c Debug --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi. |
| 21:46:41–21:47:38 | `dotnet test src/server/ELMS.slnx -c Release --no-build` | 0 | Failed 0, Passed 59, Skipped 0, Total 59. |
| 21:47:39–21:48:14 | Đột biến trên bản sao, chỉ xét tập không tính khóa, cùng bộ lọc Bug009 | 1 | Failed 1, Passed 2. Ca hai gốc nhận 204 thay vì 409. |

- Bug009LockedOnlyRootIsStillProtected: khóa gốc duy nhất bằng 5 lần đăng nhập sai thật, rồi chạy C18 và C19. Có thêm một gốc Working = false để chứng minh tài khoản đó không được tính. DB không đổi, đúng một dòng nhật ký từ chối.
- Bug009OnlyLockedRootOfTwoCanBeRemoved: gỡ gốc không bị khóa nhận 409, gỡ gốc đang bị khóa nhận 204. Ca này đạt cả trên mã cũ vì giữ quy tắc cũ, nên dùng đột biến ở trên để chứng minh nó phát hiện được lỗi.

Đây là kiểm tra của Dev, chờ đánh giá độc lập.

## ELMS-010C.1 · Bổ sung kiểm thử BUG-010

Đêm 29 sang 30/12/2026 UTC+07, AC-010C-03, chạy từ thư mục gốc dự án. Chỉ thêm kiểm thử. Mã băm SHA-256 của các tệp .cs trong ELMS.Api trước và sau giống nhau. Ca mới ở [AdminRuleTests.cs](ELMS.Tests/AdminRuleTests.cs), WritesShareOneRateLimitPerAccount trong [AdminTests.cs](ELMS.Tests/AdminTests.cs) mở rộng từ một lên đủ sáu lệnh ghi. Mọi lệnh bị từ chối đều được so DB trước và sau.

| Thời gian | Lệnh | Exit | Kết quả chính |
|---|---|---|---|
| 29/12 23:07:38 – 30/12 00:52:51 | `node mut10.js` | 0 | Cả 12 nhóm đột biến đều đỏ, bản không đột biến 13/13 đạt. Máy ngủ từ khoảng 23:10 đến 00:51 nên thời lượng không phản ánh tốc độ. |
| 30/12 00:53:12–00:55:24 | `node mut10b.js` | 0 | Chạy lại nhóm 12 sau khi sửa ca giới hạn để lỗi chỉ đúng lệnh hỏng. Sáu đột biến đều đỏ, bản không đột biến 13/13 đạt. |
| 30/12 00:55:29–00:55:32 | `dotnet build src/server/ELMS.slnx -c Release --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi. |
| 30/12 00:55:32–00:55:34 | `dotnet build src/server/ELMS.slnx -c Debug --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi. |
| 30/12 00:55:34–00:56:30 | `dotnet test src/server/ELMS.slnx -c Release --no-build` | 0 | Failed 0, Passed 71, Skipped 0, Total 71. |

Đột biến chạy trên ba bản sao đồng thời, lọc `FullyQualifiedName~AdminRuleTests|FullyQualifiedName~WritesShareOneRateLimit`. Mỗi đột biến làm đỏ đúng một ca.

| Đột biến | Ca đỏ | Mong đợi, thực nhận khi đột biến |
|---|---|---|
| 1. G5 bỏ ủy nhiệm | G5RevokingNeedsDelegationOfEveryKey | 403 target_exceeds_authority, nhận 204 |
| 2. G5 bỏ grant.read thấy trọn vẹn | G5RevokingNeedsFullViewThroughGrantRead | 403 target_exceeds_authority, nhận 204 |
| 3. P4 chỉ xét phạm vi Global | P4SelfRoleAppliesToBranchScope | 403 self_role, nhận 204 |
| 4. P5 bỏ khóa ủy nhiệm của vai trò đích | P5CoversDelegableKeysOfTargetRole | 403 role_exceeds_authority, nhận 204 |
| 5. P5 không đòi D Global | P5NeedsGlobalDelegation | 403 role_exceeds_authority, nhận 204 |
| 6. IsRoot bỏ ủy nhiệm | RootNeedsDelegationNotOnlyExecution | 409 last_global_admin, nhận 204 |
| 7. Đảo G5 và G6 | G5AuthorityIsDecidedBeforeG6Version | 403 target_exceeds_authority, nhận 409 version_conflict |
| 8. Đảo P5 và P6 | P5AuthorityIsDecidedBeforeP6Version | 403 role_exceeds_authority, nhận 409 version_conflict |
| 9. Áp hạn chế Global-only cho D | DelegationIgnoresGlobalOnlyScopeKind | Lệnh cấp phải 204 |
| 10. hiddenGrants chỉ đếm số dòng | HiddenGrantsCoversBranchesInsideOneGrant | hiddenGrants phải là true |
| 11a. Bỏ forbidden khi đọc grants | GrantViewerWithoutUpdateIsBlockedAsForbidden | editBlockedBy phải là forbidden |
| 11b. Bỏ forbidden khi đọc ma trận | MatrixViewerWithoutUpdateIsBlockedAsForbidden | editBlockedBy phải là forbidden |
| 12a–12f. Bỏ admin-write khỏi từng lệnh trong sáu lệnh ghi | WritesShareOneRateLimitPerAccount | 429 too_many_attempts, nhận 400. Thông báo nêu đúng lệnh hỏng |

Đây là kiểm tra của Dev, chờ đánh giá độc lập.
