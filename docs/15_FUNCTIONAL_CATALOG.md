# 15. FUNCTIONAL CATALOG – DANH MỤC CHỨC NĂNG CHI TIẾT

Đây là baseline chức năng bắt buộc. PM/BA phải tạo Work Item và Acceptance Criteria cho từng nhóm. Mỗi chức năng phải có list/detail/create/edit, tìm kiếm/lọc/phân trang, validation, trạng thái, permission, audit, API, UI, test và báo cáo liên quan; chỉ bỏ mục nào thực sự không áp dụng và phải ghi lý do.

## F01. IAM & tổ chức
- Đăng nhập/đăng xuất, đổi/quên mật khẩu (luồng reset local/demo), khóa/mở tài khoản, reset mật khẩu bởi admin.
- User, role, permission theo module/action, gán nhiều role, phạm vi Global/Branch/Assigned/Customer.
- Chi nhánh, phòng ban, đội kỹ thuật, nhân viên, hồ sơ kỹ năng/chứng chỉ, trạng thái làm việc, lịch làm việc/ca và phân công đội.
- Ma trận quyền có màn hình quản trị; kiểm tra quyền ở API và data query.

## F02. Customer & Site
- Customer cá nhân/tổ chức; mã tự sinh/kiểm tra trùng; nhiều contact; phân loại, nguồn, trạng thái, người phụ trách, chi nhánh.
- Site nhiều địa chỉ/liên hệ, tọa độ, hướng dẫn tiếp cận, giờ làm việc, ghi chú an toàn.
- Timeline tương tác, tài liệu, hợp đồng, dự án, asset, service history.
- Merge/đánh dấu trùng chỉ bởi quyền phù hợp, lưu audit; không xóa cứng dữ liệu đã phát sinh nghiệp vụ.

## F03. Product catalog & Elevator Asset
- ProductModel: hãng, model, tải trọng, tốc độ, số tầng/điểm dừng, loại truyền động, thông số kỹ thuật, tài liệu.
- ElevatorAsset: AssetCode, serial, model, Site, chủ sở hữu/đơn vị quản lý, đơn vị lắp đặt, ngày lắp/bàn giao, trạng thái, ảnh/tài liệu.
- Asset do công ty hoặc bên thứ ba lắp; tiếp nhận bảo trì ngoài.
- Lịch sử di chuyển, đổi chủ, thay đổi trạng thái, thay thế linh kiện, QR rotate/revoke, in QR.
- Tìm theo mã, serial, khách hàng, Site, model; timeline vòng đời.

## F04. CRM & báo giá
- Lead capture: nguồn, chiến dịch, người liên hệ, nhu cầu, ngân sách dự kiến, vùng/chi nhánh, owner.
- Qualification, assign/reassign, follow-up task, lịch sử cuộc gọi/gặp/email ghi nhận, ghi chú.
- Opportunity pipeline cấu hình được; stage, probability, expected close date, estimated value, lost reason, competitor.
- Khảo sát: lịch, người khảo sát, checklist, kết quả, ảnh/tài liệu, cấu hình thang/điều kiện hiện trường.
- Quotation: nhiều dòng hàng/dịch vụ, số lượng, đơn giá, chiết khấu, thuế suất, tổng tiền, hiệu lực, điều khoản, version, trạng thái Draft/Submitted/Approved/Rejected/Sent/Accepted/Expired/Cancelled.
- So sánh phiên bản, phê duyệt theo hạn mức, xuất/in báo giá; từ báo giá accepted tạo hợp đồng không nhập lại dữ liệu.

