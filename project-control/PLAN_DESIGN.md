# ELMS-000 · PM-09 · Đề xuất thiết kế theo chức năng

Bản lập kế hoạch, chờ duyệt. Mã UC giữ thứ tự từng nhóm trong [danh mục](../docs/15_FUNCTIONAL_CATALOG.md). Khi bổ sung chức năng, cấp mã mới và giữ nguyên mã đã liên kết. Ma trận chỉ ra màn hình, thao tác chính và dữ liệu cần có để BA, Dev, QA và QC đối chiếu. Chưa có hợp đồng API, migration hay kết quả chạy được phê duyệt.

## Quy ước chung

- [Kiến trúc](../docs/02_ARCHITECTURE.md) dùng Angular gọi ASP.NET Core .NET 10, qua lớp Application rồi EF Core và SQLite. Mỗi phân hệ sở hữu thao tác ghi của mình. Đề xuất bổ sung trách nhiệm kho cho F10, chi phí cho F11, đồng bộ cho F12, truy vấn tổng hợp cho F15 và cấu hình, nhập liệu cho F16. F15 chỉ đọc qua hợp đồng truy vấn, không ghi ngược dữ liệu nguồn.
- [API](../docs/07_API_SPEC.md) có tiền tố **/api/v1**. Mỗi đường dẫn dưới đây minh họa thao tác chính. Các hậu tố ngăn bằng dấu phẩy dùng cùng tiền tố và phương thức gần nhất. Với danh mục cho phép sửa, áp dụng thêm GET danh sách và chi tiết, POST tạo và PUT cập nhật theo ID. Chuyển trạng thái qua lệnh riêng có điều kiện. Sổ kho, nhật ký và lịch sử chỉ bổ sung bản ghi để giữ bằng chứng. Báo cáo chỉ đọc vì được tính từ giao dịch.
- Mọi danh sách hỗ trợ lọc, tìm, sắp xếp, phân trang và trạng thái đang tải, trống, lỗi. Mọi thay đổi kiểm tra dữ liệu, quyền, phiên bản, ghi nhật ký và phản hồi kết quả. API lọc phạm vi ngay trong truy vấn, kể cả tải tệp, báo cáo và xuất dữ liệu. Lỗi trả Problem Details kèm mã truy vết. Dùng 409 cho xung đột phiên bản.
- Theo [thiết kế dữ liệu](../docs/04_DATABASE_DESIGN.md), dùng khóa ngoại có chỉ mục, mã duy nhất, thời gian UTC, phiên bản chống ghi đè và hạn chế xóa dữ liệu có lịch sử. Tên bảng mới là đề xuất. Trước G3 phải đối chiếu với AC, quyền, trường dữ liệu, mã lỗi và ca kiểm thử theo [quy tắc truy vết](../docs/19_REQUIREMENT_TRACEABILITY.md).

## Ma trận UI, API và dữ liệu

