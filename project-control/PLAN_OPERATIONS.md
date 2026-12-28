# PM-09 · Kế hoạch vận hành ELMS

Đề xuất của DevOps cho ELMS-000, G0 đang chờ. Căn cứ [backlog](BACKLOG.md), [vận hành](../docs/12_DEPLOYMENT_AND_OPERATIONS.md), [dữ liệu mẫu](../docs/16_DATA_SIMULATION_AND_DEMO.md) và [nghiệm thu](../docs/20_END_TO_END_ACCEPTANCE.md). Chưa cài đặt, build, chạy kiểm thử hay triển khai.

## Kiểm kê tại thư mục gốc

Ngày 28/12/2026, 14:52:38–14:53:14 +07, Windows NT 10.0.26300.0 x64, PowerShell 5.1.26100.9818.

| Lệnh | Mã thoát | Kết quả chính |
|---|---|---|
| `dotnet --list-sdks` | 0 | SDK 10.0.401 |
| `node --version` | 0 | v16.14.0 |
| `npm.cmd --version` | 0 | 8.3.1 |
| `ng.cmd version` | 0 | Angular CLI 10.2.1 toàn máy, chưa xác định phiên bản Angular của ứng dụng |
| `git --version` | 0 | 2.47.0.windows.1 |
| `git status --short` | 1 | fatal: not a git repository (or any of the parent directories): .git |

Chưa có dự án để xác minh khả năng build hoặc lịch sử Git để nhận diện bản phát hành. PM và kiến trúc sư cần xác định nguồn mã chuẩn, chọn bộ Angular, Node và npm tương thích rồi cố định phiên bản bằng cấu hình dự án và tệp khóa. Chưa xác minh EF Core hay môi trường máy chủ.

## Lộ trình và tiêu chí kiểm tra

| Hạng mục và phụ thuộc | Phụ trách và đầu ra | Cách kiểm chứng |
|---|---|---|
| ELMS-002 sau 001, 003 và 005 | Kiến trúc sư và Dev chuẩn bị API .NET 10, Angular, EF Core và SQLite. DevOps lập quy trình build trên môi trường sạch. | Khôi phục gói theo tệp khóa, build, kiểm tra mã, chạy thử giao diện gọi API ghi dữ liệu mẫu. Khởi động lại, đọc đúng dữ liệu và kiểm tra trạng thái dịch vụ. |
| ELMS-006 sau 001 và 002 | QA lập bộ kiểm thử, DevOps tích hợp chạy tự động với DB và thư mục tệp riêng từng lượt. | Đối chiếu UC → AC → UI → API → DB → quyền → ca kiểm thử → bằng chứng. Kiểm tra lỗi quyền, ghi trùng và khả năng phát hiện ca thất bại. Mở rộng theo từng lát cắt. |
| ELMS-007 sau 006 và F01–F16 | QA chạy E2E-01–11, QC đối chiếu độ bao phủ. DevOps cung cấp môi trường thử và bản đóng gói có mã nhận diện. | Chạy Minimal và StandardDemo hai lần trên các DB riêng, xác minh số lượng và liên kết không đổi. Demo qua API thật, đối soát kho, chi phí, KPI và nhật ký. Lưu bằng chứng thiết bị cho E2E-07, gồm mở lại ngoại tuyến, đồng bộ lặp và xung đột. |

Chỉ Dev được giao phụ trách lược đồ mới sửa migration, theo thứ tự. Có thể chuẩn bị kịch bản và dữ liệu thử song song. Sau G4 từng hạng mục, QA G5 và QC G6 đánh giá độc lập, Security G7 theo rủi ro. Ghi mã bản dựng, thời gian, môi trường, lệnh, mã thoát, kết quả mong đợi và thực tế, báo cáo, ảnh đã che dữ liệu nhạy cảm và liên kết lỗi cùng lần kiểm tra lại.

## Diễn tập nâng cấp và hoàn tác trước G8

1. Dùng một API ghi SQLite trên đĩa cục bộ bền vững, bật WAL, giới hạn quyền tài khoản dịch vụ. Tách DB và tệp khỏi thư mục phát hành. Bật HTTPS, lưu bí mật ngoài mã nguồn và tắt đặt lại dữ liệu demo trên production.
2. Thử migration từ DB trống và bản trước. Khi chưa có bản trước, ghi rõ phần chưa kiểm chứng để PM xử lý. Tạm dừng ghi, đồng bộ và tác vụ nền. Sao lưu nhất quán SQLite bằng cơ chế sao lưu SQLite cùng thư mục tệp, ghi thời gian, mã kiểm tra và lưu ngoài máy chủ. Giữ bản ứng dụng và cấu hình cũ.
3. Chạy migration một lần, kiểm tra khóa ngoại, số bản ghi, tệp, quyền, nhật ký và đối soát báo cáo. Kiểm tra hàng đợi IndexedDB từ bản cũ, giữ thao tác chưa đồng bộ. Chỉ mở ghi sau kiểm tra nhanh đạt.
4. Nếu lỗi, giữ dừng ghi, bảo toàn dữ liệu mới để đối soát, phục hồi bản ứng dụng, cấu hình, DB và tệp tương ứng trên vùng riêng. Kiểm tra tính toàn vẹn, đọc tệp và đồng bộ không trùng trước khi chuyển lại. Ghi thời gian phục hồi và mức mất dữ liệu so với mục tiêu chủ dự án duyệt.
5. PM xét G8 khi có bằng chứng migration, phục hồi, E2E, G5/G6 đạt, G7 đạt hoặc không áp dụng có lý do và không còn lỗi chặn, nghiêm trọng hoặc cao. Cần phê duyệt riêng trước phát hành. Theo dõi độ trễ API, khóa DB, dung lượng, tác vụ lỗi và đồng bộ sau phát hành.
