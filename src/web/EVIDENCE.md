# ELMS-002A, 006A, 010A · Kiểm tra Dev UI

Ngày 28/12/2026, UTC+07, Windows NT 10.0.26300 x64, PowerShell 5.1, Node 22.13.0, npm 11.4.1. Lệnh chạy từ gốc dự án sau thiết lập dưới đây.

```powershell
$env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"
Set-Location src/web
$env:NG_CLI_ANALYTICS='false'
```

## Khởi tạo và phát hiện phụ thuộc

| Giờ bắt đầu | Lệnh | Mã thoát | Kết quả chính |
|---|---|---|---|
| 15:03:36 | `npm.cmd install --no-fund --fetch-retries=2` | 1 | npm lỗi nội bộ edgesOut trong Arborist khi giải phụ thuộc Vitest |
| 15:05:04 | `npm.cmd install --no-fund --prefer-offline --legacy-peer-deps` | 0 | 574 gói cài lần đầu. 18 cảnh báo, 5 cao, 13 trung bình |
| 15:08:04 | `npm.cmd audit --omit=dev` | 0 | found 0 vulnerabilities |
| 15:08:05 | `npm.cmd ci --prefer-offline --no-fund` | 1 | EUSAGE, thiếu 3 mục @emnapi trong tệp khóa |
| 15:08:12 | `npm.cmd install --package-lock-only --prefer-offline --no-fund` | 0 | Bổ sung mục khóa, dùng lại kiểm tra phụ thuộc mặc định |
| 15:08:14 | `npm.cmd ci --prefer-offline --no-fund` | 0 | added 577 packages, 18 cảnh báo ở công cụ phát triển. Xong 15:11:02 |
| 15:10:09 | `node node_modules/typescript/bin/tsc --noEmit -p tsconfig.spec.json` | 2 | Kiểm tra sớm khi npm ci đang ghi, TS2307 thiếu @angular/common/http và kiểu RxJS. Kiểm tra lại sau khi cài xong bằng lint |
| 15:11:20 | `npm.cmd run lint` | 0 | Kiểm tra TypeScript ứng dụng và ca thử |
| 15:11:26 | `npm.cmd run build` | 0 | Initial total 297.31 kB, Estimated transfer size 78.18 kB |
| 15:12:03 | `npm.cmd test` | 0 | Test Files 1 passed (1), Tests 4 passed (4), Duration 4.91s |

Bộ kiểm thử trình duyệt yêu cầu API và giao diện chạy đồng thời theo README. PM điều phối lượt chạy tích hợp và lưu bằng chứng trong hồ sơ M1. Kết quả tại đây thuộc Dev UI, không thay thế QA, QC hay Security.

## BUG-001 và kiểm tra lại sau cập nhật công cụ

PM duyệt đổi cổng UI thành 45271 do xung đột cổng 4200 với ứng dụng khác. Đã đổi đồng bộ cấu hình Angular, Playwright và README. PM và Architect duyệt ghi đè phiên bản phụ thuộc gián tiếp của công cụ xây dựng để xử lý cảnh báo npm. Giữ nguyên Angular và semver 6 của Babel.

| Giờ bắt đầu | Lệnh | Mã thoát | Kết quả chính |
|---|---|---|---|
| 15:12:57 | `npm.cmd install --prefer-offline --no-fund` | 0 | changed 17 packages, and audited 575 packages, found 0 vulnerabilities |
| 15:13:59 | `npm.cmd ls` | 0 | Angular 21.2.28, CLI và build 21.2.34, Vitest 4.1.12, jsdom 27.4.0, Playwright 1.66.1 |
| 15:14:19 | `npm.cmd audit` | 0 | found 0 vulnerabilities |
| 15:14:35 | `npm.cmd audit --omit=dev` | 0 | found 0 vulnerabilities |
| 15:14:49 | `npm.cmd run lint` | 0 | tsc --noEmit cho ứng dụng và ca thử |
| 15:15:24 | `npm.cmd run build` | 0 | Initial total 297.31 kB, Estimated transfer size 78.18 kB |
| 15:16:19 | `npm.cmd test` | 0 | Test Files 1 passed (1), Tests 4 passed (4), Duration 10.25s, kết thúc 15:16:52 |

