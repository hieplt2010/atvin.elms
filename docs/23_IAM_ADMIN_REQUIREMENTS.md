# M1 · Quản trị tài khoản, tổ chức và tra cứu nhật ký

Hồ sơ BA để PM xét G1. Kế thừa [yêu cầu M1](21_M1_REQUIREMENTS.md), [thiết kế lần đầu](22_M1_DESIGN.md), [BR-025–028](05_BUSINESS_RULES.md), [an toàn và riêng tư](09_SECURITY_AND_ACCESS.md), [danh mục](15_FUNCTIONAL_CATALOG.md), [ca sử dụng](../project-control/PLAN_BUSINESS.md) và [ca kiểm thử](../project-control/PLAN_TESTS.md). Mỗi mã AC dưới đây bổ sung AC của UC tương ứng. Chỉ quản trị trực tuyến. Không gửi email, SMS thật hoặc tạo tài khoản thật để thử.

## Quy tắc chung và quyền

Mỗi dòng xác định quyền nghiệp vụ cần kiểm tra riêng. Tên quyền kỹ thuật, giới hạn trường và cấu trúc lưu do Architect xác định ở G2. Các thao tác quản trị cần phiên hiện hành, quyền hành động và phạm vi tài nguyên hợp lệ đồng thời. Chức danh không tự sinh quyền.

| Tác nhân | Hành động | Giới hạn dữ liệu |
|---|---|---|
| Chủ tài khoản | Đổi mật khẩu, yêu cầu và hoàn tất khôi phục cục bộ | Chỉ chính mình, khôi phục có bằng chứng riêng khi không có phiên |
| Quản trị tài khoản | Xem, tạo, sửa, khóa, mở, đặt lại mật khẩu | Từng hành động được cấp trên tài khoản đích, không mặc nhiên được cấp vai trò |
| Quản trị phân quyền | Đọc hoặc sửa ma trận, cấp hoặc thu hồi vai trò và phạm vi | Chỉ các vai trò, hành động và phạm vi được phép quản trị. Sửa vai trò dùng chung phải được phép trên toàn phạm vi bị ảnh hưởng |
| Quản lý tổ chức | Xem, tạo và sửa chi nhánh, phòng, đội, nhân viên, chứng chỉ, lịch và phân công | Kiểm tra từng loại đối tượng và chi nhánh liên quan. Tạo chi nhánh mới cần quyền tạo ở cấp tổ chức |
| Kiểm soát viên | Tra cứu và xem chi tiết nhật ký | Quyền đọc nhật ký riêng, chỉ sự kiện thuộc phạm vi được cấp. Sự kiện không xác định được chi nhánh chỉ hiển thị với quyền đọc toàn cục |

**AC-IAM-01**. Mọi danh sách có tìm kiếm, lọc, sắp xếp ổn định, phân trang, chi tiết, trạng thái đang tải, rỗng và lỗi có thể thử lại. Phạm vi lọc trước đếm và phân trang. Khi thu hồi quyền hoặc đổi người dùng, không hiển thị dữ liệu cũ. API bảo vệ từ chối phiên không hợp lệ bằng 401, thiếu hành động bằng 403, tài nguyên ngoài phạm vi như không tồn tại bằng 404. Thử với chi nhánh A và B bằng giao diện và API.

**AC-IAM-02**. Máy chủ kiểm tra trường, liên kết, trạng thái hiện tại và quyền trước ghi. Khi dữ liệu sai hoặc bản đang sửa đã cũ, thông báo lỗi và cho tải lại, không lưu một phần. Mỗi thay đổi thành công có nhật ký cùng giao dịch. Ghi nhận từ chối theo AC-M1-11. Kiểm tra kết quả sau đăng nhập lại và khởi động lại. Trạng thái đổi bằng lệnh riêng. Không xóa lịch sử.

## ELMS-010B · UC-F01-01 · Mật khẩu và khóa