| Mã UC | Màn hình | API đề xuất | Bảng và ràng buộc chính |
|---|---|---|---|
| UC-F01-01 | Đăng nhập, đổi và đặt lại mật khẩu, khóa tài khoản | POST /auth/login, /logout, /change-password, /forgot-password, /reset-password và POST /users/{id}/lock, /unlock, /reset-password | users do Identity quản lý, giới hạn thử sai, quên mật khẩu mô phỏng cục bộ |
| UC-F01-02 | Người dùng, nhiều vai trò và phạm vi | POST /users/{id}/roles và GET /roles | user_roles duy nhất theo người dùng và vai trò, role_permissions và user_scopes |
| UC-F01-03 | Sơ đồ tổ chức, hồ sơ nhân viên, chứng chỉ và lịch ca | GET/POST /branches, /departments, /teams, /employees và GET /technicians/{id}/availability | branches, departments, teams, employees, employee_assignments, technician_skills, technician_availability có thời hạn |
| UC-F01-04 | Ma trận quyền theo mô-đun và hành động | GET/PUT /roles/{id}/permissions | role_permissions duy nhất theo vai trò và quyền, user_scopes kiểm tra trên từng tài nguyên |
| UC-F02-01 | Hồ sơ khách hàng, liên hệ và người phụ trách | GET/POST /customers và /customers/{id}/contacts | customers có mã duy nhất từ number_sequences, customer_contacts tham chiếu khách và người quản lý thuộc chi nhánh |
| UC-F02-02 | Địa điểm, bản đồ, giờ vào và lưu ý an toàn | GET/POST /sites và /sites/{id}/contacts | sites có mã duy nhất, site_addresses và site_contacts gắn từng địa điểm, kiểm tra miền tọa độ |
| UC-F02-03 | Dòng thời gian tương tác, hồ sơ và dịch vụ | GET /customers/{id}/timeline | customer_activities, attachments, contracts, projects, elevator_assets, service_orders lọc theo khách và thời điểm |
| UC-F02-04 | So trùng, đánh dấu và hợp nhất | POST /customers/{id}/mark-duplicate, /merge | customer_merges lưu nguồn, đích và người có quyền, giữ lịch sử gốc và audit_logs |
| UC-F03-01 | Mẫu thang và tài liệu thông số | GET/POST /product-models | product_models có mã duy nhất, tải trọng và tốc độ dương, attachments |
| UC-F03-02 | Hồ sơ thang, đơn vị lắp đặt, quản lý và ảnh | GET/POST /assets | elevator_assets có mã duy nhất, chỉ mục serial, khóa ngoại tới sites và product_models |
| UC-F03-03 | Tiếp nhận thang bên ngoài | POST /assets với installerType=External | elevator_assets cho phép thiếu dự án nội bộ, giữ riêng bên lắp đặt và đơn vị bảo trì |
| UC-F03-04 | Lịch sử thang, thay linh kiện, đổi, thu hồi và in QR | POST /assets/{id}/move, /transfer-owner, /replace-part, /qr/rotate, /qr/revoke và GET /assets/{id}/history | asset_location_histories, asset_ownership_histories, asset_status_histories, material_usages, chỉ lưu mã băm của token QR ngẫu nhiên |
| UC-F03-05 | Tra cứu thang, lịch sử vòng đời | GET /assets và /assets/{id}/history | elevator_assets có chỉ mục theo mã, serial, địa điểm và mẫu, liên kết khách qua sites |
| UC-F04-01 | Nhập đầu mối kinh doanh, chiến dịch, nhu cầu và ngân sách | POST /leads | leads có nguồn, chiến dịch, chi nhánh và người phụ trách |
| UC-F04-02 | Đánh giá, giao lại, lịch chăm sóc và nhật ký | POST /leads/{id}/qualify, /assign, /activities | lead_activities lưu loại, người xử lý, lịch hẹn và thời gian thực tế |
| UC-F04-03 | Bảng cơ hội, giai đoạn, đối thủ và lý do mất | GET/POST /opportunities và POST /opportunities/{id}/transition, /close | opportunities tham chiếu pipeline_stages, xác suất 0–100%, lưu lý do khi thua |
| UC-F04-04 | Lịch và biên bản khảo sát hiện trường | POST /surveys và /surveys/{id}/complete | surveys, survey_checklist_results, attachments gắn khảo sát và phiên bản mẫu |
| UC-F04-05 | Soạn báo giá nhiều dòng, thuế, chiết khấu, hiệu lực và trạng thái | POST /quotations và /quotations/{id}/versions, /submit, /reject, /send, /accept, /expire, /cancel | quotations, quotation_versions duy nhất theo báo giá và số phiên bản, quotation_items gắn phiên bản, máy chủ tính tổng |
| UC-F04-06 | So sánh, duyệt theo hạn mức, in và chuyển hợp đồng | GET /quotations/{id}/compare, /export và POST /quotations/{id}/approve, /create-contract | quotation_approvals gắn phiên bản, contracts ghi nguồn đã chấp nhận, chống tạo lặp khi gửi lại |
| UC-F05-01 | Soạn hợp đồng trực tiếp hoặc từ báo giá | POST /contracts | contracts có số duy nhất, liên kết phiên bản báo giá tùy chọn, kiểm tra khoảng hiệu lực |
| UC-F05-02 | Duyệt, ký, kích hoạt, tạm ngừng và kết thúc | POST /contracts/{id}/submit, /approve, /sign, /activate, /suspend, /expire, /terminate | contracts và status_histories lưu người, thời điểm và lý do chuyển trạng thái |
| UC-F05-03 | Dòng hợp đồng, phụ lục thay đổi giá, phạm vi và gia hạn | GET/POST /contracts/{id}/amendments và POST /contracts/{id}/renew | contract_items, contract_amendments, attachments lưu phiên bản và mốc hiệu lực |
| UC-F05-04 | Chọn từng thang, gói dịch vụ, thời hạn và SLA | GET/POST /contracts/{id}/coverage | contract_assets và service_agreement_assets duy nhất theo từng cặp dòng hợp đồng hoặc thỏa thuận với thang, lưu tần suất và mức miễn phí |
| UC-F05-05 | Cảnh báo hạn và yêu cầu ngoại lệ bảo trì | GET /contracts/expiring và POST /contracts/{id}/coverage-override | contracts, notifications, approval_requests lưu người và lý do ngoại lệ, kiểm tra lại khi sinh kỳ và lệnh |
| UC-F06-01 | Dự án từ hợp đồng, cây công việc, mốc, rủi ro và vấn đề | POST /projects và /projects/{id}/tasks, /baseline, /milestones, /risks, /issues | projects, project_tasks, project_milestones, project_risks, project_issues, kiểm tra chu trình phụ thuộc |
| UC-F06-02 | Lịch lắp đặt từng vị trí, nhân lực, vật tư và nhật ký | POST /projects/{id}/installation-orders và /installation-orders/{id}/checklists, /logs | installation_orders, installation_tasks, installation_materials phân biệt dự kiến và sử dụng thực tế |
| UC-F06-03 | Kiểm tra chất lượng, danh sách lỗi, kiểm định và nghiệm thu | POST /installation-orders/{id}/inspections, /punch-list, /accept | installation_inspections, punch_list_items, attachments ghi bên nghiệm thu và tình trạng khắc phục |
| UC-F06-04 | Hồ sơ bàn giao, hướng dẫn, chữ ký mô phỏng | POST /installation-orders/{id}/handover | handover_records lưu ngày, người xác nhận, loại xác nhận và attachments |
| UC-F06-05 | Kích hoạt thang và tra chuỗi hợp đồng đến bảo hành | POST /installation-orders/{id}/handover và GET /assets/{id}/history | planned_assets liên kết duy nhất tới elevator_assets sau bàn giao hợp lệ, truy về installation_orders, projects, contracts và warranty_registrations |
| UC-F07-01 | Chính sách bảo hành theo mẫu, hợp đồng và thang | GET/POST /warranty-policies | warranty_policies ghi đối tượng áp dụng, điều kiện, thời hạn và phiên bản |
| UC-F07-02 | Đăng ký khi bàn giao, thời gian và ngoại lệ | POST /warranty-registrations | warranty_registrations liên kết thang, bàn giao và chính sách, ngày kết thúc không trước ngày bắt đầu |
| UC-F07-03 | Tiếp nhận, xác minh, duyệt, từ chối và ghi chi phí ngoài bảo hành | POST /warranty-claims và /warranty-claims/{id}/triage, /approve, /reject, /resolve | warranty_claims, warranty_claim_activities, service_executions và service_costs phân loại phạm vi, bắt buộc lý do từ chối |
| UC-F07-04 | Lịch sử yêu cầu, ảnh và tài liệu | GET /warranty-claims/{id}/history | warranty_claim_activities theo thời gian, attachments có kiểm tra quyền |
| UC-F08-01 | Kế hoạch bảo trì theo thang, kỹ năng và mẫu công việc | GET/POST /maintenance-plans | maintenance_plans tham chiếu thang, gói dịch vụ nếu có và checklist_template_versions cố định |
| UC-F08-02 | Lịch kỳ bảo trì, quá hạn, dời và hủy | POST /maintenance-plans/{id}/generate và /maintenance-occurrences/{id}/reschedule, /cancel và GET /maintenance-occurrences | maintenance_occurrences duy nhất theo kế hoạch và kỳ gốc, lưu lịch mới và lý do |
| UC-F08-03 | Tạo lệnh tự động hoặc thủ công, ghi lỡ hẹn và hẹn lại | POST /maintenance-occurrences/{id}/create-order, /miss, /reschedule | service_orders có khóa duy nhất theo kỳ bảo trì khi có, giữ lịch sử đổi hẹn |
| UC-F09-01 | Phiếu yêu cầu đa kênh, nguy cơ an toàn và tệp | GET/POST /repair-requests | repair_requests ghi nguồn, thang, mức độ và mô tả, attachments có giới hạn |
| UC-F09-02 | Phân loại, so trùng, hạn phản hồi, khôi phục và xử lý | POST /repair-requests/{id}/triage, /escalate và GET /sla-policies | repair_requests, service_sla_policies, notifications lưu hạn theo mức ưu tiên và tham chiếu phiếu trùng |
| UC-F09-03 | Chuyển yêu cầu thành lệnh hoặc lập trực tiếp theo loại | POST /repair-requests/{id}/convert-to-order và POST /service-orders | service_orders có số duy nhất, service_order_assets, service_order_events ghi chuyển bước hợp lệ |
| UC-F09-04 | Bảng điều phối, lịch nghỉ, kỹ năng và tải đội | GET /dispatch/board và POST /service-orders/{id}/assignments, /reassign | service_assignments, technician_skills, technician_availability kiểm tra ca và phạm vi chi nhánh |
| UC-F09-05 | Nhận, từ chối, thực hiện nhiều lần, tạm dừng và tiếp tục | POST /service-orders/{id}/accept, /reject, /executions, /start, /pause, /resume, /complete | service_executions nhiều lần cho một lệnh, service_order_events ghi lý do từ chối và chờ khách, vật tư hoặc duyệt |
| UC-F09-06 | Chẩn đoán, kết quả sửa, kiểm thử an toàn và hẹn tiếp | POST /service-executions/{id}/findings, /follow-ups | service_executions và checklist_results gắn lần thực hiện, lưu nguyên nhân và kết quả |
| UC-F09-07 | Giám sát duyệt, xác nhận, đóng, hủy và mở lại | POST /service-orders/{id}/review, /confirmation, /close, /cancel, /reopen | service_order_events ghi cả từ chối và vắng mặt, kiểm tra vật tư chưa đối soát trước khi đóng |
| UC-F10-01 | Danh mục vật tư, mã vạch, tương thích và ngưỡng đặt hàng | GET/POST /items | items có SKU duy nhất, item_categories, units_of_measure, item_compatibilities gắn mẫu hoặc thang, kiểm tra min ≤ max |
| UC-F10-02 | Kho, vị trí, lô và serial | GET/POST /warehouses, /warehouse-locations và GET /stock/balances | warehouses, warehouse_locations duy nhất theo kho và mã vị trí, stock_serials quản lý vị trí hiện thời từng serial |
| UC-F10-03 | Phiếu nhập, xuất, chuyển, hoàn, kiểm kê và duyệt điều chỉnh | POST /stock/receipts, /issues, /transfers, /returns, /counts, /adjustments | stock_documents, stock_document_lines, stock_transactions theo nguồn lệnh hoặc dự án, chuyển kho có cặp bút toán, điều chỉnh cần lý do và duyệt |
| UC-F10-04 | Giữ hàng, cấp cho kỹ thuật viên, dùng, trả và thanh lý | POST /stock/reservations và /service-orders/{id}/materials/issue, /materials/consume, /materials/return, /materials/scrap | stock_reservations, technician_stock_custody, material_usages liên kết phiếu xuất, tách hàng lỗi, thanh lý cần duyệt |
| UC-F10-05 | Sổ giao dịch, tồn thực, giữ chỗ, khả dụng và đang chuyển | GET /stock/ledger, /balances | stock_transactions chỉ ghi thêm, sửa bằng bút toán đảo, khả dụng bằng tồn thực trừ lượng giữ còn hiệu lực |
| UC-F10-06 | Cảnh báo tồn thấp và xác nhận xuất âm | GET /stock/low-stock và POST /stock/issues | items và stock_transactions kiểm tra tồn trong giao dịch ghi, ngoại lệ cần quyền và lý do trong audit_logs |
| UC-F11-01 | Bảng giá nhân công, đi lại, vật tư và danh mục chi | GET/POST /labor-rates, /cost-rates, /expense-categories | labor_rates, expense_categories, cost_rate_versions ngăn chồng kỳ cho cùng loại và phạm vi |
| UC-F11-02 | Dự toán, ngân sách dự án và thực chi theo nguồn | GET/POST /projects/{id}/costs, /service-orders/{id}/costs | project_budgets, service_costs tách dự toán, thực tế và khoản điều chỉnh, khóa chống ghi lặp theo dòng nguồn |
| UC-F11-03 | Chi tiết chi phí liên kết dự án, lệnh, lần thực hiện, thang, khách và chi nhánh | GET /costs/{id} | service_costs tham chiếu nguồn phù hợp, kiểm tra lần thực hiện thuộc lệnh và thang thuộc phạm vi |
| UC-F11-04 | Hàng đợi duyệt chi phí, chứng từ và phân loại tính phí | GET /cost-approvals và POST /costs/{id}/submit, /review, /approve, /reject | cost_approvals, cost_attachments, service_costs lưu hạn mức và phân loại bảo hành, hợp đồng hoặc ngoài phạm vi, tách người duyệt theo chính sách |
| UC-F11-05 | So sánh dự toán, thực tế và lãi gộp tham khảo | GET /reports/costs | service_costs chỉ cộng thực tế đã duyệt, đối chiếu giá trị dịch vụ có nguồn, thiếu doanh thu thì không suy diễn lãi |
| UC-F12-01 | Việc của tôi, lịch, thang, hướng dẫn, QR, GPS, ảnh, giờ công, vật tư, chi phí và xác nhận | GET /technician/my-work và POST /assets/qr/resolve, /technician/check-in, /technician/check-out, /technician/tasks/{id}/materials, /expenses, /customer-confirmation | service_executions, checklist_results, attachments, material_usages và service_costs lưu theo lần thực hiện, GPS kèm độ chính xác và giờ thiết bị, máy chủ |
| UC-F12-02 | Tải công việc được giao, hàng chờ và dung lượng tệp | GET /technician/bootstrap và POST /sync/batches | IndexedDB tách theo tài khoản, sync_queue, pending_attachments, máy chủ có sync_batches và sync_operations |
| UC-F12-03 | Thử lại, xử lý xung đột, khôi phục sau mở lại và cảnh báo đăng xuất | POST /sync/batches và GET /sync/batches/{id} | sync_operations có clientEventId duy nhất, lưu kết quả từng thao tác, không xóa dữ liệu chờ |
| UC-F13-01 | Mời, kích hoạt, khóa và cấp phạm vi khách hàng | POST /portal/accounts, /portal/grants và /portal/accounts/{id}/activate, /lock | customer_portal_accounts, customer_portal_grants kiểm tra quan hệ khách, địa điểm và thang |
| UC-F13-02 | Danh sách thang, hợp đồng, lịch, lệnh, lịch sử và tài liệu | GET /portal/assets, /contracts, /maintenance-calendar, /service-orders, /assets/{id}/service-history, /documents | customer_portal_grants lọc elevator_assets, contract_assets, maintenance_occurrences, service_orders, attachments |
| UC-F13-03 | Gửi yêu cầu, ảnh, theo dõi SLA, xác nhận và phản hồi | POST /portal/service-requests, /portal/service-orders/{id}/confirm, /feedback và GET /portal/service-requests/{id} | repair_requests, attachments, service_order_events và audit_logs gắn tài khoản khách |
| UC-F13-04 | Trang từ chối truy cập và liên kết trực tiếp | GET /portal/assets/{id}, /portal/documents/{id} | mọi truy vấn kiểm tra customer_portal_grants theo người dùng, từ chối 403 hoặc 404 khi vượt quyền |
| UC-F14-01 | Trung tâm thông báo, mẫu, sự kiện, đã đọc và thử lại | GET /notifications và POST /notifications/{id}/read, /retry | notifications, notification_templates liên kết sự kiện và người nhận, ghi số lần thử và lỗi |
| UC-F14-02 | Hộp thư đi email và SMS mô phỏng | GET /notification-outbox | notification_outbox chống gửi lặp theo sự kiện, kênh và người nhận, mặc định chỉ ghi mô phỏng |
| UC-F14-03 | Tải lên, tải xuống và xem phiên bản tệp | POST /attachments và GET /attachments/{id}/download | attachments lưu phiên bản, mã kiểm tra toàn vẹn, loại, kích thước và liên kết quyền, tệp cục bộ ngoài vùng web |
| UC-F14-04 | Tra cứu nhật ký theo người, hành động và đối tượng | GET /audit-logs | audit_logs chỉ ghi thêm, chỉ mục theo đối tượng và thời gian, loại dữ liệu cá nhân nhạy cảm và thông tin xác thực |
| UC-F15-01 | Bảng chỉ số theo vai trò và danh sách nguồn | GET /reports/dashboard và /reports/{metric}/details | truy vấn chỉ đọc trên bảng gốc F15-02–09 với cùng bộ lọc và phạm vi khi truy chi tiết |
| UC-F15-02 | Phễu bán hàng, chuyển đổi, dự báo và kết quả báo giá | GET /reports/sales | leads, opportunities, quotations, quotation_versions thống nhất kỳ đóng, tránh đếm lặp phiên bản |
| UC-F15-03 | Tiến độ dự án, lỗi lắp đặt, bàn giao đúng hạn | GET /reports/projects | project_tasks theo trọng số, project_milestones, punch_list_items và handover_records đối chiếu lịch gốc |
| UC-F15-04 | Số lượng, trạng thái, tuổi thang và hạn bảo hành | GET /reports/assets, /warranty | elevator_assets và warranty_registrations lọc theo ngày hết hạn 30, 60, 90 ngày |
| UC-F15-05 | Bảo trì đến hạn, quá hạn và tỷ lệ hoàn thành đúng kỳ | GET /reports/maintenance | maintenance_occurrences tính theo kỳ đến hạn, đối chiếu thời gian hoàn thành trong cửa sổ cho phép |
| UC-F15-06 | Số lệnh, SLA, sửa lần đầu, mở lại, tồn đọng và khẩn cấp | GET /reports/service-sla | service_orders, service_order_events, service_executions tính từng lệnh, xét thời gian tạm dừng và lần mở lại |
| UC-F15-07 | Tồn, giữ hàng, khả dụng, luân chuyển, cảnh báo và tiêu hao | GET /reports/inventory | stock_transactions, stock_reservations, material_usages đối soát theo kho, vật tư, lệnh và dự án |
| UC-F15-08 | Dự toán và thực tế theo thang, lệnh, chi nhánh và loại tính phí | GET /reports/costs | service_costs, cost_approvals cộng một lần trên mỗi dòng đã duyệt, tách bảo hành và tính phí |
| UC-F15-09 | Khối lượng, hiệu suất, giờ công, di chuyển, đúng hạn và làm lại | GET /reports/technicians | service_assignments, technician_availability, service_executions, service_order_events loại các khoảng chờ hợp lệ theo công thức công bố |
| UC-F15-10 | Bộ lọc kỳ, chi nhánh, dịch vụ, khách, thang, kỹ thuật viên và xuất CSV | GET /reports/{metric}/export | dùng cùng truy vấn gốc đã lọc, kiểm tra quyền xuất, ghi audit_logs |
| UC-F16-01 | Cấu hình mã, trạng thái, lý do, mẫu, SLA, hạn mức, lịch và ngày nghỉ | GET/PUT /settings/{key} và GET/POST /sla-policies, /checklist-templates | number_sequences, system_settings, checklist_template_versions, service_sla_policies, notification_templates, business_calendar giữ phiên bản đang dùng |
| UC-F16-02 | Xem trước nhập, báo lỗi từng dòng, xác nhận nhập và xuất | POST /imports/preview, /imports/commit và GET /imports/{id}/errors, /exports/{dataset} | import_jobs, import_errors gắn phiên bản tệp, kiểm tra lại trước khi ghi nguyên lô, không nhập ngầm một phần |
| UC-F16-03 | Cảnh báo, xác nhận hai bước và tạo lại dữ liệu demo | POST /demo/reset-preview, /demo/reset, /demo/seed chỉ tại Development hoặc Demo | demo_runs nhận diện tập dữ liệu DEMO, khóa duy nhất theo hồ sơ và mã mẫu, giữ nguyên dữ liệu thật và cấu hình |

