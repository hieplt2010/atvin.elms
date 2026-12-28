# QC độc lập · ELMS-002A, 006A, 010A

## Lượt 1 · FAIL về truy vết AC-M1-09

Ngày 28/12/2026, 15:18:50–15:20:26 UTC+07, Windows PowerShell 5.1.26100.9818. Xét G6 cho [bàn giao G4 phần đầu](../../project-control/M1.md) theo [quy định](../../governance/02_STAGE_GATES.md). Không xét toàn bộ M1. Không build hay chạy lại ứng dụng, không dựa vào kết luận G5.

**Mức cao · Thiếu bằng chứng trên giao diện.** [AC-M1-09 dòng 35](../../docs/21_M1_REQUIREMENTS.md) đòi hỏi thử toàn bộ ma trận AC-M1-03 bằng cả API và giao diện. Trong [8 ca trình duyệt](../../src/web/e2e/branches.spec.ts) của G4, dòng 25–61 chỉ xác minh chi tiết B với demo.global và demo.a. Dòng 63–83 kiểm tra danh sách nhưng thiếu chi tiết A/B của demo.ab, demo.empty, demo.assigned và demo.customer. Chưa chứng minh chi tiết A của demo.global và demo.a. Dòng 18 thử chưa đăng nhập bằng ID giả. Đây là thiếu sót của bằng chứng, chưa kết luận ứng dụng sai quyền.

**Bắt buộc** bổ sung thử danh sách và hai ID thật A/B cho từng hàng ma trận trên giao diện, kiểm tra đúng mã, tên hoặc từ chối mà không còn dữ liệu chi tiết. Lưu kết quả thực thi có lệnh, thời gian, môi trường, mã thoát và liên kết ca thử. Trả lại QC đối chiếu.

## Nội dung đã đối chiếu

| AC-M1 | Nguồn và bằng chứng | Nhận xét |
|---|---|---|
| 01, 02, 04, 05 | [Yêu cầu](../../docs/21_M1_REQUIREMENTS.md), [thiết kế](../../docs/22_M1_DESIGN.md) mục 5–6 và hồ sơ G1–G3 | Xét tài liệu nền. Chưa xác minh phần mềm kho, bàn giao hoặc các UC ngoài phạm vi. |
| 03, 08, 09 | Domain/Organization.cs, Application/Branches.cs, Infrastructure/BranchReader.cs, ELMS.Tests/ApiTests.cs trong src/server | Hợp vai trò có đúng quyền, lọc trước đếm và phân trang, ScopeMatrixAndQueries kiểm tra A và B, truy vấn lại sau thu hồi. Thiếu bằng chứng UI như trên. |
| 06 | Infrastructure/Database.cs, ElmsDb.cs, migration InitialIdentity và TrackingFields, [nhật ký Dev](../../src/server/EVIDENCE.md) | MigrateAsync, WAL, giới hạn chờ DB, khóa ngoại, mã duy nhất. RestartAndRevokedSessions và ProductionDoesNotSeed nằm trong bộ Release 12/12. [Lần khởi động lại đầu](restart.md) chỉ chứng minh bản trước TrackingFields. Chưa có bản sản phẩm cũ để thử nâng cấp. |
| 07, 10, 11 | Program.cs, Infrastructure/Sessions.cs, Audit.cs, [bộ thử API](../../src/server/ELMS.Tests/ApiTests.cs), [phiên Angular](../../src/web/src/app/session.ts) | Có kiểm tra từ chối, khóa, giới hạn thử, hết hạn, thu hồi, kiểm tra nhật ký và dữ liệu nhạy cảm. |
| 12 | [Hồ sơ Angular](../../src/web/EVIDENCE.md), API và M1 | Có lệnh, môi trường, mã thoát và kết quả của Dev. Kiểm tra TypeScript, build, 4 ca UI, 12 ca API và 8 ca trình duyệt. Đối chứng sai thuộc G5 độc lập. |
| BUG-001 | scripts/Start-Demo.ps1 dòng 122–169, src/web/angular.json, playwright.config.ts, proxy.json, README.md và nhật ký M1 | Đã thống nhất 45271, kiểm tra cổng bận, trang ELMS và phản hồi 401 qua proxy 5080. PM ghi chạy lại exit 0 lúc 15:17:31. QC không đóng lỗi thay PM. |

## Lệnh đọc, đối chiếu tại gốc dự án

Mỗi dòng chạy riêng bằng PowerShell trong khoảng trên, đều exit 0. Kết quả chính trong bảng và phát hiện ở trên.

