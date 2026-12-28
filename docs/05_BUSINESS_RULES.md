# 05. BUSINESS RULES – QUY TẮC NGHIỆP VỤ

## Customer / Site / Asset
- BR-001: CustomerType chỉ nhận Individual hoặc Organization.
- BR-002: Một Customer có thể có nhiều Site.
- BR-003: Một Site có thể có nhiều ElevatorAsset.
- BR-004: Site có thể được tạo trước khi ký hợp đồng.
- BR-005: Asset phải có AssetCode duy nhất.
- BR-006: Asset có InstallerType độc lập với đơn vị đang bảo trì.
- BR-007: Không được ghi nhận hoàn thành dịch vụ nếu chưa xác định tài sản được xử lý.
- BR-008: Thay đổi vị trí/chủ sở hữu/trạng thái quan trọng phải có lịch sử.

## Contract / Coverage
- BR-009: Hợp đồng không mặc nhiên bao phủ tất cả thang máy tại Site.
- BR-010: Phạm vi bảo hành/bảo trì phải liên kết đến từng Asset.
- BR-011: Thời hạn hiệu lực dịch vụ phải được kiểm tra tại thời điểm tạo/đóng ServiceOrder.
- BR-012: Dịch vụ ngoài hợp đồng phải ghi rõ nguồn yêu cầu và cơ chế tính phí.
- BR-013: Một Customer có thể có nhiều hợp đồng còn hiệu lực.

## Service execution
- BR-014: ServiceOrder phải có loại công việc, mức ưu tiên, tài sản và người/đội phụ trách.
- BR-015: Chỉ người được phân công hoặc người có quyền điều phối mới được nhận/ghi nhận công việc.
- BR-016: Không đóng lệnh khi thiếu checklist bắt buộc, kết quả, thời gian và dữ liệu xác nhận theo cấu hình.
- BR-017: Ảnh/tệp đính kèm phải gắn với ServiceExecution hoặc ServiceOrder và có metadata.
- BR-018: GPS có thể thiếu hoặc không chính xác; lưu accuracy, thời gian thiết bị và thời gian server nhận.
- BR-019: Ngoại lệ GPS phải có lý do và người phê duyệt nếu chính sách yêu cầu.
- BR-020: QR chỉ định danh Asset bằng token ngẫu nhiên; server xác thực quyền và trạng thái.

## Maintenance
- BR-021: Kế hoạch bảo trì sinh các occurrence theo chu kỳ.
- BR-022: Sinh occurrence phải idempotent, không tạo trùng khi job chạy lại.
- BR-023: Ngày đến hạn được tính theo timezone doanh nghiệp.
- BR-024: Có thể hoãn/hủy occurrence nhưng phải lưu lý do và người thực hiện.

## Organization / access
- BR-025: Người dùng chỉ xem dữ liệu trong phạm vi chi nhánh được cấp, trừ quyền toàn quốc.
- BR-026: Mọi endpoint phải kiểm tra quyền và data scope ở backend.
- BR-027: Không tin BranchId, CustomerId, EmployeeId do client gửi mà chưa kiểm tra quyền.
- BR-028: Nhân viên nghỉ việc phải khóa quyền truy cập nhưng giữ lịch sử nghiệp vụ.

## Offline
- BR-029: ClientEventId duy nhất để chống gửi lặp.
- BR-030: Sync phải idempotent.
- BR-031: Không ghi đè toàn bộ ServiceOrder từ payload offline; chỉ nhận các operation được phép.
- BR-032: Conflict phải được trả về rõ ràng, không âm thầm mất dữ liệu.


## CRM / quotation / project
- BR-033: Lead phải có nguồn, trạng thái và owner; chuyển stage phải theo pipeline transition hợp lệ.
- BR-034: Opportunity Lost phải có lost reason; Won phải tham chiếu quotation/contract hoặc lý do ngoại lệ.
- BR-035: Quotation đã gửi/duyệt không được sửa đè; tạo version mới và giữ lịch sử.
- BR-036: Giá/chiết khấu vượt hạn mức phải qua approval; người tạo không tự duyệt nếu segregation bật.
- BR-037: Project tạo từ contract phải truy vết được contract và scope; task/milestone có owner, due date và trạng thái.
- BR-038: Handover không hoàn tất khi còn punch-list blocker hoặc tài liệu bắt buộc thiếu, trừ override có quyền/lý do.

## Warranty / SLA
- BR-039: Warranty claim phải kiểm tra asset, ngày hiệu lực, điều kiện và exclusions tại thời điểm tiếp nhận.
- BR-040: Claim bị từ chối phải có reason code và mô tả; mọi quyết định có audit.
- BR-041: SLA tính theo policy, business calendar và pause states; mọi pause/resume có reason và timestamp.
- BR-042: Emergency/safety risk phải escalation theo rule và tạo audit/notification.

## Warehouse / material
- BR-043: Stock ledger đã post là append-only; không sửa/xóa giao dịch.
- BR-044: Reservation không làm giảm on-hand; available = on-hand - active reservation.
- BR-045: Issue/return/transfer phải tham chiếu chứng từ và source; duplicate command phải idempotent.
- BR-046: Không cho xuất âm nếu không có permission override và lý do.
- BR-047: Vật tư cấp cho technician phải được ghi nhận custody; dùng/trả/hỏng phải đối soát.
- BR-048: ServiceOrder/Project không được đóng khi còn vật tư chưa quyết toán, trừ supervisor exception.

## Cost / KPI / demo
- BR-049: Estimated cost khác actual cost; reservation/draft/rejected không tính actual approved cost.
- BR-050: Actual material cost lấy từ stock issue/use; không double count.
- BR-051: Cost adjustment sau approval phải tạo bút toán điều chỉnh và audit.
- BR-052: KPI có công thức, thời gian, scope và nguồn dữ liệu xác định; không hardcode.
- BR-053: Mock adapter chỉ giả lập nguồn dữ liệu; nghiệp vụ sau tiếp nhận vẫn chạy qua use case thật và persist SQLite.
- BR-054: Seed demo deterministic, không tạo duplicate khi chạy lại; chỉ reset ở Development/Demo.
