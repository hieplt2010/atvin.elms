# Vấn đề và trở ngại

| Mã | Mô tả | Mức độ | Phụ trách | Trạng thái | Cách xử lý / Bằng chứng |
|---|---|---|---|---|---|
| ISSUE-001 | Đã có nền tảng M1. Cần bổ sung các nghiệp vụ và kiểm thử còn thiếu theo từng phân hệ. | Cản trở | PM/Kiến trúc sư/Dev | Đang xử lý | Kiểm kê ngày 2026-12-25 chỉ thấy tài liệu, cấu hình agent TOML và `MANIFEST.json`. Xem `FUNCTIONAL_GAP_AUDIT.md`. |
| ISSUE-002 | 78 nhóm chức năng đã có dự thảo mã UC, câu chuyện và AC, còn chờ duyệt và đặc tả đầy đủ tại G1. | Cản trở | BA | Đang xử lý | `docs/19_REQUIREMENT_TRACEABILITY.md` yêu cầu mã ổn định. Xem [chỉ mục PM-09](PLAN_INDEX.md) và [nghiệp vụ](PLAN_BUSINESS.md). |
| ISSUE-003 | Danh sách công việc từng xếp F10/F11/F15 bắt buộc vào phạm vi tương lai. | Nghiêm trọng | PM | Đã xử lý | `BACKLOG.md` đã đưa các phân hệ này về phạm vi bắt buộc ngày 2026-12-25. |
| ISSUE-004 | DEC-003 đã chọn bình quân di động. | Cao | Kiến trúc sư/PM | Đã có quyết định | `docs/17_INVENTORY_AND_COST_MODEL.md` yêu cầu chốt trước khi thiết kế lược đồ và báo cáo F10/F11. |
| ISSUE-005 | E2E-01 chọn phạm vi tài sản trước bàn giao, trong khi danh mục quy định tạo hoặc kích hoạt tài sản chính thức sau bàn giao. DEC-002 đã duyệt mô hình tài sản dự kiến. | Cao | BA/Kiến trúc sư | Đã có quyết định | Đối chiếu mô hình F05/F06 khi thiết kế chi tiết. |
| ISSUE-006 | E2E-01–E2E-11 thiếu ca kiểm thử chạy được, dữ liệu chuẩn bị, kịch bản thực thi và bằng chứng. | Cản trở | QA/Dev | Đang xử lý | QA ghi nhận `BLOCKED / NOT VERIFIED`, 0/11 kịch bản đạt ngày 2026-12-25. |
| ISSUE-007 | Đặc tả kiến trúc, API và DB chưa xác định đầy đủ trách nhiệm các phân hệ F10–F16, cấu trúc yêu cầu/phản hồi, ràng buộc lược đồ và ánh xạ quyền. | Cao | Kiến trúc sư | Đang xử lý | Xem báo cáo kiểm tra của kiến trúc sư ngày 2026-12-25. |
| ISSUE-008 | Đã chọn bộ công cụ và khởi tạo dự án theo DEC-001. | Cao | Architect và DevOps | Đã xử lý | [Thiết kế](../docs/22_M1_DESIGN.md), tệp khóa NuGet và npm. Chưa tạo kho Git. |
| BUG-001 | ELMS-002A · Angular trả 404 tại /api/v1/branches thay vì chuyển tiếp 401 từ API. | Cản trở | Dev UI và DevOps | Đã xử lý, QA PASS | 15:12:29 +07, curl.exe kiểm tra trực tiếp 5080 trả 401, trang 4200 trả 200, API qua 4200 trả 404 Express. Sau khi chuyển đúng cổng 45271, Start-Demo.ps1 -Test exit 0 lúc 15:17:31. |
| BUG-002 | ELMS-006A/010A · Chưa kiểm tra đủ chi tiết A/B cho từng phạm vi trên giao diện theo AC-M1-09. | Cao | Dev UI | Đã xử lý, QA và QC kiểm tra lại PASS | [QC](../evidence/m1/QC.md) phát hiện tại src/web/e2e/branches.spec.ts. Mở rộng ma trận và kiểm thử hồi quy sau đó. |
| ISSUE-009 | Ngưỡng mật khẩu nhập tại script demo và chính sách Identity cần thống nhất. | Thấp | Dev và DevOps | Đã sửa trong 010B.1, chờ kiểm tra lại G7 | [Đánh giá G7](../evidence/m1/SECURITY.md). Kiểm tra biên và thông báo trước khi mở rộng quản trị. |
| ISSUE-010 | Dự án không có Git, không có lịch sử, diff hoặc cách hoàn tác thay đổi. | Cao | PM/Chủ dự án | Đã xử lý | Khởi tạo Git và đẩy commit nền a79afb8 lên [GitHub](https://github.com/hieplt2010/atvin.elms) ngày 28/12/2026. Lịch sử trước mốc này không có. |
| ISSUE-011 | STATUS, BACKLOG và checklist ghi 010B.1 chậm hơn M1.md. Biểu đồ và bảng đầu AGENT_CHECKLIST vẫn phản ánh ngày 25/12. | Thấp | PM | Đã đồng bộ một phần | Đã sửa trạng thái 010B.1 ngày 28/12. PM tiếp nhận cần dựng lại biểu đồ. |
