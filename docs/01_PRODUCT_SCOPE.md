# 01. PRODUCT SCOPE – PHẠM VI SẢN PHẨM ELMS

## 1. Mục tiêu sản phẩm
ELMS quản lý xuyên suốt vòng đời kinh doanh, lắp đặt, bảo hành, bảo trì, sửa chữa và chăm sóc khách hàng của từng ElevatorAsset. Đây là sản phẩm quản trị vận hành có thể sử dụng được, không phải prototype chỉ có dashboard hoặc CRUD minh họa.

## 2. Ranh giới công nghệ MVP
Chỉ sử dụng các công nghệ đã chốt:
- Backend: ASP.NET Core Web API trên .NET 10.
- Frontend: Angular (web quản trị, portal và Technician PWA trong cùng workspace/feature areas).
- Database: SQLite qua EF Core Code First + migrations.
- Offline trên trình duyệt: IndexedDB; đây là lưu trữ phía client, không phải công nghệ database server thay thế SQLite.
- Lưu file: local persistent file storage qua abstraction của ứng dụng.

Không tự ý đưa thêm database server, message broker, cloud service, microservice, hệ thống ERP bên ngoài hoặc dịch vụ thương mại vào MVP. Có thể dùng thư viện .NET/Angular phù hợp cho chức năng nền tảng sau khi Architect duyệt và ghi vào dependency decision.

## 3. Nguyên tắc đầy đủ chức năng
Giới hạn công nghệ KHÔNG đồng nghĩa giới hạn nghiệp vụ. Mỗi chức năng trong danh mục tại `15_FUNCTIONAL_CATALOG.md` phải có đầy đủ phần phù hợp: danh sách/tìm kiếm/lọc, xem chi tiết, tạo/sửa, chuyển trạng thái, validation, phân quyền/data scope, lịch sử/audit, API, persistence SQLite, giao diện, báo cáo hoặc export nếu được yêu cầu, test và dữ liệu demo.

Chức năng có nguồn dữ liệu ngoài hoặc phần cứng có thể dùng Mock/Simulator. Mock chỉ thay thế nguồn phát sinh dữ liệu; không được thay thế logic nghiệp vụ, trạng thái, phê duyệt, tồn kho, chi phí, đồng bộ hoặc báo cáo.

