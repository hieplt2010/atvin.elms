# 16. DATA SIMULATION, SEED & DEMO SCENARIOS

## 1. Mục tiêu
MVP phải demo end-to-end dù không có nhà cung cấp ngoài, thiết bị thật hoặc dữ liệu sản xuất. Tạo dữ liệu giả lập có quan hệ hợp lệ, lưu trong SQLite và đi qua chính API/use case thật.

## 2. Seed profiles
- `Minimal`: admin, 2 branches, 3 users, 5 customers, 8 sites, 15 assets.
- `StandardDemo`: tối thiểu 4 branches, 20 customers, 35 sites, 80 assets, 12 technicians, 3 warehouses, 50 service orders, 30 maintenance occurrences, 20 leads/opportunities, 10 quotations/contracts, 5 projects.
- `StressDemo`: dữ liệu lớn hơn để thử pagination/filter/report; không dùng để benchmark production.

Seed phải deterministic (cùng seed tạo cùng dataset), có mã prefix DEMO, không chứa PII thật, không trùng khi chạy lại. Tạo bằng application seeder/seed command, không hardcode dữ liệu trong UI.

## 3. Simulator adapters
Tạo interface/adapter trong Infrastructure, mặc định `Mock` cho Development/Demo:
- Notification: ghi email/SMS giả lập vào outbox; cho phép xem trạng thái sent/failed/retry trong màn hình demo.
- GPS: dùng tọa độ mẫu, accuracy và client/server timestamps; cho phép mô phỏng denied/low accuracy/offline.
- QR: sinh token opaque và resolve qua API thật; UI có thể nhập mã thủ công khi camera không có.
- Customer confirmation: mô phỏng OTP/link xác nhận hoặc ký nhận nội bộ; ghi người, thời gian, nội dung, trạng thái, không tuyên bố chữ ký số pháp lý.
- Import data: file CSV mẫu và preview/validation; không cần kết nối hệ thống nguồn.
- External request: mock webhook/event generator nếu cần, nhưng dữ liệu sau khi nhận phải được validate và persist qua use case.
- File attachment: dùng local storage, file mẫu giả lập; kiểm tra quyền truy cập như file thật.

Không mô phỏng thay thế logic nghiệp vụ. Ví dụ notification mock vẫn phải được phát sinh từ event đúng; kho mock vẫn phải ghi stock transaction; GPS mock vẫn phải đi qua rule accuracy/exception.

## 4. Bộ kịch bản demo bắt buộc
1. Lead → opportunity → survey → quotation version 1/2 → approve → accept.
2. Accepted quotation → contract → approve/sign/activate → chọn một phần asset coverage.
3. Contract → project → tasks/milestones → installation checklist → defect/punch list → inspection → handover → create asset/warranty.
4. Asset do bên thứ ba lắp → tiếp nhận dịch vụ → không cần project lắp đặt nội bộ.
5. Warranty claim đủ điều kiện → approve → service execution → close; claim ngoài điều kiện → reject có lý do.
6. Maintenance plan → generate occurrence nhiều lần không duplicate → dispatch → technician offline execution → sync → review/close.
7. Portal request → triage → emergency escalation/SLA → assignment → repair → customer confirm.
8. Repair cần spare part → reserve → issue → use partial → return unused → stock ledger/tồn kho chính xác.
9. Repair phát sinh chi phí → submit → approve/reject → actual cost và báo cáo theo Asset/Branch.
10. Technician vắng mặt → reassign; khách không có mặt; QR hỏng; GPS denied; thiếu vật tư; offline conflict.
11. User branch A thử truy cập dữ liệu branch B; customer X thử đọc asset customer Y; phải bị từ chối.
12. Dashboard/KPI thay đổi đúng sau khi phát sinh giao dịch nguồn.

## 5. Data quality rules
- Mọi FK hợp lệ; mã nghiệp vụ unique.
- Dữ liệu hợp đồng và Asset coverage nhất quán.
- ServiceOrder phải tham chiếu Asset hợp lệ; asset external được phép.
- Stock ledger không âm trái phép; reservation/issue/return đối soát được.
- Cost lines không được cộng hai lần; approved actual cost phải truy được chứng từ/giao dịch nguồn.
- Seed không tự tạo PASS giả trong test result hoặc audit.

## 6. Demo reset
- Chỉ bật trong Development/Demo.
- Yêu cầu xác nhận hai bước; backup/export trước reset nếu cần.
- Xóa đúng dữ liệu demo, không xóa cấu hình hoặc dữ liệu người dùng ngoài phạm vi.
- Production không expose endpoint reset.

## 7. Acceptance
- Tạo DB rỗng → migrate → seed Minimal/StandardDemo thành công.
- Chạy seed lần hai không nhân đôi dữ liệu.
- Mọi kịch bản demo có script bước chạy, tài khoản/role demo, dữ liệu đầu vào, kết quả mong đợi và test evidence.
- Mock adapter có thể thay bằng adapter thật sau này mà không sửa Domain/Application rules.
