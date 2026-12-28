# Chỉ mục 78 việc con · PM-09

Đề xuất ngày 28/12/2026. Mỗi dòng có chủ sở hữu triển khai là Dev sau G3. Xem [phụ thuộc và điều kiện theo mốc](COMPLETION_PLAN.md), [nghiệp vụ, AC và quyền](PLAN_BUSINESS.md), [UI, API và dữ liệu](PLAN_DESIGN.md), [kiểm thử và demo](PLAN_TESTS.md) theo cùng mã UC. Chỉ mục dùng để tra cứu, các bảng nguồn quy định chi tiết. Khi đổi mã hoặc mốc, PM đối chiếu lại cả bốn bảng.

Mỗi việc cần bằng chứng riêng từ G4, QA tại G5, QC tại G6 và Security theo G7. Toàn bộ đang chờ duyệt, chưa có bằng chứng chạy.

| Mốc | Mã việc | Mã UC | Màn hình hoặc tác vụ | AC | Ca thử | Luồng đối chiếu |
|---|---|---|---|---|---|---|
| M1 | ELMS-010-F01-01 | UC-F01-01 | Đăng nhập, đổi và đặt lại mật khẩu, khóa tài khoản | AC-F01-01 | TC-F01-01 | E2E-10 |
| M1 | ELMS-010-F01-02 | UC-F01-02 | Người dùng, nhiều vai trò và phạm vi | AC-F01-02 | TC-F01-02 | E2E-10 |
| M1 | ELMS-010-F01-03 | UC-F01-03 | Sơ đồ tổ chức, hồ sơ nhân viên, chứng chỉ và lịch ca | AC-F01-03 | TC-F01-03 | E2E-10 |
| M1 | ELMS-010-F01-04 | UC-F01-04 | Ma trận quyền theo mô-đun và hành động | AC-F01-04 | TC-F01-04 | E2E-10 |
| M2 | ELMS-020-F02-01 | UC-F02-01 | Hồ sơ khách hàng, liên hệ và người phụ trách | AC-F02-01 | TC-F02-01 | Demo riêng F02-01 |
| M2 | ELMS-020-F02-02 | UC-F02-02 | Địa điểm, bản đồ, giờ vào và lưu ý an toàn | AC-F02-02 | TC-F02-02 | E2E-04 |
| M2 | ELMS-020-F02-03 | UC-F02-03 | Dòng thời gian tương tác, hồ sơ và dịch vụ | AC-F02-03 | TC-F02-03 | E2E-01 |
| M2 | ELMS-020-F02-04 | UC-F02-04 | So trùng, đánh dấu và hợp nhất | AC-F02-04 | TC-F02-04 | Demo riêng F02-04 |
| M2 | ELMS-020-F03-01 | UC-F03-01 | Mẫu thang và tài liệu thông số | AC-F03-01 | TC-F03-01 | E2E-01 |
| M2 | ELMS-020-F03-02 | UC-F03-02 | Hồ sơ thang, đơn vị lắp đặt, quản lý và ảnh | AC-F03-02 | TC-F03-02 | E2E-01 |
| M2 | ELMS-020-F03-03 | UC-F03-03 | Tiếp nhận thang bên ngoài | AC-F03-03 | TC-F03-03 | E2E-03 |
| M2 | ELMS-020-F03-04 | UC-F03-04 | Lịch sử thang, thay linh kiện, đổi, thu hồi và in QR | AC-F03-04 | TC-F03-04 | Demo riêng F03-04 |
| M2 | ELMS-020-F03-05 | UC-F03-05 | Tra cứu thang, lịch sử vòng đời | AC-F03-05 | TC-F03-05 | E2E-03 |
| M3 | ELMS-030-F04-01 | UC-F04-01 | Nhập đầu mối kinh doanh, chiến dịch, nhu cầu và ngân sách | AC-F04-01 | TC-F04-01 | E2E-01 |
| M3 | ELMS-030-F04-02 | UC-F04-02 | Đánh giá, giao lại, lịch chăm sóc và nhật ký | AC-F04-02 | TC-F04-02 | E2E-01 |
| M3 | ELMS-030-F04-03 | UC-F04-03 | Bảng cơ hội, giai đoạn, đối thủ và lý do mất | AC-F04-03 | TC-F04-03 | Demo riêng F04-03 |
| M3 | ELMS-030-F04-04 | UC-F04-04 | Lịch và biên bản khảo sát hiện trường | AC-F04-04 | TC-F04-04 | E2E-01 |
| M3 | ELMS-030-F04-05 | UC-F04-05 | Soạn báo giá nhiều dòng, thuế, chiết khấu, hiệu lực và trạng thái | AC-F04-05 | TC-F04-05 | E2E-01 |
| M3 | ELMS-030-F04-06 | UC-F04-06 | So sánh, duyệt theo hạn mức, in và chuyển hợp đồng | AC-F04-06 | TC-F04-06 | E2E-01 |
| M3 | ELMS-030-F05-01 | UC-F05-01 | Soạn hợp đồng trực tiếp hoặc từ báo giá | AC-F05-01 | TC-F05-01 | E2E-01 |
| M3 | ELMS-030-F05-02 | UC-F05-02 | Duyệt, ký, kích hoạt, tạm ngừng và kết thúc | AC-F05-02 | TC-F05-02 | E2E-02 |
| M3 | ELMS-030-F05-03 | UC-F05-03 | Dòng hợp đồng, phụ lục thay đổi giá, phạm vi và gia hạn | AC-F05-03 | TC-F05-03 | Demo riêng F05-03 |
| M3 | ELMS-030-F05-04 | UC-F05-04 | Chọn từng thang, gói dịch vụ, thời hạn và SLA | AC-F05-04 | TC-F05-04 | E2E-02 |
| M3 | ELMS-030-F05-05 | UC-F05-05 | Cảnh báo hạn và yêu cầu ngoại lệ bảo trì | AC-F05-05 | TC-F05-05 | E2E-02 |
| M3 | ELMS-040-F06-01 | UC-F06-01 | Dự án từ hợp đồng, cây công việc, mốc, rủi ro và vấn đề | AC-F06-01 | TC-F06-01 | E2E-01 |
| M3 | ELMS-040-F06-02 | UC-F06-02 | Lịch lắp đặt từng vị trí, nhân lực, vật tư và nhật ký | AC-F06-02 | TC-F06-02 | E2E-09 |
| M3 | ELMS-040-F06-03 | UC-F06-03 | Kiểm tra chất lượng, danh sách lỗi, kiểm định và nghiệm thu | AC-F06-03 | TC-F06-03 | E2E-01 |
| M3 | ELMS-040-F06-04 | UC-F06-04 | Hồ sơ bàn giao, hướng dẫn, chữ ký mô phỏng | AC-F06-04 | TC-F06-04 | E2E-01 |
| M3 | ELMS-040-F06-05 | UC-F06-05 | Kích hoạt thang và tra chuỗi hợp đồng đến bảo hành | AC-F06-05 | TC-F06-05 | E2E-01 |
| M3 | ELMS-050-F07-01 | UC-F07-01 | Chính sách bảo hành theo mẫu, hợp đồng và thang | AC-F07-01 | TC-F07-01 | E2E-01 |
| M3 | ELMS-050-F07-02 | UC-F07-02 | Đăng ký khi bàn giao, thời gian và ngoại lệ | AC-F07-02 | TC-F07-02 | E2E-01 |
| M4 và M5 | ELMS-050-F07-03 | UC-F07-03 | Tiếp nhận, xác minh, duyệt, từ chối và ghi chi phí ngoài bảo hành | AC-F07-03 | TC-F07-03 | Demo riêng F07-03 |
| M4 | ELMS-050-F07-04 | UC-F07-04 | Lịch sử yêu cầu, ảnh và tài liệu | AC-F07-04 | TC-F07-04 | Demo riêng F07-04 |
| M4 | ELMS-050-F08-01 | UC-F08-01 | Kế hoạch bảo trì theo thang, kỹ năng và mẫu công việc | AC-F08-01 | TC-F08-01 | E2E-04 |
| M4 | ELMS-050-F08-02 | UC-F08-02 | Lịch kỳ bảo trì, quá hạn, dời và hủy | AC-F08-02 | TC-F08-02 | E2E-04 |
| M4 | ELMS-050-F08-03 | UC-F08-03 | Tạo lệnh tự động hoặc thủ công, ghi lỡ hẹn và hẹn lại | AC-F08-03 | TC-F08-03 | E2E-04 |
| M4 | ELMS-060-F09-01 | UC-F09-01 | Phiếu yêu cầu đa kênh, nguy cơ an toàn và tệp | AC-F09-01 | TC-F09-01 | E2E-05 |
| M4 | ELMS-060-F09-02 | UC-F09-02 | Phân loại, so trùng, hạn phản hồi, khôi phục và xử lý | AC-F09-02 | TC-F09-02 | E2E-05 |
| M4 | ELMS-060-F09-03 | UC-F09-03 | Chuyển yêu cầu thành lệnh hoặc lập trực tiếp theo loại | AC-F09-03 | TC-F09-03 | E2E-04 |
| M4 | ELMS-060-F09-04 | UC-F09-04 | Bảng điều phối, lịch nghỉ, kỹ năng và tải đội | AC-F09-04 | TC-F09-04 | E2E-05 |
| M4 | ELMS-060-F09-05 | UC-F09-05 | Nhận, từ chối, thực hiện nhiều lần, tạm dừng và tiếp tục | AC-F09-05 | TC-F09-05 | E2E-05 |
| M4 | ELMS-060-F09-06 | UC-F09-06 | Chẩn đoán, kết quả sửa, kiểm thử an toàn và hẹn tiếp | AC-F09-06 | TC-F09-06 | E2E-05 |
| M4 | ELMS-060-F09-07 | UC-F09-07 | Giám sát duyệt, xác nhận, đóng, hủy và mở lại | AC-F09-07 | TC-F09-07 | E2E-05 |
| M5 | ELMS-100-F10-01 | UC-F10-01 | Danh mục vật tư, mã vạch, tương thích và ngưỡng đặt hàng | AC-F10-01 | TC-F10-01 | E2E-06 |
| M5 | ELMS-100-F10-02 | UC-F10-02 | Kho, vị trí, lô và serial | AC-F10-02 | TC-F10-02 | E2E-09 |
| M5 | ELMS-100-F10-03 | UC-F10-03 | Phiếu nhập, xuất, chuyển, hoàn, kiểm kê và duyệt điều chỉnh | AC-F10-03 | TC-F10-03 | E2E-09 |
| M5 | ELMS-100-F10-04 | UC-F10-04 | Giữ hàng, cấp cho kỹ thuật viên, dùng, trả và thanh lý | AC-F10-04 | TC-F10-04 | E2E-06 |
| M5 | ELMS-100-F10-05 | UC-F10-05 | Sổ giao dịch, tồn thực, giữ chỗ, khả dụng và đang chuyển | AC-F10-05 | TC-F10-05 | E2E-06 |
| M5 | ELMS-100-F10-06 | UC-F10-06 | Cảnh báo tồn thấp và xác nhận xuất âm | AC-F10-06 | TC-F10-06 | E2E-06 |
| M5 | ELMS-100-F11-01 | UC-F11-01 | Bảng giá nhân công, đi lại, vật tư và danh mục chi | AC-F11-01 | TC-F11-01 | E2E-06 |
| M5 | ELMS-100-F11-02 | UC-F11-02 | Dự toán, ngân sách dự án và thực chi theo nguồn | AC-F11-02 | TC-F11-02 | E2E-06, E2E-09 |
| M5 | ELMS-100-F11-03 | UC-F11-03 | Chi tiết chi phí liên kết dự án, lệnh, lần thực hiện, thang, khách và chi nhánh | AC-F11-03 | TC-F11-03 | E2E-06 |
| M5 | ELMS-100-F11-04 | UC-F11-04 | Hàng đợi duyệt chi phí, chứng từ và phân loại tính phí | AC-F11-04 | TC-F11-04 | E2E-06 |
| M5 | ELMS-100-F11-05 | UC-F11-05 | So sánh dự toán, thực tế và lãi gộp tham khảo | AC-F11-05 | TC-F11-05 | E2E-06 |
| M6 | ELMS-070-F12-01 | UC-F12-01 | Việc của tôi, lịch, thang, hướng dẫn, QR, GPS, ảnh, giờ công, vật tư, chi phí và xác nhận | AC-F12-01 | TC-F12-01 | E2E-04, E2E-07 |
| M6 | ELMS-070-F12-02 | UC-F12-02 | Tải công việc được giao, hàng chờ và dung lượng tệp | AC-F12-02 | TC-F12-02 | E2E-07 |
| M6 | ELMS-070-F12-03 | UC-F12-03 | Thử lại, xử lý xung đột, khôi phục sau mở lại và cảnh báo đăng xuất | AC-F12-03 | TC-F12-03 | E2E-07 |
| M6 | ELMS-080-F13-01 | UC-F13-01 | Mời, kích hoạt, khóa và cấp phạm vi khách hàng | AC-F13-01 | TC-F13-01 | E2E-08 |
| M6 | ELMS-080-F13-02 | UC-F13-02 | Danh sách thang, hợp đồng, lịch, lệnh, lịch sử và tài liệu | AC-F13-02 | TC-F13-02 | E2E-08 |
| M6 | ELMS-080-F13-03 | UC-F13-03 | Gửi yêu cầu, ảnh, theo dõi SLA, xác nhận và phản hồi | AC-F13-03 | TC-F13-03 | E2E-05 |
| M6 | ELMS-080-F13-04 | UC-F13-04 | Trang từ chối truy cập và liên kết trực tiếp | AC-F13-04 | TC-F13-04 | E2E-08 |
| M1 | ELMS-120-F14-01 | UC-F14-01 | Trung tâm thông báo, mẫu, sự kiện, đã đọc và thử lại | AC-F14-01 | TC-F14-01 | E2E-05 |
| M1 | ELMS-120-F14-02 | UC-F14-02 | Hộp thư đi email và SMS mô phỏng | AC-F14-02 | TC-F14-02 | Demo riêng F14-02 |
| M1 | ELMS-120-F14-03 | UC-F14-03 | Tải lên, tải xuống và xem phiên bản tệp | AC-F14-03 | TC-F14-03 | E2E-08 |
| M1 | ELMS-120-F14-04 | UC-F14-04 | Tra cứu nhật ký theo người, hành động và đối tượng | AC-F14-04 | TC-F14-04 | E2E-10 |
| M7 | ELMS-090-F15-01 | UC-F15-01 | Bảng chỉ số theo vai trò và danh sách nguồn | AC-F15-01 | TC-F15-01 | E2E-10 |
| M7 | ELMS-110-F15-02 | UC-F15-02 | Phễu bán hàng, chuyển đổi, dự báo và kết quả báo giá | AC-F15-02 | TC-F15-02 | E2E-01 |
| M7 | ELMS-110-F15-03 | UC-F15-03 | Tiến độ dự án, lỗi lắp đặt, bàn giao đúng hạn | AC-F15-03 | TC-F15-03 | E2E-09 |
| M7 | ELMS-110-F15-04 | UC-F15-04 | Số lượng, trạng thái, tuổi thang và hạn bảo hành | AC-F15-04 | TC-F15-04 | Demo riêng F15-04 |
| M7 | ELMS-110-F15-05 | UC-F15-05 | Bảo trì đến hạn, quá hạn và tỷ lệ hoàn thành đúng kỳ | AC-F15-05 | TC-F15-05 | E2E-04 |
| M7 | ELMS-110-F15-06 | UC-F15-06 | Số lệnh, SLA, sửa lần đầu, mở lại, tồn đọng và khẩn cấp | AC-F15-06 | TC-F15-06 | E2E-05 |
| M7 | ELMS-110-F15-07 | UC-F15-07 | Tồn, giữ hàng, khả dụng, luân chuyển, cảnh báo và tiêu hao | AC-F15-07 | TC-F15-07 | E2E-09 |
| M7 | ELMS-110-F15-08 | UC-F15-08 | Dự toán và thực tế theo thang, lệnh, chi nhánh và loại tính phí | AC-F15-08 | TC-F15-08 | E2E-06 |
| M7 | ELMS-110-F15-09 | UC-F15-09 | Khối lượng, hiệu suất, giờ công, di chuyển, đúng hạn và làm lại | AC-F15-09 | TC-F15-09 | E2E-04 |
| M7 | ELMS-090-F15-10 | UC-F15-10 | Bộ lọc kỳ, chi nhánh, dịch vụ, khách, thang, kỹ thuật viên và xuất CSV | AC-F15-10 | TC-F15-10 | E2E-10 |
| M1 | ELMS-130-F16-01 | UC-F16-01 | Cấu hình mã, trạng thái, lý do, mẫu, SLA, hạn mức, lịch và ngày nghỉ | AC-F16-01 | TC-F16-01 | Demo riêng F16-01 |
| M7 | ELMS-130-F16-02 | UC-F16-02 | Xem trước nhập, báo lỗi từng dòng, xác nhận nhập và xuất | AC-F16-02 | TC-F16-02 | Demo riêng F16-02 |
| M7 | ELMS-130-F16-03 | UC-F16-03 | Cảnh báo, xác nhận hai bước và tạo lại dữ liệu demo | AC-F16-03 | TC-F16-03 | E2E-11 |
