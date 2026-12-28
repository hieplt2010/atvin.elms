# Sổ đăng ký rủi ro

| Mã | Rủi ro | Khả năng xảy ra | Tác động | Biện pháp giảm thiểu | Phụ trách | Trạng thái |
|---|---|---|---|---|---|---|
| R-001 | SQLite không phù hợp khi nhiều phiên bản ứng dụng cùng ghi. | Trung bình | Cao | Chạy một phiên bản với ổ đĩa cục bộ lưu dữ liệu bền vững, WAL và giao dịch ngắn. Lập kế hoạch chuyển đổi DB. | Kiến trúc sư | Đang xử lý |
| R-002 | Đồng bộ ngoại tuyến tạo bản ghi dịch vụ trùng hoặc xung đột. | Cao | Cao | Dùng khóa chống xử lý trùng, quản lý phiên bản, chính sách xử lý xung đột, hàng đợi thử lại và ma trận kiểm thử. | Kiến trúc sư/QA | Đang xử lý |
| R-003 | Áp dụng nhầm phạm vi dịch vụ cho toàn bộ địa điểm. | Trung bình | Cao | Gắn phạm vi dịch vụ với từng `ElevatorAsset` và kiểm thử hợp đồng chỉ bao phủ một phần tài sản. | BA/QA | Đang xử lý |
| R-004 | GPS bị xem là bằng chứng quyết định về việc kỹ thuật viên có mặt. | Trung bình | Trung bình | Lưu độ chính xác và thời điểm phía máy khách/máy chủ. Dùng GPS làm bằng chứng hỗ trợ. | BA/Bảo mật | Đang xử lý |
| R-005 | Kết quả của agent được chấp nhận khi thiếu bằng chứng độc lập. | Trung bình | Cao | Yêu cầu bàn giao và xét duyệt QA/QC độc lập. | PM | Đang xử lý |
| R-006 | Báo cáo sản phẩm hoàn thiện dựa trên tài liệu dù độ bao phủ triển khai là 0%. | Cao | Nghiêm trọng | Giữ trạng thái `MISSING` cho F01–F16 đến khi có mã và bằng chứng độc lập. | PM/QC | Đang xử lý |
| R-007 | Thiếu phân rã UC, câu chuyện người dùng và AC làm bỏ sót phạm vi trong 78 nhóm chức năng. | Cao | Nghiêm trọng | Hoàn thành ELMS-001 trước khi mở mốc triển khai. | BA/PM | Đang xử lý |
| R-008 | Thiếu kiểm thử tự động và E2E khiến lỗi hồi quy về quyền, sổ kho, chi phí, ngoại tuyến và vòng đời khó phát hiện. | Cao | Nghiêm trọng | Xây bộ kiểm thử liên kết UC và chạy E2E-01–E2E-11 trước phát hành. | QA | Đang xử lý |
| R-009 | Chưa chốt cách tính giá tồn kho dẫn đến chênh lệch giữa định giá trong sổ kho và báo cáo chi phí. | Trung bình | Cao | Đã duyệt ADR-M1-005. Kiểm thử làm tròn và đối soát. | Kiến trúc sư/PM | Đang xử lý |
| R-010 | Tài sản trước bàn giao chưa được định nghĩa rõ, ảnh hưởng chuỗi truy vết Hợp đồng → Dự án → Tài sản. | Trung bình | Cao | Đã duyệt ADR-M1-004. Kiểm tra ánh xạ một-một, chống bàn giao lặp tại F05/F06. | BA/Kiến trúc sư | Đang xử lý |
| R-011 | Nhiều phụ thuộc giữa F01–F16 làm tăng rủi ro tích hợp và phải làm lại. | Cao | Cao | Triển khai nền tảng trước, hoàn thiện từng luồng nghiệp vụ xuyên suốt, duy trì các mốc xét duyệt và chạy E2E thường xuyên. | PM/Kiến trúc sư | Đang xử lý |
