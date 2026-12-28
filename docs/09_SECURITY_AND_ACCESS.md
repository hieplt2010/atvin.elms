# 09. SECURITY & ACCESS CONTROL

## 1. Authentication
MVP dùng ASP.NET Core Identity.
- Password hash do framework quản lý.
- Chính sách mật khẩu và khóa tạm thời sau nhiều lần đăng nhập sai.
- JWT access token thời hạn ngắn; refresh token chỉ khi có thiết kế rotation/revocation.
- Không ghi token/password vào log.
- Không dùng tài khoản mặc định production.

## 2. Authorization
Role-based + permission-based + data scope.
Roles gợi ý:
- SuperAdmin
- SystemAdmin
- Executive
- BranchManager
- Sales
- ServiceDispatcher
- TechnicalManager
- Technician
- CustomerSupport
- CustomerUser

Permissions ví dụ:
`customer.read`, `customer.create`, `asset.read`, `asset.manage`, `contract.approve`, `service.assign`, `service.execute`, `service.close`, `report.branch.read`, `admin.user.manage`.

## 3. Data scope
- Global: toàn doanh nghiệp.
- Branch: một/nhiều chi nhánh.
- Assigned: công việc được phân công.
- Customer: dữ liệu khách hàng được cấp quyền.
- Scope phải áp dụng trong query server-side, không chỉ filter frontend.

## 4. Security requirements
- HTTPS bắt buộc ngoài local development.
- CORS allow-list.
- Rate limit login, QR resolve, upload, public portal.
- Validate input và chống mass assignment.
- Chống IDOR bằng kiểm tra quyền trên từng resource.
- File upload kiểm tra extension, MIME, size, tên file ngẫu nhiên; lưu ngoài web root.
- Audit các thao tác nhạy cảm.
- Secrets qua environment/secret store, không commit.
- Cấu hình security headers.
- Dependency scanning và cập nhật package.
- Sao lưu DB và file đính kèm đồng bộ.

## 5. Privacy
- Chỉ thu thập thông tin cá nhân cần thiết.
- Hạn chế CCCD/định danh; mã hóa hoặc không lưu nếu không cần.
- Không đưa thông tin cá nhân vào QR, URL hoặc log.
- Quy định thời hạn lưu trữ và quy trình yêu cầu chỉnh sửa/xóa theo chính sách doanh nghiệp và pháp luật hiện hành.

## 6. Audit
AuditLog: ActorUserId, Action, EntityType, EntityId, OccurredAtUtc, CorrelationId, IpAddress (nếu phù hợp), Summary, ChangesJson (lọc trường nhạy cảm).
Không lưu password, token, full identity number, file content.
