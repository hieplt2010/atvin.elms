# 10. OFFLINE-FIRST PWA & DATA SYNC

## 1. MVP approach
Angular PWA + Service Worker + IndexedDB (qua thư viện được duy trì tốt).
SQLite chỉ là database backend; dữ liệu offline của trình duyệt nằm trong IndexedDB, không phải truy cập trực tiếp SQLite server.

## 2. Offline capabilities
Kỹ thuật viên có thể:
- Xem danh sách lệnh đã được đồng bộ trước.
- Xem thông tin Site/Asset tối thiểu cần thiết.
- Mở checklist đã tải.
- Ghi nhận check-in/out, checklist, ghi chú.
- Chụp ảnh và lưu hàng đợi upload (theo giới hạn dung lượng).
- Đánh dấu hoàn thành chờ đồng bộ.

Không cho phép offline:
- Phân công lại.
- Phê duyệt hợp đồng/chi phí.
- Đóng lệnh chính thức nếu server cần review.
- Truy cập dữ liệu khách hàng ngoài phạm vi đã cấp.

## 3. Local data model
`offline_tasks`, `offline_assets`, `offline_checklists`, `sync_queue`, `pending_attachments`, `sync_metadata`.
Mỗi operation:
- clientEventId (UUID)
- entityType
- entityId
- operationType
- payloadVersion
- clientCreatedAt
- deviceId
- payload
- retryCount
- syncStatus
- lastError

## 4. Sync protocol
1. Client lấy bootstrap delta theo cursor.
2. Lưu dữ liệu được phép vào IndexedDB.
3. User thao tác offline → tạo operation trong sync_queue.
4. Khi online → gửi batch theo thứ tự phụ thuộc.
5. Server xác thực token, assignment, scope, payload version.
6. Server deduplicate bằng clientEventId.
7. Server trả accepted/rejected/conflict cho từng operation.
8. Client cập nhật trạng thái; lỗi có thể retry có kiểm soát.
9. Upload file theo luồng riêng, có checksum và giới hạn kích thước.

## 5. Conflict policy
- Checklist result: append-only, không overwrite.
- Technician note: versioned append hoặc cập nhật có kiểm soát.
- Check-in/out: server giữ cả client time và server receive time.
- Assignment: server là nguồn sự thật; offline không thay đổi assignment.
- ServiceOrder status: chỉ cho phép command hợp lệ; không nhận status tùy ý từ client.
- Conflict cần người dùng xử lý hoặc supervisor review.

## 6. GPS and QR
- Ghi latitude, longitude, accuracy, client timestamp, server received timestamp.
- GPS không có hoặc accuracy thấp: áp dụng chính sách cho phép ngoại lệ + lý do.
- QR dùng random opaque token; server resolve sau khi kiểm tra quyền.
- Có thể nhập AssetCode thủ công khi QR hỏng, phải audit.

## 7. Storage limits
- Giới hạn số lệnh offline và số ảnh.
- Nén ảnh trước khi lưu.
- Hiển thị dung lượng/queue.
- Không tự xóa dữ liệu chưa sync.
- Có cảnh báo khi user đăng xuất trong lúc còn pending operations.
