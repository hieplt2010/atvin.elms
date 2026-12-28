# M1 · Thiết kế nền tảng và lần trình diễn đầu

Ngày 28/12/2026. Architect bàn giao để PM xét G2 theo [G1 và AC-M1-01–12](21_M1_REQUIREMENTS.md), [DEC-001–003](../project-control/DECISION_LOG.md) và [kế hoạch](../project-control/COMPLETION_PLAN.md). AC-M1-01–02 giữ nguyên 78 ca và [ma trận thiết kế](../project-control/PLAN_DESIGN.md). Đợt code này giới hạn ở ELMS-002, 006 và phần đăng nhập, đọc chi nhánh, nhật ký của ELMS-010. ELMS-003, 004 và 005 xác lập quy tắc. Phần kho và bàn giao dưới đây chưa tạo bảng hay giao diện trong lần trình diễn này.

## 1. Ranh giới triển khai và công cụ

- Dev API sở hữu **src/server**, hợp đồng OpenAPI và migration. Modular Monolith theo [kiến trúc](02_ARCHITECTURE.md). API nhận và kiểm tra DTO, Application xử lý ca sử dụng và lọc phạm vi, Domain giữ quy tắc, Infrastructure quản lý Identity, EF Core và SQLite. Phân tách bằng dự án hoặc thư mục có chiều phụ thuộc như tài liệu 02. IdentityOrganization sở hữu phiên và quyền, AuditNotification ghi nhật ký qua giao diện nội bộ.
- Dev UI sở hữu **src/web**. Angular standalone, Reactive Forms, HttpClient, router và bộ chặn yêu cầu chỉ gắn Bearer cho API nội bộ. Dev server 127.0.0.1:45271 dùng proxy với mẫu `/api/**` bao gồm mọi đường dẫn con tới **http://127.0.0.1:5080**, giữ nguyên tiền tố. Không mở CORS toàn cục. Chỉ dùng HTTP trên loopback khi phát triển. Ngoài local bắt buộc HTTPS. Không chia sẻ tệp cấu hình giữa hai người sửa.
- .NET SDK 10.0.401, net10.0. Gói **10.0.16** gồm Microsoft.AspNetCore.Identity.EntityFrameworkCore cho kho Identity, Microsoft.EntityFrameworkCore.Sqlite cho DB, Microsoft.EntityFrameworkCore.Design chỉ lúc thiết kế và công cụ cục bộ dotnet-ef cho migration, Microsoft.AspNetCore.Authentication.JwtBearer cho JWT và Microsoft.AspNetCore.OpenApi cho đặc tả ở Development. Dùng API giới hạn tần suất tích hợp sẵn. Kiểm thử dùng Microsoft.AspNetCore.Mvc.Testing 10.0.16, Microsoft.NET.Test.Sdk 17.13.0, xunit 2.9.3, xunit.runner.visualstudio 3.1.5.
- Node 22.13.0, npm 11.4.1 theo phiên PowerShell, không thay mặc định hệ thống. Angular core, common, compiler, forms, platform-browser, router và compiler-cli **21.2.28**, CLI và build **21.2.34**, TypeScript 5.9.3, RxJS 7.8.2, tslib 2.8.1. Dùng bộ kiểm thử Angular với Vitest 4 và jsdom 27, cố định bản thực tế trong package-lock.json. Dùng CLI cục bộ và npm ci khi đã có tệp khóa. Dùng @playwright/test 1.66.1 cục bộ để kiểm tra E2E qua kênh msedge hoặc chrome đã cài, không tải trình duyệt. Giữ tệp khóa NuGet và npm. Các phiên bản là đầu vào thiết kế, cần kiểm tra restore và build trước G4.
- Phiên này chỉ trực tuyến. Không lưu thông tin xác thực trong trình duyệt lâu dài hoặc IndexedDB. Không cache phản hồi tài khoản hay chi nhánh. Khi phát triển F12, tách hàng chờ IndexedDB theo tài khoản, kiểm tra lại quyền mỗi lần đồng bộ và không cho thao tác quản trị ngoại tuyến theo [quy tắc đồng bộ](10_OFFLINE_PWA_SYNC.md).

## 2. Dữ liệu và bảo mật

**ELMS-002, 003, 010 · AC-M1-03, 06, 07, 09, 10, 11.** Dùng Identity quản lý mật khẩu, trạng thái tài khoản và khóa tạm 5 phút sau 5 lần sai liên tiếp. Giới hạn đăng nhập theo địa chỉ nguồn, đề xuất 30 yêu cầu mỗi phút, không xếp hàng. Sai mật khẩu, khóa, chưa tồn tại hoặc nghỉ việc đều nhận cùng thông báo 401. Tắt ghi nội dung yêu cầu, phản hồi, mã xác thực và dữ liệu nhạy cảm. Không đưa bí mật vào mã, ảnh hoặc lệnh lưu bằng chứng.

