# G7 · Đánh giá độc lập phần đầu M1

Ngày 28/12/2026, 15:18:56–15:20:32 UTC+07, Security. Căn cứ [yêu cầu bảo mật](../../docs/09_SECURITY_AND_ACCESS.md), [AC](../../docs/21_M1_REQUIREMENTS.md), [thiết kế mục 1–4](../../docs/22_M1_DESIGN.md) và [G4](../../project-control/M1.md). Kết luận cho bản bàn giao đầu, chưa xét quyền quản trị, các đợt sau hoặc phát hành.

| Hạng mục | G7 | Bằng chứng |
|---|---|---|
| ELMS-002A | PASS | AC-M1-06. Program.cs giới hạn HTTP ở Development trên loopback, chặn tạo dữ liệu thử ngoài Development/Demo, kiểm tra khóa từ cấu hình, đặt no-store. ProductionDoesNotSeed và LiveAccountAndContract kiểm tra cơ sở dữ liệu riêng, WAL và khóa ngoại. Không phát hiện cảnh báo gói trên nguồn đã kiểm tra. |
| ELMS-006A | PASS | AC-M1-12, phần bảo mật. ELMS.Tests/ApiFactory.cs sinh thông tin thử riêng và tệp SQLite tạm. Start-Demo.ps1 tách biến môi trường của API và Angular, kiểm tra cổng, đúng trang ELMS trước đăng nhập. Test-Restart.ps1 dùng dữ liệu thử riêng, đọc SQLite chỉ đọc khi đối soát. Playwright tắt ảnh, video và trace. QA chịu trách nhiệm đối chứng và E2E. |
| ELMS-010A | PASS | AC-M1-03, 07–11. Kiểm tra khóa, giới hạn đăng nhập, ma trận quyền, phiên hết hạn hoặc đã thu hồi và nhật ký bằng bộ thử dưới đây. |

## Đối chiếu mã nguồn

- Trong src/server/ELMS.Api, Program.cs và Infrastructure/Sessions.cs kiểm tra chữ ký, thuật toán, bên phát hành, đối tượng nhận và hạn JWT. Phiên 15 phút gắn người dùng, kiểm tra trạng thái tài khoản, khóa và thu hồi tại mỗi yêu cầu. DenialsLockoutAndRateLimit kiểm tra trả 401, khóa 5 phút sau 5 lỗi và trả 429 khi quá 30 lượt/phút.
- Domain/Organization.cs, Application/Branches.cs và Infrastructure/BranchReader.cs hợp phạm vi theo đúng vai trò mang quyền branch.read. Lọc tại truy vấn trước đếm, phân trang và đọc từng dòng. ScopeMatrixAndQueries kiểm tra chéo chi nhánh, quyền rỗng, thu hồi ngay, 403/404 và tìm kiếm không lộ tổng.
- Infrastructure/Audit.cs, Infrastructure/Sessions.cs và Program.cs lưu nhật ký theo trường định trước. RestartAndRevokedSessions xác minh 401 sau đăng xuất, phiên song song còn hiệu lực, từ chối phiên hết hạn phía DB, nhật ký còn sau khởi động lại và không ghi mật khẩu, token hay tên đăng nhập sai của ca thử.
- src/web/src/app/session.ts và branches.ts giữ mã phiên trong RAM, giới hạn gắn mã vào API nội bộ, xóa khi hết phiên hoặc đăng xuất thành công, báo lỗi mạng để thử lại. Rà soát tĩnh UI và scripts. Không mở cổng, không chạy lại trình duyệt hay mô phỏng tấn công.

## Lưu ý mức thấp

scripts/Start-Demo.ps1 dòng 145–149 hướng dẫn tối thiểu 12 ký tự nhưng chỉ chặn mật khẩu trống. Program.cs cấu hình khóa và dùng chính sách mật khẩu Identity, chưa đặt riêng RequiredLength. Khi nhập tay hoặc cấp qua biến môi trường, ngưỡng 12 chưa được bảo đảm. Thiết kế M1 mục 2 yêu cầu chính sách Identity, không quy định 12. Đề nghị thống nhất hướng dẫn và chính sách trước mở rộng quản trị. Nếu chọn 12, thử cả 11 và 12 ký tự đủ các nhóm cho hai đường nhập, kết quả lần lượt phải từ chối và chấp nhận. Không phát hiện lỗi nghiêm trọng trong phạm vi đã xét.

## Lệnh kiểm chứng độc lập

Windows PowerShell 5.1.26100.9818 từ gốc dự án, UTC+07. Dùng bản Release có sẵn, WebApplicationFactory và SQLite tạm. Không build lại. Đối chiếu [bằng chứng API](../../src/server/EVIDENCE.md) và [bằng chứng UI](../../src/web/EVIDENCE.md).

| Giờ | Lệnh theo thứ tự bên dưới | Exit | Kết quả |
|---|---|---|---|
| 15:19:42–15:20:07 | 1 | 0 | Passed 12, Failed 0, Skipped 0, net10.0 |
| 15:19:58–15:20:02 | 2 | 0 | Node 22.13.0, npm 11.4.1, found 0 vulnerabilities |
| 15:20:09–15:20:20 | 3 | 0 | SDK 10.0.401, ELMS.Api và ELMS.Tests đều báo has no vulnerable packages given the current sources |
| 15:20:31–15:20:32 | 4 | 0 | Dấu vân tay SHA-256 tương ứng ba tệp bên dưới. Không có dòng RequiredLength trong Program.cs. |

```powershell
Get-Date -Format o; dotnet test src/server/ELMS.slnx -c Release --no-build --logger "console;verbosity=minimal" | Select-String 'Passed!|Failed!|Passed:|Failed:|Total tests:|Test Run|Skipped:'; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

```powershell
Get-Date -Format o; $env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"; Set-Location src/web; node -v; npm.cmd -v; npm.cmd audit --fetch-retries=0; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

```powershell
Get-Date -Format o; dotnet --version; dotnet package list --project src/server/ELMS.slnx --vulnerable --include-transitive --no-restore; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

```powershell
Get-Date -Format o; $PSVersionTable.PSVersion.ToString(); Get-FileHash src/server/ELMS.Tests/bin/Release/net10.0/ELMS.Api.dll,src/server/ELMS.Tests/bin/Release/net10.0/ELMS.Tests.dll,src/web/package-lock.json | Select-Object -ExpandProperty Hash; Select-String -Path src/server/ELMS.Api/Program.cs,scripts/Start-Demo.ps1 -Pattern 'RequiredLength|Lockout.Max|12 ký tự|IsNullOrWhiteSpace\(\$password\)' -Encoding utf8; Get-Date -Format o
```

```text
156FAA98D9A6F069B58C1FC23425744BFC0A78101E12D2A8F1DCDCE651C06578
A485B2745CB498F6A6231BDCFDA6C9A581AC417EEC4DC759DE1019C604253254
152FEDD574BABCB6290CA4A3926EE497B83EE717F03E670B4D531A1FA90B5070
```
