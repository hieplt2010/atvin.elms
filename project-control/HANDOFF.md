# Bản bàn giao cho Claude Code hoặc coding agent khác

> **Đã tiếp nhận.** 010B.1 đạt G5–G7 ngày 29/12/2026. Tệp này là hồ sơ tại thời điểm bàn giao. Trạng thái mới xem [STATUS](STATUS.md) và [M1](M1.md).

**HANDOFF READY** · ELMS-010B.1 · lập ngày 28/12/2026 khoảng 17:05 UTC+07. READY nghĩa là có thể tiếp nhận công việc. Work Item **chưa hoàn thành**, chưa có kết quả G5, G6, G7.

- Work Item: ELMS-010B.1, tự đổi mật khẩu, AC-010B-01, TC-010B-01.
- Từ → đến: PM phiên bàn giao → PM ở coding agent tiếp nhận.
- Mốc: G4 PASS do PM trước ghi lúc 15:29:30 tại [M1](M1.md). Phiên bàn giao chạy lại kiểm chứng kỹ thuật, không xét gate mới.
- Bằng chứng: [TEST_REPORT.md](TEST_REPORT.md).

## 1. Bắt đầu từ đây

1. Đọc [AGENTS.md](../AGENTS.md), [STATUS.md](STATUS.md), tệp này, rồi [M1.md](M1.md) từ mục ELMS-010B.1.
2. Chạy `git status` và `git log`. Dùng Git để đối chiếu mã nguồn. [Danh sách SHA-256](../evidence/handoff/SOURCE_SHA256.txt) chỉ đúng trên máy gốc tại lúc bàn giao, vì Git có thể đổi ký tự xuống dòng khi clone.
3. Cho QA, QC và Security kiểm tra độc lập 010B.1. Đây là bước kế tiếp đã đủ điều kiện.
4. Chưa mở 010B.2, 010C, 010D hoặc 120A trước khi 010B.1 có kết quả G5–G7.

## 2. Đã hoàn thành

| Phần việc | Mức đạt | Bằng chứng |
|---|---|---|
| ELMS-000 | G0 PASS | [HANDOFF_LOG](HANDOFF_LOG.md) |
| ELMS-002A, 006A, 010A · nền tảng, bộ thử, đăng nhập và đọc chi nhánh | G5, G6, G7 PASS theo hồ sơ độc lập ngày 28/12 | [QA](../evidence/m1/QA.md), [QC](../evidence/m1/QC.md), [Security](../evidence/m1/SECURITY.md) |

Ba kết luận trên được lập **trước** khi có mã 010B.1. Mã đó đã chạm vào các tệp dùng chung như Sessions.cs, Program.cs, session.ts, login.ts và Start-Demo.ps1. Bộ thử hồi quy chạy lại đạt, nhưng phần giao nhau vẫn cần kiểm tra độc lập trong G5–G7 của 010B.1.

## 3. Đang làm dở · ELMS-010B.1

Mã đã viết xong trong phạm vi, không tìm thấy TODO, FIXME hay NotImplemented trong src. Còn thiếu kiểm tra độc lập.

| Phần | Vị trí |
|---|---|
| API và giới hạn 5 lượt/5 phút | [Program.cs](../src/server/ELMS.Api/Program.cs), `/auth/change-password` |
| Giao dịch đổi mật khẩu, thu hồi phiên, chống đăng nhập cạnh tranh | [Infrastructure/Sessions.cs](../src/server/ELMS.Api/Infrastructure/Sessions.cs), `ChangePassword`, `Login` |
| Kiểm tra đầu vào | [Application/Sessions.cs](../src/server/ELMS.Api/Application/Sessions.cs) |
| Giao diện | [change-password.ts](../src/web/src/app/change-password.ts), [routes.ts](../src/web/src/app/routes.ts), [session.ts](../src/web/src/app/session.ts), [login.ts](../src/web/src/app/login.ts) |
| Kiểm thử | [PasswordTests.cs](../src/server/ELMS.Tests/PasswordTests.cs), [change-password.spec.ts](../src/web/src/app/change-password.spec.ts), [password.spec.ts](../src/web/e2e/password.spec.ts) |
| ISSUE-009, kiểm tra mật khẩu demo | [Start-Demo.ps1](../scripts/Start-Demo.ps1), `Assert-DemoPassword` |

