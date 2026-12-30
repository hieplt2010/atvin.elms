# 07. API SPECIFICATION

## 1. Quy ước
- Base path: `/api/v1`.
- JSON camelCase.
- UTC ISO-8601.
- REST resource naming.
- Pagination: `page`, `pageSize`, `sort`, `search`.
- Response lỗi theo Problem Details (RFC 9457).
- Idempotency key cho thao tác tạo từ PWA/offline.
- OpenAPI/Swagger bật ở Development; Production theo chính sách.

## 2. Endpoint catalogue
### Auth / profile
- `POST /auth/login`
- `POST /auth/refresh` (nếu dùng refresh token)
- `POST /auth/logout`
- `POST /auth/change-password` (tự đổi mật khẩu, mã lỗi và giới hạn tại [tài liệu 24 mục 2](24_IAM_ADMIN_DESIGN.md))
- `GET /users/me` (thêm trường `access` theo từng hành động, giữ nguyên các trường cũ)

### Organization
- `GET/POST /branches`
- `GET/POST /employees`

### Quản trị người dùng và quyền · ELMS-010C.1
Trường, mã lỗi, thứ tự kiểm tra và JSON mẫu tại [tài liệu 24 mục 3A](24_IAM_ADMIN_DESIGN.md). Đã triển khai ở 010C.1, trạng thái kiểm tra tại [M1](../project-control/M1.md).

| Endpoint | Quyền | Thành công |
|---|---|---|
| `GET /users`, `GET /users/{id}` | user.read | 200 |
| `POST /users` | user.create | 201 |
| `GET /users/{id}/roles` | grant.read | 200 |
| `PUT /users/{id}/roles` (thay thế toàn bộ tập, kèm version) | grant.update và thẩm quyền ủy nhiệm | 204 |
| `GET /roles`, `GET /roles/{id}` | role.read | 200 |
| `POST /roles` | role.create | 201 |
| `PUT /roles/{id}` (tên hiển thị, version) | role.update | 204 |
| `GET /permissions` | permission.read hoặc grant.read | 200 |
| `GET /roles/{id}/permissions` | permission.read | 200 |
| `PUT /roles/{id}/permissions` (thay thế toàn bộ tập, version) | permission.update và thẩm quyền ủy nhiệm | 204 |
| `GET /branches/{id}/edit-version` | branch.update | 200, chỉ có version |
| `POST /branches/{id}/rename` (name, version) | branch.update | 204 |

- Khóa role.* và permission.* chỉ có hiệu lực ở phạm vi Global.
- Lỗi có `code`: 400 theo trường, 401 session_invalid, 403 forbidden hoặc mã thẩm quyền, 404 not_found cho đích không tồn tại và ngoài phạm vi, 409 version_conflict, user_name_taken, role_code_taken, last_global_admin, 429 too_many_attempts.
- `PUT /users/{id}` (liên kết nhân viên) hoãn tới ELMS-010D.1.

### Customers / Sites
- `GET/POST /customers`
- `GET/PUT /customers/{id}`
- `GET/POST /customers/{id}/contacts`
- `GET/POST /sites`
- `GET/PUT /sites/{id}`
- `GET /sites/{id}/assets`

### Assets
- `GET/POST /product-models`
- `GET/POST /assets`
- `GET/PUT /assets/{id}`
- `GET /assets/{id}/history`
- `POST /assets/{id}/qr/rotate`
- `POST /assets/qr/resolve`

### Sales / Contract
- `GET/POST /leads`
- `GET/POST /opportunities`
- `GET/POST /quotations`
- `GET/POST /contracts`
- `POST /contracts/{id}/activate`
- `GET /contracts/{id}/coverage`

### Project / Installation
- `GET/POST /projects`
- `POST /projects/{id}/installation-orders`
- `POST /installation-orders/{id}/inspections`
- `POST /installation-orders/{id}/handover`

### Warranty
- `GET/POST /warranty-registrations`
- `GET/POST /warranty-claims`
- `POST /warranty-claims/{id}/approve`
- `POST /warranty-claims/{id}/resolve`