## Hai quyết định kiến trúc đề xuất, chờ phê duyệt

### ELMS-005 · Bình quân di động

Theo [mô hình kho và chi phí](../docs/17_INVENTORY_AND_COST_MODEL.md), đề xuất tính theo vật tư và kho tại thời điểm ghi sổ. Khi nhập, giá mới bằng (giá trị tồn trước nhập + giá trị nhập) / (lượng tồn trước nhập + lượng nhập). Ví dụ, 10 chiếc giá 100 và 5 chiếc giá 130 cho giá bình quân 110. Xuất giữ đơn giá tại giao dịch, trả hàng theo giá xuất gốc, chuyển kho giữ nguyên tổng giá trị. Ghi nhận chi phí vật tư đã dùng từ nguồn xuất, không cộng lại lúc giữ chỗ hoặc cấp phát. Giao dịch đã ghi sổ chỉ điều chỉnh bằng bút toán bù.

Phương án này bám giá nhập thực tế. Giá chuẩn đòi hỏi quản lý thêm phiên bản giá và chênh lệch. Trước G2 cần chốt độ chính xác, làm tròn, xử lý số dư khi hết hàng và định giá khi được phép xuất âm. Không chia cho tổng lượng bằng không. Kiểm thử cả chuỗi nhập, trả, chuyển và gửi lại cùng yêu cầu. Chỉ áp dụng một phương pháp cho sổ và báo cáo.

