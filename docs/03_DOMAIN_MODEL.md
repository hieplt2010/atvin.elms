# 03. DOMAIN MODEL – MÔ HÌNH NGHIỆP VỤ

## 1. Core aggregate và quan hệ
```mermaid
erDiagram
  CUSTOMER ||--o{ CUSTOMER_CONTACT : has
  CUSTOMER ||--o{ SITE : owns_or_uses
  SITE ||--o{ ELEVATOR_ASSET : contains
  PRODUCT_MODEL ||--o{ ELEVATOR_ASSET : model
  CUSTOMER ||--o{ CONTRACT : signs
  CONTRACT ||--o{ CONTRACT_ITEM : contains
  CONTRACT_ITEM }o--o{ ELEVATOR_ASSET : covers
  SITE ||--o{ PROJECT : hosts
  PROJECT ||--o{ INSTALLATION_ORDER : includes
  ELEVATOR_ASSET ||--o{ WARRANTY_REGISTRATION : warranty
  ELEVATOR_ASSET ||--o{ MAINTENANCE_PLAN : planned
  ELEVATOR_ASSET ||--o{ SERVICE_ORDER_ASSET : serviced
  SERVICE_ORDER ||--o{ SERVICE_ORDER_ASSET : includes
  SERVICE_ORDER ||--o{ SERVICE_ASSIGNMENT : assigned
  SERVICE_ORDER ||--o{ SERVICE_EXECUTION : executed
  SERVICE_EXECUTION ||--o{ CHECKLIST_RESULT : records
```

## 2. Entity definitions
### Customer
Fields: Id, CustomerCode, CustomerType (Individual/Organization), DisplayName, LegalName, TaxCode, IdentityNumber (optional and protected), Phone, Email, Status, BranchId, CreatedAtUtc.
- Không dùng CustomerName làm khóa.
- Cá nhân/tổ chức có bảng profile mở rộng khi cần.
- Hạn chế lưu CCCD; chỉ lưu nếu có căn cứ nghiệp vụ, phân quyền và bảo vệ phù hợp.

### Site
Fields: Id, SiteCode, CustomerId, Name, AddressLine, ProvinceCode, DistrictCode, WardCode, Latitude, Longitude, SiteContactName, SiteContactPhone, Notes, Status.
- Địa điểm vật lý độc lập với hợp đồng.
- Có thể tồn tại trước khi ký hợp đồng.
- Có thể chuyển chủ sở hữu/người quản lý; cần lịch sử nếu nghiệp vụ yêu cầu.

### ProductModel
Fields: Id, ProductCode, Manufacturer, ModelName, RatedLoadKg, SpeedMps, Stops, DriveType, MachineRoomType, Description, IsActive.

### ElevatorAsset
Fields: Id, AssetCode, SerialNumber, SiteId, ProductModelId, InstallerType (OurCompany/External/Unknown), InstallationDate, HandoverDate, FloorCount, CurrentStatus, WarrantyEndDate, QRTokenHash, Notes.
- AssetCode duy nhất.
- QR chứa token ngẫu nhiên/URL định danh không chứa dữ liệu cá nhân.
- Lịch sử di chuyển, đổi chủ, thay đổi trạng thái lưu riêng.

### Contract / ContractItem / ContractAsset
- Contract: ContractNo, CustomerId, SignedDate, EffectiveFrom, EffectiveTo, Value, Currency, Status, BranchId.
- ContractItem: ContractId, ItemType, Description, Quantity, UnitPrice, TaxRate.
- ContractAsset: ContractItemId, ElevatorAssetId, ServiceScope, EffectiveFrom, EffectiveTo.
- ContractAsset là quan hệ quan trọng để chỉ rõ tài sản nào được bao phủ.

### ServiceAgreement
Fields: Id, AgreementNo, ContractId, CustomerId, AgreementType, EffectiveFrom, EffectiveTo, ResponseSlaMinutes, VisitFrequency, Status.
- Một hợp đồng có thể có nhiều gói/phạm vi dịch vụ.
- ServiceAgreementAsset liên kết thỏa thuận với từng ElevatorAsset.

### ServiceOrder
Fields: Id, OrderNo, OrderType (Maintenance/Repair/Inspection/Installation/Callback), Priority, Source, CustomerId, SiteId, Status, RequestedAtUtc, PlannedStartUtc, PlannedEndUtc, DueAtUtc, Description, CreatedBy.
- `ServiceOrderAsset` liên kết một lệnh với một hoặc nhiều tài sản.
- `ServiceAssignment` phân công một hoặc nhiều nhân viên.

### ServiceExecution
Fields: Id, ServiceOrderId, EmployeeId, StartedAtUtc, CompletedAtUtc, CheckInLatitude, CheckInLongitude, GpsAccuracyMeters, CheckOutLatitude, CheckOutLongitude, CustomerConfirmationName, CustomerRating, Result, TechnicianNotes, SyncState.
- Ảnh/tệp lưu Attachment riêng.
- Checklist theo template version.

## 3. Supporting entities
- Branch, Department, Team, Position, Employee, EmployeeBranchAssignment.
- Lead, Opportunity, OpportunityActivity, Quotation, QuotationLine.
- Project, ProjectMilestone, ProjectTask, InstallationOrder, InstallationInspection, HandoverRecord.
- WarrantyPolicy, WarrantyRegistration, WarrantyClaim.
- MaintenancePlan, MaintenanceSchedule, MaintenanceOccurrence.
- ChecklistTemplate, ChecklistTemplateVersion, ChecklistSection, ChecklistItem, ChecklistResult.
- RepairRequest, RepairPartUsage (future inventory), ServiceCost.
- Attachment, Document, AuditLog, StatusHistory, Notification.
- CustomerPortalAccount, CustomerPortalGrant.

## 4. Trạng thái khuyến nghị
Asset: Draft, Installed, Active, TemporarilyStopped, UnderRepair, Decommissioned.
Contract: Draft, PendingApproval, Active, Suspended, Expired, Terminated.
Project: Planning, InProgress, Blocked, Completed, Cancelled.
ServiceOrder: New, Triaged, Planned, Assigned, Accepted, InProgress, WaitingCustomer, WaitingParts, Completed, Reviewed, Closed, Cancelled.
WarrantyClaim: Submitted, Assessing, Approved, Rejected, InProgress, Resolved, Closed.

## 5. Quy tắc modeling
- Dùng bảng nối cho quan hệ nhiều-nhiều có thuộc tính.
- Không nhồi danh sách ID dạng JSON vào một cột quan hệ.
- Không dùng enum số không có mapping rõ; lưu string hoặc converter có kiểm soát.
- Danh mục checklist phải có version; execution lưu snapshot/version sử dụng.
- Không xóa cứng lịch sử công việc đã hoàn thành.
