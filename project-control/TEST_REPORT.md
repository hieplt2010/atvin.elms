# Báo cáo kiểm thử

## Lượt bàn giao · 28/12/2026 · UTC+07

Phiên bàn giao chạy lại trên **bản sao** của mã nguồn trong thư mục tạm, để giữ nguyên bin, obj, node_modules và DB hiện có. Đây là kiểm chứng kỹ thuật của PM, **không phải** kết luận G5, G6 hay G7.

Môi trường: Windows 11 10.0.26300, PowerShell 5.1, .NET SDK 10.0.401, Node 22.13.0, Vitest 4.1.12, Playwright 1.66.1 với Edge, Python 3.12.14.

| Giờ | Lệnh | Mã thoát | Kết quả |
|---|---|---|---|
| 16:56:08–16:56:13 | `dotnet restore ELMS.slnx --locked-mode` | 0 | Khôi phục 2 dự án |
| 16:56:13–16:56:24 | `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi |
| 16:56:24–16:56:45 | `dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=normal"` | 0 | 16/16 đạt |
| 16:56:45–16:57:01 | `dotnet package list --project ELMS.slnx --vulnerable --include-transitive --no-restore` | 0 | Không có gói có lỗ hổng theo nguồn hiện tại |
| 16:57:05–16:58:49 | `npm.cmd ci --prefer-offline --no-fund` | 0 | 574 gói, 0 lỗ hổng |
| 16:58:50–16:58:55 | `npm.cmd run lint` | 0 | Kiểm tra kiểu đạt |
| 16:58:50–16:59:18 | `npm.cmd run build` | 0 | Tổng ban đầu 303.20 kB |
| 16:58:50–16:59:25 | `npm.cmd test` | 0 | 2 tệp, 7/7 đạt |
| 16:59:45–17:00:45 | `powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test` | 0 | `.last-run.json` báo passed, failedTests rỗng. `playwright test --list` liệt kê 17 ca trong 3 tệp |
| 16:59:46–16:59:59 | `powershell.exe -NoProfile -File .\scripts\Test-Restart.ps1` | 0 | Nhật ký, phiên và ID chi nhánh còn nguyên sau khởi động lại |

Số 17 ca E2E lấy từ lệnh liệt kê kết hợp trạng thái chung, vì script không in kết quả từng ca. Lượt này đặt LOCALAPPDATA sang thư mục tạm để không thêm DB vào thư mục Demo thật.

## Kiểm tra SQLite

Dùng `node:sqlite` mở chỉ đọc trên bản sao của 7 DB demo. Tất cả đạt integrity_check `ok`, foreign_key_check 0 dòng, chế độ WAL, không còn tệp -wal hoặc -shm ở bản gốc. Mỗi DB có 2 chi nhánh và 8 tài khoản.

| DB | Migration | Phiên | Nhật ký | SHA-256 bản gốc, trước và sau giống nhau |
|---|---:|---:|---:|---|
| 01f4f65e | 2 | 6 | 17 | 00316bc0a7955fab02dbdb0989681d55bc8de37ad7d61af514fc2df7c492cee3 |
| 1d56d899 | 2 | 14 | 43 | 294147538a5f02e839b110c37edd3c9632b03a04745bb5e2b8a568f008b9fe6c |
| 26e5b8c3 | 2 | 14 | 43 | 1fa0febc60e30ca9ecf851c2371aef2904c73756a815e7e8721e576a0111be79 |
| beb7f744 | 2 | 6 | 14 | 6f9afc32d044b104789fbad14afdcdd73c35d931da8a666f232fd31701f4c1fb |
| cc0dc9cd | 1 | 0 | 2 | 2c0f8b536e641e578f68a6e11dce9329cd2ebd8c320c55c959bec2bf3c92bc21 |
| e24be48a | 2 | 19 | 60 | fe0bb330944597c378572b8765fbeccec9363cabcf4cea200e46b951635b6a15 |
| f9148f13 | 2 | 6 | 14 | 3c83c390fe168fc2555fa0d8b4da3fec2637908e96fb1e49015944a0b2de6e0c |

`e24be48a` có giờ sửa khớp lượt G4 của 010B.1 và có 2 sự kiện `auth.password.changed`, khớp ca E2E đổi rồi đổi lại mật khẩu.

## Chưa kiểm tra

Kiểm tra độc lập G5–G7 cho 010B.1, tải lớn, nâng cấp DB cũ, sao lưu và khôi phục, E2E-01 đến E2E-11 trọn vẹn.

## Bằng chứng các lượt trước

[Dev API](../src/server/EVIDENCE.md), [Dev UI](../src/web/EVIDENCE.md), [QA](../evidence/m1/QA.md), [QC](../evidence/m1/QC.md), [Security](../evidence/m1/SECURITY.md), [khởi động lại](../evidence/m1/restart.md), [M1](M1.md).

Cập nhật 29/12/2026: 010B.1 đã được kiểm tra độc lập, xem [QA](../evidence/010B1/QA_R2.md), [QC](../evidence/010B1/QC_R2.md), [Security](../evidence/010B1/SECURITY_R2.md) và [E2E từng ca](../evidence/010B1/E2E_R2.md). Nâng cấp bản sao DB cũ đạt trong [đợt tiếp nhận](TAKEOVER_AUDIT.md).
