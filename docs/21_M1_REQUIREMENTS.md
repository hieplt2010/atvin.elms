# M1 · Yêu cầu nền tảng và lần trình diễn đầu

## ELMS-001 · Phạm vi nghiệp vụ theo DEC-001

BA đã đối chiếu [78 ca sử dụng](../project-control/PLAN_BUSINESS.md) với [danh mục](15_FUNCTIONAL_CATALOG.md) theo mã, thứ tự và nội dung. Giữ nguyên mã UC-Fxx-yy và AC-Fxx-yy. Trạng thái chờ trong đề xuất ban đầu đã được cập nhật theo [quyết định](../project-control/DECISION_LOG.md). Tài liệu này bổ sung yêu cầu chung và chi tiết cho phần đầu M1. PM xét G1 theo từng phần.

- **AC-M1-01**. F01–F16 lần lượt có 4, 4, 5, 6, 5, 5, 4, 3, 7, 6, 5, 3, 4, 4, 10, 3 ca. Mỗi ca có tác nhân, mục tiêu, quyền, kết quả mong đợi và ngoại lệ. Khi tách nhỏ, giữ liên kết đến ca gốc. Từng phần phải bổ sung từ điển trường, luồng, phân quyền và kiểm thử theo [truy vết](19_REQUIREMENT_TRACEABILITY.md) trước khi xét các mốc tương ứng.
- **AC-M1-02**. Áp dụng [BR-001–054](05_BUSINESS_RULES.md) và [quy trình](06_WORKFLOWS.md). Kiểm tra trường bắt buộc, kiểu, miền giá trị, mã duy nhất theo nghiệp vụ, liên kết, thứ tự ngày và quyền tại máy chủ. Trường tùy chọn có thể bỏ trống, khi nhập phải hợp lệ. Trạng thái chỉ đổi bằng lệnh có quyền đúng bước. Từ chối dữ liệu sai, trạng thái cũ hoặc chuyển trái phép, giữ nguyên dữ liệu nghiệp vụ và phản hồi an toàn. Ngoại lệ chỉ theo quy tắc cho phép, lưu lý do, người và thời điểm. Giữ lịch sử, không xóa giao dịch đã ghi sổ.

## ELMS-003 · Ma trận quyền cho lần trình diễn

**AC-M1-03**. Kiểm tra quyền đọc chi nhánh trên từng truy vấn danh sách và chi tiết theo BR-025–028 và [quy tắc truy cập](09_SECURITY_AND_ACCESS.md). Chỉ hợp nhất phạm vi của các vai trò cấp đúng hành động. Quyền đọc không cấp quyền ghi. Tên vai trò dưới đây mô tả dữ liệu thử.

| Tác nhân và điều kiện | Danh sách khi có A và B | Chi tiết A | Chi tiết B |
|---|---|---|---|
| Chưa xác thực, phiên hết hạn hoặc đã đăng xuất | 401 | 401 | 401 |
| Quản lý có quyền đọc toàn doanh nghiệp (Global) | A và B | Cho phép | Cho phép |
| Quản lý chỉ có quyền đọc chi nhánh A (Branch) | Chỉ A | Cho phép | 403 hoặc 404 |
| Quản lý được đọc cả A và B qua hai quyền riêng | A và B, mỗi dòng một lần | Cho phép | Cho phép |
| Người có quyền đọc theo chi nhánh nhưng tập được cấp rỗng | Rỗng | 403 hoặc 404 | 403 hoặc 404 |
| Người thiếu quyền đọc, kể cả kỹ thuật viên chỉ có việc được giao (Assigned) hoặc khách chỉ có hồ sơ được cấp (Customer) | 403 | 403 hoặc 404 | 403 hoặc 404 |

Assigned giới hạn trong công việc được giao. Customer giới hạn theo từng khách, địa điểm và thang được cấp. Không suy ra quyền xem danh bạ chi nhánh từ hai phạm vi này. Ma trận các nghiệp vụ khác theo từng dòng của hồ sơ 78 ca, chi tiết hóa theo từng đợt.

## ELMS-004 và ELMS-005 · Quy tắc đã chốt cho các đợt sau