### ELMS-004 · Tài sản dự kiến

Đề xuất tạo planned_assets theo từng vị trí thang trên hợp đồng, tham chiếu địa điểm và mẫu. Liên kết phạm vi dự kiến tới đúng dòng hợp đồng và lệnh lắp đặt. Chưa sinh bảo hành, lịch bảo trì hoặc quyền truy cập thang chính thức từ phạm vi dự kiến. Khi bàn giao đủ điều kiện, trong một giao dịch ghi ngắn tạo thang chính thức, liên kết duy nhất với vị trí dự kiến và chuyển đúng phạm vi đã chọn vào contract_assets và service_agreement_assets. Kiểm tra lại hiệu lực trước khi sử dụng. Gửi lại cùng lệnh phải trả cùng kết quả. Đăng ký bảo hành theo chính sách và lưu dấu vết bàn giao.

So với dùng trạng thái Draft của elevator_assets, bảng riêng tăng chi phí ánh xạ nhưng giảm nguy cơ tính nhầm thang dự kiến vào tài sản vận hành. Thang đang hoạt động hoặc bên ngoài lắp vẫn liên kết trực tiếp, không bắt buộc tạo dự án. Kiểm tra [E2E-01–03](../docs/20_END_TO_END_ACCEPTANCE.md), gồm cả hợp đồng chỉ chọn hai trong ba thang cùng địa điểm.