| Trường | Điều kiện |
|---|---|
| Tài khoản đích | Lấy từ phiên khi tự đổi, tên đăng nhập bắt buộc khi quên, ID ổn định khi quản trị |
| Mật khẩu hiện tại | Bắt buộc và đúng khi tự đổi. Không yêu cầu người quản trị biết mật khẩu cũ |
| Mật khẩu mới, xác nhận | Bắt buộc khi nhập mật khẩu mới, khớp nhau, theo chính sách Identity. Không tự cắt khoảng trắng của mật khẩu |
| Bằng chứng khôi phục | Gắn đúng tài khoản và mục đích, có hạn dùng, dùng một lần. Không hiển thị trong danh sách, nhật ký hoặc phản hồi yêu cầu quên |
| Khóa quản trị, khóa tạm, trạng thái làm việc | Theo dõi độc lập. Mở khóa quản trị không thay đổi tình trạng nghỉ việc |

- **AC-010B-01**. Người dùng đăng nhập, nhập đúng mật khẩu hiện tại và mật khẩu mới đạt chính sách, xác nhận rồi đăng nhập lại. Phiên cũ trên hai trình duyệt và mật khẩu cũ đều bị từ chối. Sai mật khẩu hiện tại, xác nhận lệch hoặc mật khẩu mới yếu giữ nguyên mật khẩu đang dùng.
- **AC-010B-02**. Ở Development/Demo, người quên mật khẩu nhập tên đăng nhập. Có và không có tài khoản nhận cùng thông báo. Người có bằng chứng hợp lệ từ kênh mô phỏng riêng đặt mật khẩu mới rồi đăng nhập. Từ chối bằng chứng sai tài khoản, hết hạn hoặc đã dùng, kể cả hai lần gửi đồng thời chỉ một lần thành công. Giới hạn yêu cầu lặp. Không mở kênh mô phỏng ở Production.
- **AC-010B-03**. Quản trị viên chọn hồ sơ trong phạm vi, xác nhận khóa. Phiên đang dùng bị thu hồi, đăng nhập mới bị chặn ngay và vẫn bị chặn sau khi hết thời gian khóa tạm. Mở khóa cho tài khoản đang làm việc, không bị chặn khác, cho phép đăng nhập mới. Phiên cũ không hồi sinh. Giữ kiểm thử hồi quy khóa tạm năm phút sau năm lần sai liên tiếp theo tài liệu 22.
- **AC-010B-04**. Quản trị viên có quyền đặt lại mật khẩu đúng hồ sơ, thu hồi phiên và vô hiệu thông tin khôi phục cũ. Kiểm tra mật khẩu cũ bị từ chối và người dùng có thể sử dụng mật khẩu mới khi đủ điều kiện. Đặt lại khi đang khóa không mở khóa. Không trả lại mật khẩu đã lưu. Người chỉ có quyền xem bị chặn ở cả ba lệnh khóa, mở và đặt lại.

## ELMS-010C · UC-F01-02 và UC-F01-04 · Người dùng, vai trò và ma trận

| Trường | Điều kiện |
|---|---|
| Người dùng | ID bất biến, tên đăng nhập bắt buộc và duy nhất sau chuẩn hóa. Liên kết nhân viên nếu có phải đúng hồ sơ được quản lý |
| Vai trò | ID bất biến, mã duy nhất sau chuẩn hóa và tên hiển thị bắt buộc. Một người có thể có nhiều vai trò |
| Ô quyền | Cặp phân hệ và hành động có trong danh mục, chọn cấp hoặc bỏ cấp theo vai trò. Không nhận quyền lạ hoặc trùng |
| Phạm vi | Bắt buộc gắn với lần cấp vai trò. Global toàn doanh nghiệp, Branch tập chi nhánh, Assigned theo phân công, Customer theo quyền khách hàng, địa điểm và thang. Kiểm tra các ID theo loại, không suy rộng từ tập rỗng |