| Quan hệ logic | Ràng buộc |
|---|---|
| users → user_roles ← roles → role_permissions | Khóa ghép duy nhất trên mỗi cặp. Quyền branch.read chỉ dùng cho đọc. Tài khoản có trạng thái đang làm việc. Có thể dùng bảng và claim chuẩn của Identity. |
| user_roles → phạm vi cấp → branches | Phạm vi Global hoặc Branch gắn đúng quyền theo vai trò. Gán chi nhánh theo quan hệ người dùng và vai trò, không lấy phạm vi từ vai trò thiếu quyền. Mã chi nhánh chuẩn hóa duy nhất, tên bắt buộc, ID ổn định. |
| users → sessions | Định danh phiên ngẫu nhiên duy nhất, khóa ngoại người dùng, hạn và thời điểm thu hồi UTC. JWT chỉ mang định danh cần thiết, không lưu chuỗi JWT trong DB. |
| audit_logs | Chỉ ghi thêm hành động, kết quả, UTC, mã đối chiếu, ID người và tài nguyên khi xác định được. Ghi đăng nhập đúng hoặc sai, đăng xuất, từ chối truy cập kể cả 401, 403 và 404 do lọc quyền. Không ghi tên nhập sai, mật khẩu hoặc header. |

JWT 15 phút, không cấp refresh token. Kiểm tra thuật toán đã cấu hình, chữ ký, issuer, audience, hạn, liên kết phiên với người dùng, trạng thái phiên, khóa và trạng thái làm việc trước mỗi truy vấn. Tính lại quyền từ DB ngay khi truy vấn. Ghi phiên hoặc thu hồi phiên cùng nhật ký trong một giao dịch ngắn. Không xác nhận đăng xuất thành công nếu máy chủ chưa thu hồi. Trình duyệt chỉ giữ token trong RAM, xóa dữ liệu khi đăng xuất hoặc nhận 401, chặn quay lại chi tiết qua lịch sử, tải lại trang yêu cầu đăng nhập. Lỗi mạng khi đăng xuất phải báo rõ và cho thử lại.

### Dữ liệu thử và ma trận sáu trường hợp

Chỉ khởi tạo khi Development hoặc Demo và **ELMS_SEED_DEMO=true**. **ELMS_DB_PATH** là đường dẫn SQLite cục bộ riêng từng lượt thử. **ELMS_JWT_KEY** lấy từ biến môi trường, Base64 của ít nhất 32 byte ngẫu nhiên, dùng cùng khóa khi thử khởi động lại. **ELMS_DEMO_PASSWORD** là mật khẩu thử được tạo ngoài mã theo chính sách Identity. Không có khóa hoặc mật khẩu mặc định. Thiếu cấu hình bắt buộc thì báo tên biến bị thiếu, không in giá trị. Dữ liệu thử gồm mã DEMO-A và DEMO-B. Tạo bổ sung theo mã hoặc tên đăng nhập duy nhất. Chạy lại giữ quyền đã thu hồi, trạng thái khóa và lịch sử. Production không tạo tài khoản demo.

| Dữ liệu thử | Danh sách | Chi tiết A | Chi tiết B |
|---|---|---|---|
| Không có phiên hợp lệ | 401 | 401 | 401 |
| demo.global có quyền toàn cục | A, B | 200 | 200 |
| demo.a có quyền tại A | A | 200 | 404 |
| demo.ab có hai quyền cấp riêng | A, B mỗi dòng một lần | 200 | 200 |
| demo.empty có quyền với tập chi nhánh rỗng | 200 và rỗng | 404 | 404 |
| demo.assigned và demo.customer thiếu quyền đọc chi nhánh | 403 | 403 | 403 |

Dùng thêm demo.locked và demo.inactive để kiểm tra từ chối ngay khi đăng nhập. Với phạm vi Branch rỗng, không tự nâng lên Global. Không cho phép sửa chi nhánh. Máy chủ lấy hợp các chi nhánh được cấp qua đúng quyền rồi lọc trước tìm kiếm, đếm, sắp xếp và phân trang.

## 3. API và UI theo AC-M1-07–11