### Service
- `GET/POST /maintenance-plans`
- `POST /maintenance-plans/{id}/generate`
- `GET/POST /service-orders`
- `POST /service-orders/{id}/triage`
- `POST /service-orders/{id}/assignments`
- `POST /service-orders/{id}/accept`
- `POST /service-orders/{id}/start`
- `POST /service-orders/{id}/complete`
- `POST /service-orders/{id}/review`
- `POST /service-orders/{id}/close`
- `POST /service-orders/{id}/cancel`
- `POST /service-orders/{id}/executions`

### Technician / sync
- `GET /technician/my-work`
- `GET /technician/bootstrap`
- `POST /technician/check-in`
- `POST /technician/check-out`
- `POST /sync/batches`
- `GET /sync/batches/{id}`

### Customer portal
- `GET /portal/assets`
- `GET /portal/assets/{id}/service-history`
- `GET /portal/service-orders`
- `POST /portal/service-requests`
- `POST /portal/service-orders/{id}/confirm`


### CRM, quotation and contract lifecycle
- `GET/POST /leads`, `PUT /leads/{id}`, `POST /leads/{id}/assign`, `POST /leads/{id}/activities`, `POST /leads/{id}/qualify`
- `GET/POST /opportunities`, `POST /opportunities/{id}/transition`, `POST /opportunities/{id}/close`
- `GET/POST /surveys`, `POST /surveys/{id}/complete`
- `GET/POST /quotations`, `POST /quotations/{id}/versions`, `POST /quotations/{id}/submit`, `POST /quotations/{id}/approve`, `POST /quotations/{id}/reject`, `POST /quotations/{id}/send`, `POST /quotations/{id}/accept`
- `POST /contracts/{id}/submit`, `/approve`, `/sign`, `/suspend`, `/renew`, `/terminate`; `GET/POST /contracts/{id}/amendments`

### Project and installation
- `GET/POST /projects/{id}/tasks`, `/milestones`, `/risks`, `/issues`
- `POST /projects/{id}/baseline`, `POST /installation-orders/{id}/checklists`, `POST /installation-orders/{id}/punch-list`, `POST /installation-orders/{id}/inspect`, `POST /installation-orders/{id}/handover`

### Warranty, SLA and dispatch
- `GET/POST /warranty-policies`, `POST /warranty-claims/{id}/triage`, `POST /warranty-claims/{id}/reject`
- `GET/POST /repair-requests`, `POST /repair-requests/{id}/triage`, `POST /repair-requests/{id}/convert-to-order`
- `GET /dispatch/board`, `POST /service-orders/{id}/reassign`, `/pause`, `/resume`, `/reopen`, `/escalate`
- `GET/POST /sla-policies`

### Warehouse and costs
- `GET/POST /items`, `/warehouses`, `/warehouse-locations`
- `POST /stock/receipts`, `/issues`, `/transfers`, `/counts`, `/adjustments`
- `GET /stock/balances`, `/stock/ledger`, `/stock/low-stock`
- `POST /stock/reservations`, `POST /stock/reservations/{id}/release`
- `POST /service-orders/{id}/materials/issue`, `/materials/return`, `/materials/consume`
- `GET/POST /service-orders/{id}/costs`, `POST /costs/{id}/submit`, `/approve`, `/reject`

### Technician, portal and reports
- `GET /technicians/{id}/availability`, `POST /technician/tasks/{id}/materials`, `/expenses`, `/customer-confirmation`
- `GET/POST /portal/accounts`, `/portal/grants`; `GET /portal/contracts`, `/portal/maintenance-calendar`
- `GET /reports/sales`, `/projects`, `/assets`, `/warranty`, `/maintenance`, `/service-sla`, `/inventory`, `/costs`, `/technicians`
- `POST /imports/preview`, `POST /imports/commit`, `GET /imports/{id}/errors`
- `GET /notifications`, `POST /notifications/{id}/read`, `GET /notification-outbox`

## 3. List response
```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalCount": 0,
  "totalPages": 0
}
```

## 4. Error contract
```json
{
  "type": "https://example.com/problems/business-rule",
  "title": "Business rule violation",
  "status": 409,
  "detail": "Service order cannot be closed because required checklist items are missing.",
  "traceId": "..."
}
```

## 5. API implementation requirements
- Validate DTOs server-side.
- Authorization + data scope at application/service boundary.
- Avoid over-posting; request DTO allow-list only.
- Use explicit commands for state transitions.
- Never expose EF entities.
- Avoid N+1 queries; use projection.
- Enforce maximum upload size/type and store outside web root.
- Add integration tests for critical endpoints.
