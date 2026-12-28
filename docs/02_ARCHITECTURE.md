# 02. ARCHITECTURE – KIẾN TRÚC HỆ THỐNG

## 1. Quyết định kiến trúc
- Modular Monolith, API-first.
- Backend ASP.NET Core .NET 10 Web API.
- Frontend Angular, một workspace có các feature area; PWA cho kỹ thuật viên.
- SQLite + EF Core cho MVP.
- Không tách microservice ở MVP.
- Không truy cập DB trực tiếp từ frontend.
- Mọi nghiệp vụ đi qua Application layer và API.
- Module giao tiếp qua application/domain contracts, tránh phụ thuộc vòng.

## 2. Sơ đồ tổng thể
```mermaid
flowchart TB
  Admin[Admin / Business Web] --> API[ASP.NET Core API]
  Tech[Technician PWA] --> API
  Portal[Customer Portal] --> API
  Tech <-->|Offline queue / sync| Local[(IndexedDB)]
  API --> App[Application Layer]
  App --> Domain[Domain Layer]
  App --> Infra[Infrastructure Layer]
  Infra --> DB[(SQLite)]
  Infra --> Files[Local File Storage]
  Infra --> Jobs[Background Jobs]
  API --> Notify[Notification Adapter]
```

## 3. Backend project responsibilities
- `ELMS.Api`: HTTP endpoints, middleware, auth, OpenAPI, composition root.
- `ELMS.Application`: use cases, commands/queries, validation, DTO mapping, interfaces.
- `ELMS.Domain`: entities, value objects, enums, domain rules; không tham chiếu EF/API.
- `ELMS.Infrastructure`: EF Core, SQLite, file storage, email adapter, background jobs.
- `ELMS.Contracts`: request/response contracts dùng chung khi thực sự cần; tránh biến thành nơi chứa mọi model.

## 4. Module boundaries
| Module | Sở hữu dữ liệu/nghiệp vụ |
|---|---|
| IdentityOrganization | User, Role, Branch, Department, Employee |
| CustomerSite | Customer, Contact, Site |
| AssetCatalog | ProductModel, ElevatorAsset, asset history |
| Sales | Lead, Opportunity, Quotation |
| Contract | Contract, ContractItem, ServiceAgreement |
| ProjectInstallation | Project, Installation, Handover |
| Warranty | WarrantyRegistration, WarrantyClaim |
| Service | MaintenancePlan, ServiceOrder, Assignment, Execution |
| Portal | Customer access grants, portal queries |
| AuditNotification | AuditLog, Notification |

## 5. Luồng phụ thuộc
- Api → Application.
- Application → Domain + abstraction interfaces.
- Infrastructure → Application abstractions + Domain.
- Domain không phụ thuộc project khác.
- Module không được tự ý cập nhật bảng module khác bằng cách bypass application service.

## 6. Quy ước kỹ thuật
- Async/await cho I/O.
- CancellationToken xuyên suốt.
- DTO riêng cho API, không trả trực tiếp EF entity.
- Pagination mặc định, giới hạn page size.
- UTC lưu trong DB; hiển thị theo timezone cấu hình (mặc định Asia/Ho_Chi_Minh).
- ID dùng GUID dạng string ở SQLite hoặc GUID native mapping nhất quán.
- Soft delete chỉ áp dụng khi có yêu cầu nghiệp vụ; không dùng để che giấu lịch sử.
- Tất cả bảng nghiệp vụ có `CreatedAtUtc`, `UpdatedAtUtc`, `CreatedBy`, `UpdatedBy`; bảng cần lịch sử có audit riêng.
- Concurrency: `Version`/row version logic hoặc optimistic concurrency token.
- Không dùng SQLite-specific SQL trong Application/Domain.

## 7. SQLite design constraints
SQLite là single-writer database; cần:
- Bật foreign keys.
- WAL mode cho môi trường phù hợp.
- Busy timeout và retry có giới hạn.
- Transaction ngắn, tránh giữ transaction khi gọi dịch vụ ngoài.
- Không chạy nhiều API instance cùng ghi vào một file DB trên network share.
- File DB nằm trên ổ đĩa local có backup.
- Theo dõi lock/busy errors và dung lượng.
- Khi tăng tải/nhiều instance, chuyển sang PostgreSQL/SQL Server.

## 8. Cấu trúc frontend
```text
src/app/
├─ core/              # auth, interceptors, guards, layout, config
├─ shared/            # components, pipes, directives
├─ features/
│  ├─ dashboard/
│  ├─ customers/
│  ├─ sites/
│  ├─ assets/
│  ├─ sales/
│  ├─ contracts/
│  ├─ projects/
│  ├─ installation/
│  ├─ warranty/
│  ├─ maintenance/
│  ├─ service-orders/
│  ├─ technician/
│  ├─ portal/
│  └─ administration/
├─ data-access/       # API clients, repositories, models
└─ app.routes.ts
```

## 9. Frontend conventions
- Angular standalone components, lazy routes.
- Reactive Forms.
- Typed API models.
- Feature-based structure.
- Interceptor cho auth, correlation ID, error normalization.
- Không nhúng business rules quan trọng chỉ ở UI.
- Không lưu access token lâu dài trong localStorage nếu có phương án an toàn hơn; đánh giá cookie HttpOnly/BFF hoặc token ngắn hạn phù hợp deployment.
- PWA cache chỉ cache app shell và dữ liệu được phép; không cache API nhạy cảm tùy tiện.
