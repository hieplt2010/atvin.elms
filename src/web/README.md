# ELMS · Cổng nội bộ M1

ELMS-002A, 006A, 010A · Giao diện tiếng Việt cho đăng nhập, đọc danh sách và chi tiết chi nhánh, đăng xuất. [Yêu cầu](../../docs/21_M1_REQUIREMENTS.md) và [thiết kế](../../docs/22_M1_DESIGN.md).

ELMS-010B.1 · Người đã đăng nhập chọn **Đổi mật khẩu** trên thanh đầu trang, kể cả người không được đọc chi nhánh. Nhập mật khẩu hiện tại, mật khẩu mới và xác nhận rồi chọn **Lưu mật khẩu**. Sau khi đổi, đăng nhập lại trên mọi thiết bị. Nếu mất mạng khi gửi, đăng nhập lại để xác nhận kết quả. Mỗi trường tối đa 1.024 ký tự, nội dung dán dài hơn được giữ nguyên và báo lỗi trước khi gửi. Khi tài khoản vừa có thay đổi khác (409), mật khẩu chưa được đổi và cần đăng nhập lại. Xem [AC-010B-01](../../docs/23_IAM_ADMIN_REQUIREMENTS.md) và [TC-010B-01](../../docs/24_IAM_ADMIN_DESIGN.md).

ELMS-010C.1 · Mục **Người dùng** và **Vai trò** xuất hiện trên thanh đầu trang theo quyền. Tạo vai trò, đánh dấu quyền trong ma trận, tạo người dùng rồi cấp vai trò kèm phạm vi. Phải bấm **Xem trước** trước khi lưu vai trò của người dùng. Khi người khác vừa sửa cùng dữ liệu hoặc mất mạng lúc lưu, bấm **Tải bản mới** trước khi sửa tiếp. Người chỉ có quyền sửa tên chi nhánh mở liên kết theo định danh ở cuối trang chi nhánh.

## Chạy cục bộ

Từ thư mục src/web, với Node 22.13.0, npm 11.4.1 và API thử nghiệm đang lắng nghe tại 127.0.0.1:5080, dùng PowerShell.

```powershell
$env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"
npm.cmd ci
npm.cmd start
```

Mở http://127.0.0.1:45271. Thông tin xác thực thử lấy từ môi trường thử, không lưu vào tệp dự án. Phiên chỉ ở bộ nhớ, khi tải lại cần đăng nhập lại. Không dùng máy chủ phát triển cho môi trường thật.

## Kiểm tra

```powershell
npm.cmd run lint
npm.cmd run build
npm.cmd test
npm.cmd run e2e
```

Lệnh lint kiểm tra kiểu TypeScript cho mã ứng dụng và bộ thử. Lệnh build kiểm tra thêm mẫu Angular. Unit test dùng dữ liệu cô lập, không cần API chạy. Bộ E2E dùng Edge đã cài, hoặc đặt ELMS_BROWSER thành chrome. Cần hai máy chủ đang chạy, dữ liệu demo theo mục 2 của tài liệu 22 và ELMS_DEMO_PASSWORD được cấp cho tiến trình E2E. Không nhập mật khẩu vào dòng lệnh. Không chạy song song trên cùng DB. Có thể dùng scripts/Start-Demo.ps1 -Test từ gốc dự án để điều phối thay cho việc chạy thủ công.

## Truy vết

- AC-M1-03, 07, 09, 10 · src/app/session.ts, routes.ts, login.ts, login.html. Xác thực qua API, phiên chỉ trong bộ nhớ, chuyển trang khi hết hạn. Quyền do máy chủ quyết định.
- AC-M1-08, 09 · src/app/branches.ts, branches.html. Tìm kiếm, mã chính xác, sắp xếp và phân trang gửi tới API. Nhấn Tìm để áp dụng. Bộ lọc đặt lại khi rời trang. Yêu cầu cũ bị hủy khi truy vấn mới bắt đầu.
- AC-M1-12 · src/app/app.spec.ts, e2e/branches.spec.ts và e2e/matrix.spec.ts. Luồng E2E-10 mới kiểm phần đọc chi nhánh. Nhật ký, DB, khóa, thu hồi quyền và kiểm tra phiên máy chủ thuộc bộ thử API.
- AC-010B-01 · src/app/change-password.ts, change-password.spec.ts và e2e/password.spec.ts. Lệnh POST /api/v1/auth/change-password chỉ gửi ba trường. Ca trình duyệt đổi mật khẩu demo.customer trên DB thử riêng, kiểm tra hai phiên và đổi lại khi kết thúc. Chỉ chạy trên DB thử mới, không dùng DB demo cần giữ. Khi lượt chạy gián đoạn có thể chưa đổi lại, hãy khởi tạo DB thử mới cho lượt sau. Không có migration mới hoặc phụ thuộc mới.
- AC-IAM-01, 02 và AC-010C-01, 02, 03 · src/app/data.ts (danh sách, tải bản ghi), src/app/admin/shared.ts (lệnh lưu, thông báo theo mã lỗi, chọn chi nhánh), users.ts, roles.ts, grants.ts, rename.ts và preview.ts (xem trước, hàm thuần). Kiểm thử tại preview.spec.ts, admin.spec.ts và e2e/admin.spec.ts. Bộ E2E cần tài khoản demo.admin và demo.admin.a, đổi tên DEMO-B rồi trả lại tên cũ. Mỗi lượt tạo một người dùng và hai vai trò mới, chỉ chạy trên DB thử.

Hoàn tác trên máy phát triển bằng cách dừng máy chủ Angular. Không có migration phía giao diện. Trước khi thay gói đã triển khai cần giữ bản phân phối web trước đó và đối chiếu khả năng tương thích API.