```powershell
Get-Date -Format o; Get-Content project-control/M1.md,docs/21*,docs/22* -Encoding UTF8; Get-ChildItem evidence/m1 -Name;Get-ChildItem src/server,src/web -Name
Get-Content docs/21*,src/server/EVIDENCE.md,src/web/EVIDENCE.md,evidence/m1/restart.md -Encoding UTF8; Get-Content project-control/M1.md -Tail 16 -Encoding UTF8; Get-ChildItem scripts,src/server/ELMS.Api,src/server/ELMS.Tests,src/web/src/app,src/web/e2e -Name
Get-Content docs/22* -TotalCount 38 -Encoding UTF8;Get-Content src/server/EVIDENCE.md -Encoding UTF8;Get-ChildItem src/server/ELMS.Api/*/* -Recurse -Filter '*.cs' | Select-Object Name;Get-Content governance/02* -Encoding UTF8 |Select-String 'G6'
Get-Content docs/22* -Encoding UTF8 | Select-Object -Skip 38 -First 18;Get-Content src/server/ELMS.Api/Program.cs,src/server/ELMS.Api/Infrastructure/BranchReader.cs,src/server/ELMS.Api/Application/*.cs -Encoding UTF8
Get-Content src/server/ELMS.Api/Program.cs -Tail 77 -Encoding UTF8;Get-Content src/web/e2e/*.ts,src/web/src/app/session.ts -Encoding UTF8; Get-Content src/web/proxy.json -Encoding UTF8
Get-Content src/web/src/app/app.spec.ts,src/web/src/app/branches.ts -Encoding UTF8;Get-Content src/server/ELMS.Tests/ApiTests.cs -Encoding UTF8 -TotalCount 100; Select-String -Path scripts/*.ps1,src/web/playwright.config.ts,src/web/angular.json,src/web/README.md,project-control/ISSUES.md -Pattern 'BUG-001|4200|45271|5080' -Encoding UTF8
Get-Content src/server/ELMS.Api/Infrastructure/ElmsDb.cs,src/server/ELMS.Api/Infrastructure/Sessions.cs,src/server/ELMS.Api/Infrastructure/Audit.cs,src/server/ELMS.Api/Infrastructure/Database.cs -Encoding UTF8; Get-Content src/server/ELMS.Tests/ApiTests.cs -Tail 98 -Encoding UTF8
Get-Content scripts/Start-Demo.ps1 -Encoding UTF8 | Select-Object -Skip 113; Get-Content src/server/ELMS.Api/Infrastructure/Sessions.cs -Tail 42 -Encoding UTF8; Get-Content src/server/ELMS.Api/Infrastructure/Audit.cs,src/web/src/app/routes.ts,src/web/package.json,src/server/ELMS.Api/ELMS.Api.csproj -Encoding UTF8; Get-ChildItem evidence/m1 -Name; Get-Date -Format o
Get-Date -Format o; $PSVersionTable.PSVersion; Select-String -Path docs/21*,src/web/e2e/branches.spec.ts,governance/02* -Pattern 'AC-M1-09|demo\.|G6 ' -Encoding UTF8; Get-Content src/web/playwright.config.ts,src/server/ELMS.Api/Domain/Organization.cs -Encoding UTF8;Get-Content src/server/ELMS.Api/Infrastructure/Database.cs -TotalCount 45 -Encoding UTF8; Get-ChildItem evidence/m1 -Name
Get-Date -Format o; Select-String -Path src/web/e2e/branches.spec.ts -Pattern 'test\(|dd|href' -Encoding UTF8 | ForEach-Object {"$($_.LineNumber) $($_.Line)"}; Select-String -Path governance/02* -Pattern 'G6 ' -Encoding UTF8 | ForEach-Object Line; Get-Content src/server/ELMS.Api/Infrastructure/Migrations/*TrackingFields.cs -Encoding UTF8 -TotalCount 32
```

## Lượt 2 · BUG-002 · G6 PASS cho ELMS-002A, 006A, 010A

Ngày 28/12/2026, 15:23:47–15:23:52 UTC+07. QC đối chiếu độc lập trên Windows PowerShell 5.1, giữ kết luận lượt 1. [Bộ thử bổ sung](../../src/web/e2e/matrix.spec.ts) lấy hai ID thật từ dữ liệu thử, xác minh danh sách và chi tiết cả A/B. Dòng 51–70 kiểm tra chưa xác thực và xác định kỳ vọng cho sáu tài khoản bao phủ các phạm vi còn lại. Vòng lặp sau đó kiểm tra tổng, kết quả hiển thị, mã, tên, ID và tình trạng không còn dữ liệu khi bị từ chối. Khớp AC-M1-03 và AC-M1-09.

[Hồ sơ G4 sau sửa](../../project-control/M1.md) ghi kiểm tra kiểu và liệt kê 16 ca đạt, sau đó PM chạy Start-Demo.ps1 -Test trên Edge lúc 15:22:48–15:23:24, exit 0 cho 16 ca thuộc hai tệp. Đã bổ sung đủ truy vết còn thiếu của BUG-002. QC chỉ đối chiếu hồ sơ, không tự chạy lại và không xét các phần M1 khác.

Hai lệnh chỉ đọc đều exit 0.

```powershell
Get-Date -Format o;Get-Content src/web/e2e/*.ts -Encoding UTF8;Get-Content project-control/M1.md -Tail 14 -Encoding UTF8;Get-ChildItem evidence/m1 -Name;Get-Content evidence/m1/QC.md -Encoding UTF8 -TotalCount 11;Get-Date -Format o
Get-Content src/web/e2e/matrix.spec.ts -Encoding UTF8 | Select-Object -Skip 49 -First 21;Get-Date -Format o
```