Cài lại độc lập từ đúng cặp tệp khóa và khai báo gói của dự án, trong thư mục tạm riêng dưới src/web để không ảnh hưởng máy chủ thử nghiệm của PM. Ngày 28/12/2026 từ 15:13:42 tới 15:16:47, mã thoát 0. Kết quả `added 574 packages, and audited 575 packages` và `found 0 vulnerabilities`.

```powershell
New-Item -ItemType Directory -Path .angular/verify -ErrorAction Stop | Out-Null
Copy-Item package.json,package-lock.json -Destination .angular/verify
Set-Location .angular/verify
Get-Date -Format o
npm.cmd ci --prefer-offline --no-fund
$e=$LASTEXITCODE
Get-Date -Format o
exit $e
```

## ELMS-010B.1 · AC-010B-01 và TC-010B-01

Ngày 28/12/2026, UTC+07, cùng môi trường Windows PowerShell và thư mục src/web nêu trên.

| Giờ | Lệnh | Mã thoát | Kết quả |
|---|---|---|---|
| 15:26:53 | `npm.cmd run lint` | 0 | Kiểm tra kiểu mã ứng dụng và ca thử |
| 15:26:57 | `npm.cmd run build` | 0 | Initial total 303.20 kB, Estimated transfer size 79.44 kB |
| 15:27:03 | `npm.cmd test` | 0 | Test Files 2 passed (2), Tests 7 passed (7), Duration 2.44s |
| 15:27:27 | `.\node_modules\.bin\tsc.cmd --noEmit --strict --skipLibCheck --target es2022 --module preserve e2e/password.spec.ts` | 0 | Không có lỗi kiểu |
| 15:27:28 | `.\node_modules\.bin\playwright.cmd test --list` | 0 | Total: 17 tests in 3 files |

Ba ca mới trong bộ thử đơn vị kiểm tra thiếu trường, trùng mật khẩu cũ, xác nhận lệch, giữ khoảng trắng, chống gửi lặp, xóa dữ liệu, báo chính sách, hạn chế thử và lỗi mạng. Lệnh liệt kê Playwright chưa chạy trình duyệt. PM điều phối lượt tích hợp thật với API, bằng chứng riêng trong [hồ sơ M1](../../project-control/M1.md).

## ELMS-010B.1 · Sửa BUG-005

Ngày 29/12/2026, UTC+07, cùng môi trường và thư mục src/web.

| Giờ | Lệnh | Mã thoát | Kết quả |
|---|---|---|---|
| 09:48:36–09:48:55 | `npm.cmd run lint` | 0 | Không có lỗi kiểu |
| 09:48:55–09:49:23 | `npm.cmd run build` | 0 | Initial total 302.82 kB, Estimated transfer size 79.39 kB |
| 09:49:23–09:49:47 | `npm.cmd test` | 0 | Test Files 2 passed (2), Tests 9 passed (9) |
| 09:48:36–09:49:52 | `npm.cmd test` trên bản sao tạm dùng change-password.ts tại commit b9e9ad3 | 1 | Tests 2 failed, 7 passed (9). Hai ca BUG-005 thất bại như mong đợi |
| 09:50:07–09:51:52 | `powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test` từ gốc dự án | 0 | LOCALAPPDATA trỏ vào thư mục tạm. Playwright hoàn tất, mã 0 |

Hai ca mới kiểm tra không còn maxlength, báo lỗi và không gửi khi từng trường vượt 1.024 ký tự, gửi được đúng 1.024, và thông báo riêng cho 409 kèm kết thúc phiên. Ca chạy trên jsdom, chưa có ca dán bằng trình duyệt thật.

## ELMS-010C.1 · Màn hình quản trị

Ngày 29/12/2026, UTC+07, cùng môi trường và thư mục src/web, Node 22.13.0. TEMP và TMP trỏ vào thư mục thử riêng trên ổ D. Theo mục 3A của [thiết kế](../../docs/24_IAM_ADMIN_DESIGN.md). Đây là kết quả của Dev UI, không thay thế QA, QC hay Security.