- **AC-010C-01**. Quản trị viên tạo người dùng và vai trò, tìm, xem chi tiết, sửa tên hiển thị vai trò hoặc liên kết hồ sơ hợp lệ. Chặn mã trùng sau chuẩn hóa và liên kết không tồn tại. Người chưa được cấp quyền không đọc được danh bạ chi nhánh. Khởi tạo thông tin xác thực theo cơ chế được duyệt ở G2, không có mật khẩu mặc định. Phần liên kết hồ sơ nghiệm thu ở 010D.1 khi có bảng nhân viên (DEC-010C-01).
- **AC-010C-02**. Mở ma trận theo vai trò, chọn quyền đọc chi nhánh, lưu rồi tải lại thấy đúng ô. Gán cho người dùng vai trò đọc tại A và vai trò khác chỉ có quyền sửa tại B. Quyền đọc chỉ thấy A, sửa A bị chặn. Cấp thêm quyền đọc B hiện A và B mỗi dòng một lần. Bỏ quyền đọc B làm B biến mất ngay lần truy vấn kế tiếp kể cả phiên cũ. Gỡ vai trò cuối cấp quyền đọc trả 403.
- **AC-010C-03**. Chạy lại sáu tình huống tài liệu 22. Kiểm tra quyền theo hành động trên từng phạm vi, gồm trường hợp được giao và khách hàng không cấp quyền danh bạ. Thử sửa tham số vượt phạm vi, tự mở rộng quyền trái phép hoặc sửa vai trò dùng chung ngoài thẩm quyền, tất cả đều bị từ chối và giữ nguyên ma trận. Không cấp mặc định Global khi thiếu phạm vi.
- **AC-010C-04**. Nhật ký cho phép truy ai đã cấp hoặc thu hồi quyền nào, vai trò và phạm vi liên quan, thời điểm và kết quả. Thực hiện thao tác đọc và sửa trên chi nhánh thật trong dữ liệu thử. Kiểm thử sửa khách hàng, công việc được giao và quyền cổng khách hàng theo PLAN_TESTS phải chạy thêm khi có F02, F09 và F13, chưa thể kết luận các hành vi đó từ danh bạ.

## ELMS-010D · UC-F01-03 · Tổ chức và ca làm việc

| Trường | Điều kiện |
|---|---|
| Chi nhánh, phòng, đội | ID ổn định, mã và tên bắt buộc. Mã chi nhánh duy nhất sau chuẩn hóa. Phòng và đội phải xác định chi nhánh. Phòng liên kết của đội nếu có phải cùng chi nhánh |
| Nhân viên | Mã định danh duy nhất, tên hiển thị, chi nhánh, trạng thái làm việc bắt buộc. Phòng, liên kết tài khoản và phân đội tùy hồ sơ. Không dùng số giấy tờ cá nhân làm mã |
| Kỹ năng và chứng chỉ | Mỗi dòng gắn một nhân viên và tên kỹ năng hoặc chứng chỉ. Ngày cấp, ngày hết hạn nếu có phải hợp lệ, ngày hết hạn không trước ngày cấp |
| Phân đội, ca và nghỉ | Nhân viên, đội khi phân đội, thời điểm bắt đầu bắt buộc. Ca và khoảng nghỉ có thời điểm kết thúc sau bắt đầu. Phân đội được phép chưa có ngày kết thúc. Hiển thị theo múi giờ doanh nghiệp |