## F05. Contract & Service Agreement
- Soạn hợp đồng từ báo giá hoặc tạo trực tiếp; số hợp đồng, loại, giá trị, điều khoản, ngày ký/hiệu lực/hết hạn, người phụ trách.
- Trạng thái Draft → Review → Approved → Signed/Active → Suspended/Expired/Terminated; lưu lý do và lịch sử.
- Contract items, phụ lục, gia hạn, điều chỉnh giá/phạm vi, đính kèm tài liệu.
- Chọn chính xác từng ElevatorAsset được bao phủ; phạm vi, tần suất, SLA, loại dịch vụ, mức miễn phí/ngoài phạm vi, thời gian hiệu lực.
- Cảnh báo sắp hết hạn, hết hạn; không tạo bảo trì theo hợp đồng hết hiệu lực trừ khi được override có lý do.

## F06. Project & Installation
- Tạo project từ hợp đồng; WBS/tasks, milestone, baseline/due date, người phụ trách, tiến độ, dependency, risk/issue.
- Kế hoạch lắp đặt theo Site/Asset; checklist công việc, nhật ký thi công, nhân lực, vật tư dự kiến/đã sử dụng.
- Kiểm tra chất lượng, punch list, lỗi tồn tại, kiểm định/biên bản theo tài liệu demo, nghiệm thu nội bộ/khách hàng.
- Handover: hồ sơ, tài liệu hướng dẫn, thông số, biên bản, chữ ký xác nhận mô phỏng, ngày bàn giao.
- Chỉ tạo/activate Asset chính thức theo rule bàn giao; truy vết Contract → Project → Installation → Asset → Warranty.

## F07. Warranty
- Chính sách bảo hành theo model/hợp đồng/Asset; thời hạn và điều kiện.
- Đăng ký bảo hành khi bàn giao; ngày bắt đầu/kết thúc, phạm vi và ngoại lệ.
- Warranty claim: tiếp nhận, phân loại, xác minh hiệu lực, xác định lỗi thuộc/không thuộc bảo hành, duyệt/từ chối có lý do, thực hiện, kết quả, chi phí ngoài phạm vi.
- Tra cứu lịch sử claim và ảnh/tài liệu.

## F08. Maintenance Planning
- MaintenancePlan theo Asset/ServiceAgreement; chu kỳ, checklist template/version, thời gian dự kiến, kỹ năng cần có, SLA.
- Sinh occurrence theo khoảng thời gian; idempotent; dời/hủy có lý do; lịch calendar và danh sách đến hạn/quá hạn.
- Tự sinh hoặc cho phép điều phối tạo ServiceOrder; ngăn tạo trùng; ghi nhận missed visit và reschedule.

## F09. Service Desk, Repair & FSM
- Tiếp nhận từ portal, CSKH, nội bộ; request type, nguồn, asset, mức độ, an toàn, mô tả, ảnh/video/tệp.
- Triage, duplicate detection, severity/priority, SLA response/restore/resolve, escalation, thông báo quá hạn.
- Tạo Work Order/ServiceOrder; loại PM/CM/Repair/Inspection/Installation/Warranty; trạng thái và transition có guard.
- Dispatch board: lịch, năng lực/kỹ năng, vùng/chi nhánh, tải công việc, assign team/technician, reassign, leave/absence.
- Technician accept/reject có lý do; start/pause/resume/complete; waiting customer/parts/approval; nhiều lần execution.
- Chẩn đoán, nguyên nhân gốc, phương án, kết quả sửa, kiểm thử an toàn/vận hành, khuyến nghị, follow-up.
- Supervisor review, khách hàng xác nhận hoặc ghi nhận từ chối/không có mặt, close/cancel/reopen theo quyền.

## F10. Warehouse & Spare Parts
- Item catalog, SKU, nhóm, đơn vị tính, barcode, tương thích model/asset, min/max/reorder level, active/inactive.
- Warehouse và bin/location; tồn theo kho/vị trí/lô/serial nếu mặt hàng yêu cầu.
- Nhập kho từ phiếu nhập/điều chỉnh/hoàn trả; xuất kho theo phiếu xuất/ServiceOrder/Project; chuyển kho; kiểm kê; điều chỉnh có lý do và phê duyệt.
- Reservation/allocate cho Work Order; issue cho technician; return unused/defective; scrap theo phê duyệt.
- Stock ledger append-only; không sửa trực tiếp số tồn. On-hand, reserved, available, in-transit tính từ giao dịch hoặc snapshot có đối soát.
- Chặn xuất âm trừ khi role được cấp và có override audit; cảnh báo tồn thấp.