Đường dẫn tương đối dưới **/api/v1**. JSON camelCase, giờ UTC ISO-8601. Lỗi dùng Problem Details có traceId, không trả chi tiết nội bộ. Phản hồi nhạy cảm dùng Cache-Control no-store. Kiểm tra tham số đầu vào phía máy chủ.

| Thao tác | Dữ liệu, kết quả và ngoại lệ |
|---|---|
| POST /auth/login | userName và password bắt buộc, trống trả 400. Đúng trả 200 gồm accessToken, expiresAtUtc. Sai trả 401, vượt giới hạn trả 429. |
| GET /users/me | 200 gồm id, userName, roles, permissions, scope, branchIds. Mảng quyền và chi nhánh phản ánh quyền đọc hiện tại. API không tin lại danh sách do trình duyệt gửi. |
| GET /branches | page từ 1, pageSize từ 1 đến 100, mặc định 1 và 20. search tìm theo mã hoặc tên, code lọc đúng mã, sort nhận code, -code, name, -name, mặc định code, khóa phụ id. Giá trị sai trả 400. Trả 200 gồm items, page, pageSize, totalCount, totalPages. Mỗi dòng có id, code, name. Không có kết quả trả mảng rỗng, tổng bằng 0. |
| GET /branches/{id} | 200 gồm id, code, name. Không tìm thấy hoặc ngoài phạm vi trả cùng 404. Thiếu quyền hành động trả 403. |
| POST /auth/logout | Thu hồi đúng phiên đang dùng, thành công trả 204. Phiên cũ bị từ chối với 401 trên mọi API bảo vệ. |

Angular hiển thị đăng nhập, danh sách, bộ tìm kiếm và lọc, sắp xếp, phân trang, chọn dòng xem chi tiết và đăng xuất. Hiển thị riêng trạng thái chờ, rỗng, mất mạng kèm thử lại, không có quyền, không tìm thấy và hết phiên. Không hiển thị dữ liệu cũ khi chuyển tài khoản hoặc yêu cầu bị từ chối. Thử cả vào thẳng URL chi tiết.

## 4. Migration và kiểm chứng ELMS-006

AC-M1-06 và 12. Dùng migration EF Core trên DB trống, không dùng EnsureCreated thay migration. Một tiến trình API ghi một tệp SQLite trên đĩa cục bộ bền vững, WAL, khóa ngoại bật, timeout hữu hạn. Giữ giao dịch ngắn, đánh chỉ mục khóa ngoại, mã và định danh phiên. Theo dõi SQLite busy, lỗi xác thực và mã đối chiếu. Chạy migration lần hai, khởi động lại cùng DB, kiểm tra ID, phiên đã thu hồi và nhật ký vẫn đúng. Chưa có bản trước để kiểm thử nâng cấp. Khi có, sao lưu nhất quán bằng SQLite backup, kiểm thử trên bản sao trước nâng cấp. Nếu lỗi thì dừng ghi, giữ nguyên bản lỗi và khôi phục bản sao sang đường dẫn riêng, đối soát trước khi chuyển lại. Không xóa lịch sử hay migration.

Kiểm thử đơn vị quy tắc hợp phạm vi và tham số. Tích hợp API qua WebApplicationFactory với tệp SQLite riêng, thử sáu dòng trên, tìm B bằng quyền A, thu hồi quyền khi phiên còn hạn, khóa, hết hạn, gửi lại phiên đã thoát, kiểm tra nhật ký không chứa bí mật. Kiểm thử UI bộ lọc, thông báo, trạng thái rỗng và lỗi. QA chạy luồng thật hai chi nhánh, E2E-10 từng phần và đối chứng sai có chủ ý trên dữ liệu thử, lưu cả kết quả phát hiện lỗi và lần chạy đúng. QC đối chiếu AC với bằng chứng. Security đánh giá độc lập. Chưa xét các mốc kiểm thử.

## 5. ADR-M1-004 · Thang dự kiến trước bàn giao

**DEC-002, AC-M1-04, UC-F05-04 và UC-F06-05.** Chọn bảng planned_assets riêng để loại thang chưa bàn giao khỏi báo cáo vận hành, thay vì dùng chung trạng thái nháp. Mỗi vị trí thang có ID bất biến, khóa duy nhất theo dự án và mã vị trí khi đã có dự án, tham chiếu Site, ProductModel và dòng hợp đồng từ lúc lập phạm vi. Phạm vi dự kiến gắn từng ID qua bảng nối, không suy từ toàn địa điểm. Một vị trí chỉ liên kết tối đa một elevator_asset chính thức, ràng buộc duy nhất cả hai chiều. Thang tiếp nhận từ bên ngoài có thể không có liên kết dự kiến hoặc dự án nội bộ.