| Giờ | Lệnh | Mã thoát | Kết quả |
|---|---|---|---|
| 15:24:15–15:24:19 | `npm run lint` | 0 | Không có lỗi kiểu |
| 15:24:19–15:24:24 | `npm run build` | 0 | Bản production, Initial total 359.95 kB, Estimated transfer size 90.94 kB, không có cảnh báo |
| 15:24:24–15:24:33 | `npm test` | 0 | Test Files 4 passed (4), Tests 30 passed (30). Gồm 9 ca cũ giữ nguyên và 21 ca mới |
| 15:24:33–15:24:34 | `node node_modules/typescript/bin/tsc --noEmit --strict --skipLibCheck --target es2022 --module preserve e2e/admin.spec.ts` | 0 | Không có lỗi kiểu |
| 15:24:34–15:24:35 | `node node_modules/@playwright/test/cli.js test --list` | 0 | Total: 18 tests in 4 files |

Giờ bắt đầu của lệnh lint là ước lượng, các mốc khác lấy từ lượt chạy.

**E2E trên API thật: chưa chạy tại lượt bàn giao này của Dev UI.** Bổ sung sau bàn giao: PM chạy `scripts/Start-Demo.ps1 -Test` lúc 15:32–15:33, mã thoát 0. QA chạy lại 22:01–22:03, 18/18, xem [từng ca](../../evidence/010C1/QA.md).

**Tập dượt với API giả, không phải bằng chứng tích hợp.** 15:24:36–15:24:58, Playwright chạy admin, branches và matrix trên bản build production với một máy chủ giả trong bộ nhớ do Dev UI viết theo mục 3A.4, đặt ngoài dự án. Mã thoát 0, 17 ca đạt. Lượt này chỉ cho thấy bộ chọn, luồng màn hình và bố cục hoạt động. Quyền, giao dịch, nhật ký và SQLite chưa được kiểm. Năm màn hình danh sách người dùng, tạo người dùng, vai trò, ma trận và cấp vai trò không tràn ngang ở 390 px và 1.200 px. Màn hình sửa tên chi nhánh được đo ở 390 px. Chi tiết người dùng chưa đo riêng.

| AC | Ca Vitest | Ca E2E chờ chạy trên API thật |
|---|---|---|
| AC-IAM-01 | Menu theo quyền, lọc và thử lại, 403 và 404 xóa dữ liệu, đổi phiên | Danh sách theo phạm vi A, từ chối trang vai trò |
| AC-IAM-02 | 409 giữ lựa chọn và khóa lưu, mất mạng khi lưu | R1 bằng hai ngữ cảnh trình duyệt |
| AC-010C-01 | Tạo người dùng, xóa mật khẩu sau khi gửi, trùng tên, tạo vai trò, trùng mã | Tạo, tìm, chi tiết, đổi tên hiển thị, trùng mã khác hoa thường. Liên kết hồ sơ chuyển 010D.1 |
| AC-010C-02 | TC-010C-02c gồm 5 ca xem trước, cấp vai trò, ma trận, sửa tên chi nhánh không cần quyền xem | Đọc A sửa B, thêm rồi bỏ đọc B, gỡ vai trò đọc cuối trên phiên cũ |
| AC-010C-03 | Bắt buộc chọn phạm vi, dòng thiếu phạm vi, chỉ đọc và quyền bị ẩn, vai trò đang giữ | Quản trị chi nhánh A bị giới hạn |
| AC-010C-04 | Không thuộc giao diện | Không thuộc giao diện, kiểm ở bộ thử API |

Ca thử đã phát hiện và Dev UI đã sửa hai lỗi trước khi bàn giao: hai biểu mẫu sửa tên vai trò và chi nhánh thiếu nhóm điều khiển nên trình duyệt sẽ gửi biểu mẫu theo cách mặc định, và bộ chặn rời trang đọc màn hình đã bị hủy khi phiên kết thúc. Lỗi thứ hai cũng có thể gặp ở màn hình đổi mật khẩu nên đã đổi thứ tự kiểm tra tại đó.