## F11. Cost Management
- Bảng định mức labor rate, travel rate, material cost và expense category theo thời gian hiệu lực.
- Ước tính chi phí/quotation; budget dự án; actual cost từ vật tư xuất dùng, giờ công, đi lại và chi phí khác.
- Gắn cost line với Project, ServiceOrder, ServiceExecution, Asset, Customer, Branch.
- Workflow submit/review/approve/reject; lưu chứng từ/tệp; phân biệt billable/non-billable, warranty/contract/out-of-contract.
- Tổng hợp estimated vs actual, cost per service, cost per asset, gross margin tham khảo. Không thay thế kế toán tổng hợp.

## F12. Technician PWA & offline
- My work, lịch, chi tiết asset/site, checklist, file hướng dẫn, QR scan/manual code, GPS check-in/out, ảnh, notes, parts used, labor time, expenses, customer confirmation.
- Offline bootstrap chỉ dữ liệu được cấp; lưu operation và attachment trong IndexedDB; hiển thị pending/synced/conflict/rejected.
- Retry idempotent, xử lý conflict, không mất dữ liệu khi refresh/reopen; cảnh báo logout khi pending.

## F13. Customer Portal
- Tài khoản khách hàng; mời/kích hoạt/khóa; liên kết đúng Customer/Site/Asset grants.
- Tra cứu Asset, phạm vi hợp đồng, lịch bảo trì, trạng thái yêu cầu, lịch sử service, tài liệu được cấp.
- Tạo service request, upload ảnh, theo dõi SLA/status, xác nhận kết quả hoặc phản hồi.
- Không cho truy cập dữ liệu khách hàng khác dù biết ID/URL.

## F14. Notification, document & audit
- Notification center, template, event trigger, read/unread, retry/failure.
- Email/SMS mock adapter ghi message vào outbox/log; không gửi thật nếu chưa cấu hình provider và có approval.
- Attachments: upload/download, metadata, version, access control, checksum, file type/size validation.
- Audit log cho login/admin, quyền, hợp đồng, chi phí, kho, trạng thái lệnh, dữ liệu nhạy cảm; lọc PII.

## F15. Dashboard, KPI & reports
- Dashboard theo vai trò và data scope; drill-down từ KPI đến danh sách nguồn.
- Sales funnel, conversion, forecast; quotation win/loss.
- Project progress, on-time handover, installation defect.
- Asset base/status/age, warranty expiry.
- Maintenance due/overdue, compliance, PM completion.
- Service volume, SLA response/resolve, first-time-fix, reopen, backlog, emergency.
- Warehouse on-hand/reserved/available, stock movement, low stock, consumption by service/project.
- Cost estimate vs actual, cost by asset/service/branch, warranty vs billable.
- Technician workload, utilization, on-time completion, first-time-fix, rework, travel/labor hours; định nghĩa công thức minh bạch.
- Filter date range, branch, service type, customer, asset, technician; export CSV nếu có quyền.

## F16. System configuration & data operations
- Numbering rules, status/reason catalogs, checklist templates/versioning, SLA rules, approval limits, notification templates, business calendar/holiday.
- Import/export master and transaction data with preview/validation/error report; no silent partial import.
- Demo data reset chỉ ở Development/Demo, có cảnh báo và không khả dụng Production.

## Cross-functional mandatory behavior
- Mọi danh sách có paging/filter/sort/empty/loading/error state.
- Mọi mutation có validation, permission, audit và feedback.
- State transition dùng command riêng, không cho client tự gửi status tùy ý.
- Không xóa lịch sử tài chính/kho/dịch vụ đã phát sinh.
- Mọi số liệu dashboard phải truy được dữ liệu nguồn và có định nghĩa công thức.