## Tương thích, vận hành và kiểm chứng dự kiến

1. Hiện chưa có DB ứng dụng để chuyển đổi. Sau khi được duyệt, một người sở hữu mỗi migration EF Core. Thêm bảng và khóa tùy chọn trước, kiểm tra dữ liệu và liên kết rồi mới siết ràng buộc. Giữ nguyên ID thang cũ, lịch sử và giá giao dịch đã ghi sổ. Dữ liệu thiếu nguồn phải lập danh sách đối soát, tránh tự tạo lịch sử giả. Duy trì API v1 bằng trường bổ sung tùy chọn, đánh phiên bản khi thay đổi có thể làm hỏng máy khách.
2. Một phiên bản API ghi SQLite trên đĩa cục bộ bền vững, bật WAL và khóa ngoại, giao dịch ngắn, giới hạn chờ và thử lại. Kiểm tra xung đột giữ hàng đồng thời, sinh kỳ lặp và bàn giao gửi lại. Theo dõi lỗi bận, mã truy vết, hàng chờ và dung lượng. Khi cần nhiều tiến trình ghi đồng thời, đánh giá PostgreSQL hoặc SQL Server trước khi mở rộng.
3. [Đồng bộ](../docs/10_OFFLINE_PWA_SYNC.md) phải giữ hàng chờ qua nâng cấp IndexedDB. Máy chủ xác minh phiên bản dữ liệu, quyền và phân công từng thao tác, ghi kết quả cùng giao dịch nghiệp vụ rồi mới xác nhận. Tệp tải riêng có kiểm tra toàn vẹn. Giữ nguyên mục xung đột để xử lý. Ngoại tuyến không duyệt chi phí, đổi phân công hay đóng lệnh chính thức.
4. Chạy migration trên DB trống và mẫu phiên bản trước khi có. Sao lưu nhất quán cả SQLite và tệp, thử khôi phục trong môi trường tách biệt. Đối chiếu số dòng, khóa ngoại, tồn và chi phí, chạy lại Minimal và StandardDemo theo [kịch bản mẫu](../docs/16_DATA_SIMULATION_AND_DEMO.md). Kiểm tra [phân quyền](../docs/09_SECURITY_AND_ACCESS.md) giữa chi nhánh và khách, kiểm tra [KPI](../docs/18_KPI_AND_REPORTING_CATALOG.md) với dữ liệu rỗng, mẫu số bằng không, giao dịch mới và chi tiết nguồn. Các kiểm tra này thuộc kế hoạch, chưa có kết quả thực thi.

### Đối chiếu cấu trúc ma trận

PowerShell trên Windows, tại thư mục gốc, 28/12/2026 14:54:59 +07. Lệnh sau trả mã thoát 0, đủ 78 mã theo thứ tự F01–F16 và mỗi dòng có bốn cột. Kiểm tra này chỉ xác minh cấu trúc tài liệu.

```powershell
$expected = foreach ($line in Get-Content docs/15* -Encoding UTF8) { if ($line -match '^## (F\d\d)\.') { $module=$Matches[1]; $i=0 } elseif ($line -match '^## Cross') { break } elseif ($line -match '^- ') { $i++; 'UC-{0}-{1:00}' -f $module,$i } }; $actual = foreach ($line in Get-Content project-control/PLAN_DESIGN.md -Encoding UTF8) { if ($line -match '^\| (UC-F\d\d-\d\d) \|') { if (($line.Split('|')).Count -ne 6) {throw $line}; $Matches[1] } }; if (($expected -join ',') -ne ($actual -join ',')) {throw 'Sai mã'}; $actual | Group-Object {$_.Substring(3,3)} | Select-Object Name,Count; $actual.Count; Get-Date -Format o
```