- **AC-010D-01**. Quản lý tạo chi nhánh A, phòng dịch vụ, đội T và kỹ thuật viên K. Sửa tên, tìm theo mã, lọc theo chi nhánh, mở lại giữ ID và quan hệ. Từ chối mã chi nhánh trùng và gắn phòng B vào đội A. Người chỉ có quyền đọc không tạo hoặc sửa được. Nhận từ AC-010C-01 theo DEC-010C-01: liên kết tài khoản với hồ sơ nhân viên hợp lệ và từ chối hồ sơ không tồn tại.
- **AC-010D-02**. Gắn kỹ năng, chứng chỉ và phân K vào T. Tra cứu ngày làm việc thấy đúng đội và hạn chứng chỉ. Đổi đội theo mốc hiệu lực giữ lịch sử cũ. Ngày chứng chỉ đảo ngược bị từ chối. Không tự suy ra quyền hệ thống từ hồ sơ kỹ năng.
- **AC-010D-03**. Lập ca sáng, lọc theo ngày, đội và người, đổi giờ rồi mở lại. Chặn ca có giờ kết thúc bằng hoặc trước giờ bắt đầu. Đánh dấu K nghỉ trong một phần ca, lịch phản ánh thời gian vắng và không coi K sẵn sàng trong khoảng đó. Nghỉ theo lịch không đồng nghĩa nghỉ việc.
- **AC-010D-04**. Khi chuyển K sang nghỉ việc, tài khoản liên kết mất quyền ngay ở yêu cầu kế tiếp và không đăng nhập lại được. Dữ liệu ca, phân công, kỹ năng, chứng chỉ và lịch sử thao tác còn nguyên. Không thể dùng lệnh mở khóa quản trị để bỏ qua BR-028.

## ELMS-120A · UC-F14-04 · Tra cứu nhật ký

| Trường | Điều kiện |
|---|---|
| Sự kiện | ID ổn định, giờ UTC, hành động, kết quả, mã đối chiếu bắt buộc. ID tác nhân, loại và ID tài nguyên, phạm vi chi nhánh khi xác định được |
| Tóm tắt và thay đổi | Chỉ trường nghiệp vụ cần truy vết đã lọc. Không lưu mật khẩu, mã hoặc liên kết khôi phục, token, tiêu đề xác thực, số định danh cá nhân, nội dung tệp hoặc tên đăng nhập nhập sai |
| Bộ lọc | Tùy chọn theo tác nhân, thời gian, hành động, kết quả, đối tượng, chi nhánh và mã đối chiếu. Từ ngày không sau đến ngày. Hiển thị rõ múi giờ |

- **AC-120A-01**. Kiểm soát viên lọc theo người và khoảng thời gian, xem tiếp theo hành động, mở chi tiết theo mã đối chiếu. Đối chiếu sự kiện đăng nhập đúng, sai, đăng xuất, bị từ chối, khóa, đặt lại, sửa quyền và phân công với thao tác nguồn. Kiểm tra hai sự kiện cùng thời điểm không lặp hoặc mất khi chuyển trang.
- **AC-120A-02**. Người chỉ có quyền nhật ký A không thấy sự kiện B hoặc sự kiện thiếu phạm vi, kể cả qua tổng số, bộ lọc và đường dẫn chi tiết. Dữ liệu cũ chưa có phạm vi chỉ đọc bằng quyền toàn cục. Kiểm tra dữ liệu lưu, API, màn hình và bằng chứng thử đều không lộ các trường bị cấm.
- **AC-120A-03**. Nhật ký chỉ ghi thêm bởi hệ thống. Màn hình và API tra cứu không có thao tác tạo thủ công, sửa, xóa hoặc chuyển trạng thái vì phải bảo toàn lịch sử. Bổ sung đối soát hợp đồng, chi phí, kho, trạng thái lệnh và truy cập dữ liệu nhạy cảm khi luồng nguồn tương ứng khả dụng.

## Bàn giao

G2 cần xác định kênh nhận bằng chứng khôi phục demo cách ly, hạn dùng và giới hạn thử, cách quản trị viên đặt lại mật khẩu an toàn, cơ chế chống tự nâng quyền và ánh xạ phạm vi nhật ký. Không mặc định bổ sung kênh khôi phục thật, chính sách lưu giữ mới, quy tắc xử phạt ca chồng lấn hoặc cấp quyền quản trị theo chức danh. QA chạy từng AC với dữ liệu giả lập, giữ bằng chứng giao diện, API và SQLite theo E2E-10. QC đối chiếu truy vết, Security đánh giá độc lập. Những ca chờ nghiệp vụ nguồn phải giữ trạng thái chưa xác minh.
