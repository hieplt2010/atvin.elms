# 08. UI_UX_SPEC – ĐẶC TẢ GIAO DIỆN

## 1. Nguyên tắc
- Giao diện tiếng Việt mặc định.
- Responsive desktop/tablet/mobile.
- Tác vụ thường dùng tối đa 3–4 thao tác.
- Bảng dữ liệu có tìm kiếm, lọc, sắp xếp, phân trang.
- Form có validation rõ ràng, không mất dữ liệu khi lỗi API.
- Hiển thị trạng thái bằng text + màu, không chỉ dùng màu.
- Có empty/loading/error states.
- Hỗ trợ bàn phím và độ tương phản hợp lý.

## 2. Main navigation
1. Tổng quan
2. Khách hàng
3. Địa điểm
4. Thang máy
5. Kinh doanh
6. Hợp đồng
7. Dự án & lắp đặt
8. Bảo hành
9. Kế hoạch bảo trì
10. Lệnh dịch vụ
11. Điều phối kỹ thuật
12. Báo cáo
13. Kho & vật tư
14. Chi phí & phê duyệt
15. Báo cáo/KPI
16. Thông báo
17. Quản trị

## 3. Screens MVP
| Screen | Thành phần chính |
|---|---|
| Login | username/password, lỗi xác thực |
| Đổi mật khẩu cá nhân | mật khẩu hiện tại, mật khẩu mới, xác nhận, quy tắc mật khẩu, lỗi. Đăng nhập lại sau khi đổi |
| Dashboard | KPI theo quyền/chi nhánh |
| Customer list/detail | thông tin, liên hệ, site, hợp đồng |
| Site detail | bản đồ/vị trí, tài sản |
| Asset list/detail | model, serial, QR, trạng thái, timeline |
| Contract list/detail | điều khoản, tài sản bao phủ, thời hạn |
| Project board/detail | milestone, task, tiến độ |
| Maintenance calendar | kế hoạch, occurrence |
| Service order list/detail | SLA, ưu tiên, phân công, lịch sử |
| Dispatch board | lịch và tải kỹ thuật viên |
| Technician task | nhận việc, check-in, checklist, ảnh, kết quả |
| Customer portal | tài sản, lịch sử, yêu cầu dịch vụ |
| User/role/branch admin | tài khoản, vai trò, phạm vi |
| CRM workspace | lead pipeline, opportunity, activity, survey, quotation versions/approval |
| Contract workspace | lifecycle, amendments, renewal, asset coverage, expiry alerts |
| Project control | WBS/tasks, milestones, risks/issues, installation checklist, punch list, handover |
| Warranty desk | policies, registrations, claims, eligibility, approval/rejection, history |
| Dispatch board | SLA timers, skill/availability, assignment, escalation, reassign |
| Warehouse | item catalog, receipts/issues/transfers/counts, balances, ledger, reservations, technician custody |
| Cost management | estimate/actual lines, approvals, evidence, cost analysis |
| KPI/report center | filter, drill-down, export, KPI definitions |
| Import center | upload, preview, row validation, commit, error report |
| Notification center | in-app inbox and mock email/SMS outbox |

## 4. Customer detail tabs
- Tổng quan
- Người liên hệ
- Địa điểm
- Thang máy
- Hợp đồng
- Lịch sử dịch vụ
- Tài liệu

## 5. Asset detail tabs
- Thông tin chung
- Vị trí
- Chủ sở hữu/đơn vị quản lý
- Hợp đồng & phạm vi dịch vụ
- Bảo hành
- Kế hoạch bảo trì
- Lịch sử dịch vụ
- Tệp đính kèm

## 6. Technician PWA
Mobile-first:
- Việc của tôi
- Chi tiết lệnh
- Điều hướng đến Site (không cần tích hợp bản đồ ở MVP)
- Quét QR/nhập mã tài sản
- Check-in/out
- Checklist
- Chụp/chọn ảnh
- Ghi chú/kết quả
- Xác nhận khách hàng
- Hàng đợi đồng bộ và trạng thái offline

## 7. Dashboard KPI MVP
- Tổng số thang máy đang quản lý.
- Thang máy đang hoạt động/tạm dừng.
- Lệnh dịch vụ mới/đang xử lý/quá hạn.
- Tỷ lệ hoàn thành đúng hạn.
- Bảo trì đến hạn 7/30 ngày.
- Số yêu cầu sửa chữa khẩn cấp.
- Phân bố theo chi nhánh.

## 8. Quy tắc UX
- Không hiển thị nút thao tác nếu người dùng không có quyền.
- Backend vẫn phải kiểm tra quyền; ẩn nút không phải bảo mật.
- Form hợp đồng phải cho chọn chính xác các Asset được bao phủ.
- Khi tạo ServiceOrder, tìm theo AssetCode/Serial/Site/Customer.
- Confirm trước hành động hủy/đóng/rotate QR.