- **AC-M1-04**. DEC-002, UC-F05-04, UC-F06-05, E2E-01–03. Kinh doanh định danh riêng từng thang dự kiến. Chọn A và B tại nơi có A/B/C không bao phủ C. Chặn dịch vụ trước bàn giao thang dự kiến. Khi đủ điều kiện BR-038, kích hoạt đúng thang một lần, giữ liên kết hợp đồng, dự án, lắp đặt và bảo hành. Gửi lại không tạo bản thứ hai. Thang đang vận hành do bên ngoài lắp được tiếp nhận độc lập, không cần dự án nội bộ.
- **AC-M1-05**. DEC-003, UC-F10-05, UC-F11-02, UC-F15-07–08, E2E-06. Thủ kho nhập 10 đơn vị giá 100 và 10 giá 200 từ tồn 0, bình quân di động là 150. Xuất 2 có giá trị 300, còn 18 trị giá 2.700. Nhập sau không đổi giá xuất cũ. Giữ chỗ không phát sinh chi phí. Sổ kho và báo cáo dùng cùng phương pháp, giá vốn chỉ tính một lần. G2 chốt chi tiết giá, làm tròn, hoàn trả và ngoại lệ tồn theo [mô hình kho](17_INVENTORY_AND_COST_MODEL.md).

## ELMS-002, ELMS-006 và ELMS-010 · Phần đầu UC-F01-01–04, UC-F14-04

- **AC-M1-06**. Dev khởi tạo được API .NET 10, Angular và SQLite qua migration EF Core từ cơ sở dữ liệu rỗng. Dữ liệu thử cục bộ gồm hai chi nhánh và các trường hợp quyền trên. Chạy lại không nhân bản, khởi động lại vẫn đọc đúng dữ liệu. Không tạo tài khoản mặc định cho môi trường thật.
- **AC-M1-07**. Người dùng nhập tên đăng nhập và mật khẩu bắt buộc. Bỏ trống báo lỗi và không tạo phiên. Tài khoản hoạt động, thông tin đúng mở phiên và chuyển đến danh sách nếu có quyền. Sai thông tin, tài khoản khóa hoặc đã nghỉ việc đều bị từ chối với phản hồi không tiết lộ tài khoản. Áp dụng giới hạn thử và khóa tạm theo chính sách. Phiên hết hạn yêu cầu xác thực lại.
- **AC-M1-08**. Người được phép đọc tìm, lọc, sắp xếp, phân trang và chọn dòng xem chi tiết. Mỗi chi nhánh có định danh ổn định, mã duy nhất và tên không trống. Danh sách và chi tiết khớp mã, tên. Hiển thị trạng thái tải, rỗng, lỗi và cho thử lại khi lỗi kết nối. Từ chối tham số phân trang không hợp lệ. Dữ liệu lấy từ API, không gắn sẵn trên giao diện.
- **AC-M1-09**. Thử toàn bộ ma trận AC-M1-03 bằng API và giao diện. Lọc phạm vi trước khi đếm, sắp xếp và phân trang. Người chỉ có A tìm B không nhận dòng hay tổng số của B. Đổi đường dẫn hoặc gửi mã B trực tiếp không trả dữ liệu B. Thu hồi quyền có hiệu lực khi truy vấn lại. Bản ghi không tồn tại không trả chi tiết.
- **AC-M1-10**. Đăng xuất kết thúc phiên đang dùng, xóa thông tin phiên phía trình duyệt, trở về đăng nhập. Quay lại không hiện hồ sơ cũ. Gửi lại thông tin xác thực của phiên đã đăng xuất đến tài nguyên được bảo vệ trả 401.
- **AC-M1-11**. Đăng nhập thành công, thất bại, đăng xuất và từ chối truy cập đều có nhật ký lưu bền với hành động, kết quả, giờ UTC, mã đối chiếu, tác nhân và tài nguyên khi xác định được. Không lưu mật khẩu, token hoặc thông tin cá nhân nhạy cảm.
- **AC-M1-12**. QA kiểm tra độc lập bằng kiểm thử đơn vị, tích hợp SQLite và luồng giao diện đăng nhập → danh sách → chi tiết → đăng xuất, gồm cả trường hợp từ chối trong E2E-10. Một mẫu đối chứng sai phải được bộ kiểm thử phát hiện. Gắn kết quả, lệnh, môi trường và bằng chứng đã lọc bí mật với từng AC. QC kiểm tra truy vết, Security kiểm tra xác thực và giới hạn dữ liệu.

Lần trình diễn chỉ đọc chi nhánh để kiểm tra phân quyền. Tạo, sửa tổ chức, nhân sự, lịch ca, đổi và đặt lại mật khẩu, quản trị khóa, gán vai trò, màn hình ma trận, phần còn lại của nhật ký, thông báo, tệp và cấu hình vẫn thuộc [kế hoạch M1](../project-control/COMPLETION_PLAN.md). Các nghiệp vụ F02–F16 khác và nghiệm thu toàn bộ E2E-01–11 giữ nguyên kế hoạch. Kết quả lần đầu chưa đủ đóng F01 hoặc toàn bộ M1.