## 4. Phạm vi chức năng phải hoàn thiện
1. IAM, người dùng, vai trò, permission, chi nhánh, phòng ban, đội, nhân viên.
2. Khách hàng cá nhân/tổ chức, người liên hệ, địa điểm/site.
3. Danh mục model thang máy, hồ sơ từng thang máy, lịch sử tài sản, QR.
4. CRM: lead, nguồn lead, pipeline cơ hội, khảo sát, hoạt động chăm sóc, báo giá và phiên bản báo giá.
5. Hợp đồng: soạn thảo, phê duyệt, ký/ghi nhận ký, hiệu lực, gia hạn, phụ lục, tạm dừng, thanh lý; phạm vi dịch vụ phải gắn từng Asset.
6. Dự án/lắp đặt: kế hoạch, milestone, công việc, phân công, checklist, vật tư dự kiến/sử dụng, nghiệm thu, bàn giao, phát sinh và hồ sơ.
7. Bảo hành: chính sách, đăng ký, phạm vi, yêu cầu bảo hành, xác minh điều kiện, xử lý, từ chối có lý do, kết quả và chi phí ngoài phạm vi.
8. Bảo trì: hợp đồng/phạm vi, chu kỳ, lịch, occurrence, dời/hủy, tự sinh lệnh, kiểm tra quá hạn.
9. Service Desk/FSM: tiếp nhận yêu cầu, phân loại, SLA, ưu tiên, điều phối, phân công, lịch làm việc, thực hiện, giám sát, review, đóng/hủy.
10. Sửa chữa: chẩn đoán, nguyên nhân, phương án, báo giá/duyệt chi phí, vật tư, nhiều lần thực hiện, kiểm thử vận hành, xác nhận khách hàng.
11. Kho/vật tư/phụ tùng: danh mục, đơn vị tính, kho, vị trí, nhập, xuất, chuyển kho, điều chỉnh, kiểm kê, reservation, cấp phát/hoàn trả theo Work Order, tồn tối thiểu, lịch sử giao dịch.
12. Chi phí dịch vụ/lắp đặt: định mức, chi phí nhân công, vật tư, đi lại/chi phí khác, dự toán và thực tế, duyệt chi phí, tổng hợp theo lệnh/dự án/Asset/khách hàng/chi nhánh. Không phải kế toán tổng hợp.
13. Technician PWA: việc của tôi, lịch, QR, GPS, checklist, ảnh, ghi nhận vật tư/chi phí, xác nhận khách hàng, offline queue, sync, xử lý conflict.
14. Customer Portal: tài sản được cấp quyền, hợp đồng/phạm vi, lịch bảo trì, lịch sử, yêu cầu dịch vụ, theo dõi tiến độ, xác nhận kết quả, tài liệu được phép xem.
15. Thông báo trong ứng dụng, email/SMS giả lập, audit, tệp đính kèm, cấu hình danh mục.
16. Dashboard/KPI/báo cáo: kinh doanh, dự án, lắp đặt, tài sản, bảo hành, bảo trì, SLA/sửa chữa, kho, chi phí, hiệu suất kỹ thuật viên, chi nhánh.
17. Import/export dữ liệu nghiệp vụ bằng CSV/XLSX nếu được đặc tả; import phải preview, validate, báo lỗi từng dòng và có log.
18. Dữ liệu mẫu và kịch bản demo xuyên suốt toàn bộ vòng đời.

## 5. Không thuộc phạm vi công nghệ/kinh doanh MVP
- Kế toán tổng hợp, sổ cái, thuế, hóa đơn điện tử và quyết toán tài chính đầy đủ. ELMS chỉ quản lý chi phí vận hành và công nợ/thanh toán ở mức theo dõi nếu được cấu hình.
- Tích hợp thực tế với ngân hàng, hóa đơn điện tử, SMS/email provider, e-sign provider, bản đồ thương mại, IoT/PLC/telemetry. Dùng adapter giả lập với cùng hợp đồng nghiệp vụ.
- AI dự báo hỏng hóc, tối ưu tuyến đường, điều khiển thang máy.
- Native iOS/Android riêng; dùng Angular PWA.
- SaaS multi-tenant cho nhiều công ty độc lập; MVP là một doanh nghiệp nhiều chi nhánh.
- HA active-active hoặc nhiều API instance cùng ghi một SQLite file.

## 6. Nhóm người dùng
System Admin; Ban lãnh đạo; Quản lý chi nhánh; Kinh doanh; Điều phối dịch vụ; Quản lý kỹ thuật; Quản lý kho; Kế toán/kiểm soát chi phí (quyền nghiệp vụ giới hạn); Kỹ thuật viên; Chăm sóc khách hàng; Khách hàng.

## 7. Phân biệt khái niệm bắt buộc
Customer, Site, Project, ProductModel, ElevatorAsset, Contract, ContractItem, ContractAsset, ServiceAgreement, MaintenancePlan, ServiceOrder, ServiceExecution, RepairRequest, Warehouse, StockTransaction, MaterialIssue và ServiceCost là các khái niệm khác nhau. Không gộp chúng thành một bảng hoặc suy luận phạm vi hợp đồng từ Customer/Site.

## 8. Quy tắc hoàn thiện
Một module không được đánh dấu complete chỉ vì đã có trang danh sách hoặc CRUD. Phải đối chiếu toàn bộ use case, trạng thái, ngoại lệ, permission, dữ liệu, audit, báo cáo, API, UI và acceptance criteria trong các tài liệu 15–20.