Không có migration hoặc thư viện mới. Yêu cầu tại [tài liệu 23](../docs/23_IAM_ADMIN_REQUIREMENTS.md), thiết kế tại [tài liệu 24](../docs/24_IAM_ADMIN_DESIGN.md).

## 4. Chưa bắt đầu

- G5, G6, G7 của 010B.1. Thư mục evidence chưa có tệp nào nhắc tới 010B.
- 010B.2, 010C, 010D, 120A đã có yêu cầu và thiết kế, chưa có mã tại thời điểm bàn giao 28/12/2026. Trạng thái hiện hành của 010C.1 tại [M1](M1.md).
- ELMS-020 đến 130 và ELMS-007. F01 và F14 mới có một phần, 14 phân hệ chưa có mã. E2E 0/11 kịch bản được nghiệm thu trọn vẹn.
- G8 và G9 chưa xét cho phần sản phẩm nào.

## 5. Lỗi, khoảng trống và quyết định

Không có ca kiểm thử nào thất bại ở lượt chạy lại, và không có mã BUG nào đang mở. Các vấn đề còn mở nằm tại [ISSUES.md](ISSUES.md), nổi bật:

- **ISSUE-010** · Đã xử lý. Git có commit nền a79afb8 trên main tại [GitHub](https://github.com/hieplt2010/atvin.elms). Không có lịch sử trước mốc này.
- **ISSUE-009** · Đã sửa mã, chờ Security kiểm tra lại.
- **ISSUE-011** · Hồ sơ trạng thái từng chậm hơn M1.md. Đã đồng bộ STATUS, BACKLOG và các dòng 010B.1. Biểu đồ và bảng đầu của AGENT_CHECKLIST vẫn là số liệu cũ.
- Chưa kiểm tra: tải lớn, nâng cấp từ bản phát hành cũ, sao lưu và khôi phục SQLite.

Quyết định chưa chốt nằm ở cuối [DECISION_LOG.md](DECISION_LOG.md): OPEN-02 cách bảo đảm kiểm tra độc lập ở công cụ mới, OPEN-03 thứ tự sau 010B.1, OPEN-04 giữ hay dọn DB demo.

## 6. Lệnh để tiếp tục

PowerShell, tại thư mục gốc. Cần .NET SDK 10.0.401, Node 22.13.0 tại `%APPDATA%\nvm\v22.13.0`, Edge, cổng 5080 và 45271 trống.

Máy chủ:

```powershell
dotnet restore src/server/ELMS.slnx --locked-mode
dotnet build src/server/ELMS.slnx -c Release --no-restore -m:1
dotnet test src/server/ELMS.slnx -c Release --no-build --logger "console;verbosity=normal"
```

Giao diện:

```powershell
$env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"; $env:NG_CLI_ANALYTICS='false'
Push-Location src/web
npm.cmd run lint
npm.cmd run build
npm.cmd test
Pop-Location
```

E2E, tự tạo DB demo mới:

```powershell
powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test
```

Độ bền SQLite, chạy sau khi có bản build Debug. Máy này không có Python thường, script dùng Python của Codex. Nếu Codex bị gỡ, truyền `-Python <đường dẫn python.exe>`.

```powershell
powershell.exe -NoProfile -File .\scripts\Test-Restart.ps1
```

## 7. Dữ liệu SQLite

Không có DB nghiệp vụ trong thư mục dự án. Có 7 DB demo tại `%LOCALAPPDATA%\ELMS\Demo\<mã>\demo.db`, do script demo tạo với dữ liệu giả lập. Cả 7 đạt integrity_check và foreign_key_check trên bản sao. SHA-256 bản gốc trước và sau kiểm tra giống nhau, chi tiết tại [TEST_REPORT](TEST_REPORT.md). DB `cc0dc9cd…` mới có migration đầu tiên, có thể dùng **bản sao** để thử nâng cấp lên TrackingFields.

Lượt `-Test` sinh mật khẩu ngẫu nhiên và không lưu lại, nên không thể đăng nhập vào DB của các lượt đó.

## 8. Điều không được làm

- Không xóa, reset hoặc ghi đè tệp hay DB demo khi chủ dự án chưa xác nhận.
- Không ghi PASS cho G5, G6, G7 dựa trên kết quả chạy lại của phiên bàn giao này.
- Không phát hành. Quyền phát hành chưa được cấp theo DEC-001.
- Không dừng tiến trình Node lạ trên máy. Lúc bàn giao có một `ng serve` không do phiên này khởi động.