POST /installation-orders/{id}/handover xác minh quyền, phạm vi, phiên bản, tài liệu và lỗi cản trở theo BR-038. Ngoại lệ cần đúng quyền, lý do và nhật ký. Trong giao dịch ngắn, ghi biên bản, tạo và kích hoạt đúng thang, nối phạm vi đã chọn tới contract_assets và service_agreement_assets, đăng ký bảo hành đủ điều kiện, ghi lịch sử. Thử lại cùng khóa và nội dung trả kết quả cũ, đổi nội dung với cùng khóa trả 409. Khóa duy nhất chống hai yêu cầu đồng thời tạo trùng. Nếu lỗi thì hoàn tác toàn bộ. Chặn dịch vụ, bảo hành chính thức và bảo trì trước bàn giao. Kiểm tra E2E-01–03 với A/B được chọn, C cùng nơi vẫn ngoài phạm vi. Migration thêm bảng nối tùy chọn, giữ ID thật cũ, không suy ngược vị trí giả.

## 6. ADR-M1-005 · Bình quân di động

**DEC-003, AC-M1-05, UC-F10-05, UC-F11-02, UC-F15-07–08.** Chọn một phương pháp theo từng cặp vật tư và kho, tính trên đơn vị cơ sở và cùng đồng tiền định giá theo thứ tự ghi sổ. Giá chuẩn sẽ cần quản lý phiên bản và chênh lệch riêng. Theo [quy tắc kho](17_INVENTORY_AND_COST_MODEL.md), sổ chỉ ghi thêm, bút toán đảo tham chiếu gốc, có khóa chống lặp theo dòng nguồn và loại thao tác. Kiểm tra lượng, quyền và ghi sổ cùng giao dịch.

- Tính bằng decimal. Số lượng và đơn giá tối đa 6 chữ số lẻ, giá trị sổ 2 chữ số lẻ, làm tròn về số chẵn gần nhất khi đúng giữa hai mức. Lưu số nguyên theo hệ số tương ứng trong SQLite, chặn tràn và sai độ chính xác đầu vào. Tồn lượng Q và giá trị V được đối soát từ sổ. Khi nhập q giá p, cộng giá trị làm tròn của q × p vào V và q vào Q. Nếu Q dương, đơn giá bình quân bằng V / Q làm tròn 6 chữ số. Không dùng số thực nhị phân.
- Xuất q theo giá bình quân tại thời điểm ghi, lưu giá và thành tiền bất biến. Dòng xuất hết nhận toàn bộ V còn lại để không treo sai số. Tồn bằng 0 có V bằng 0 và không chia cho 0. Trả theo giá xuất gốc, lần hoàn cuối nhận phần giá trị chưa phân bổ của dòng gốc. Chuyển kho giữ nguyên giá trị hai vế. Giữ chỗ chỉ giảm khả dụng. Chi phí sử dụng thực gắn nguồn xuất và lượng dùng, không cộng lại khi cấp hoặc giữ. Báo cáo chỉ lấy dòng thực tế đã duyệt.
- Chặn âm tồn hoặc khả dụng trừ khi có quyền ngoại lệ, lý do và nhật ký. Nếu chỉ âm khả dụng, vẫn định giá theo tồn thực. Nếu xuất vượt tồn, tách phần vượt theo giá bình quân hợp lệ cuối cùng, chặn nếu chưa có giá. Theo dõi phần âm theo từng dòng xuất. Khi nhập bù, tất toán hàng âm theo thứ tự phát sinh, ghi riêng chênh lệch giá thực với giá tạm bằng dòng điều chỉnh gắn nguồn xuất, không sửa giá cũ. Phần nhập dư hình thành tồn dương theo giá nhập. Ví dụ thiếu 2 giá 100 rồi nhận 3 giá 120, bù chênh lệch 40 và còn 1 giá trị 120. Đối soát khoản điều chỉnh với chi phí theo quy trình duyệt.
- Diễn tập E2E-06 từ tồn 0. Nhập 10 × 100 và 10 × 200 được 20 trị giá 3.000, đơn giá 150. Xuất 2 trị giá 300 còn 18 trị giá 2.700. Bộ thử bổ sung nhập 10 × 100 và 10 × 120, xuất 3 trị giá 330. Thử 3 đơn vị tổng giá trị 1, xuất từng chiếc cho các giá trị 0,33 rồi 0,34 và 0,33. Kiểm tra trả, đảo, chuyển kho, gửi trùng và quyền ngoại lệ. Các số này là kỳ vọng, chưa có kiểm thử kho chạy thực tế.
