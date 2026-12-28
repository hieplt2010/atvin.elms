# PROMPT PM-09 — Lập kế hoạch hoàn thiện toàn bộ sản phẩm

PM, dựa trên kết quả Functional Gap Audit mới nhất, hãy điều phối BA, Architect, Dev, QA, QC, Security và DevOps để lập kế hoạch hoàn thiện ELMS.

Ràng buộc: MVP chỉ dùng .NET 10, Angular, SQLite/EF Core, IndexedDB PWA và local file storage. Không cắt giảm chức năng F01–F16. Được phép mô phỏng nguồn ngoài/phần cứng, nhưng business logic phải thật và persist SQLite.

Yêu cầu:
- Phân rã mọi gap thành Work Item nhỏ, có ID, owner, dependency, AC, impacted UI/API/DB, test và demo scenario.
- Xác định vertical slice và thứ tự triển khai để mỗi lát cắt có thể chạy end-to-end.
- Ưu tiên nền tảng/domain chung trước; tránh tạo toàn bộ UI tĩnh rồi mới làm backend.
- Nêu migration/data compatibility, security, audit, report/KPI và offline impact.
- Tách việc có thể song song và việc phải tuần tự; tránh nhiều Agent sửa cùng file/schema.
- Mỗi Work Item phải có QA/QC gates và evidence.
- Đề xuất milestone, exit criteria và release criteria.

PM phải trình bày kế hoạch và các quyết định cần chủ dự án duyệt; chưa tự triển khai code trong prompt này.
