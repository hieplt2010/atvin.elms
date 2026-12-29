# M1 · Thiết kế quản trị định danh, tổ chức và nhật ký

Bàn giao G2 ngày 28/12/2026 cho PM theo [yêu cầu quản trị](23_IAM_ADMIN_REQUIREMENTS.md), [yêu cầu đầu M1](21_M1_REQUIREMENTS.md), [thiết kế đầu M1](22_M1_DESIGN.md) và [kiểm soát truy cập](09_SECURITY_AND_ACCESS.md). Kiến trúc giữ nguyên Angular, ASP.NET Core Identity, EF Core và SQLite. Phạm vi chỉ trực tuyến. Không thêm phụ thuộc, nhà cung cấp gửi tin hay tài khoản thật.

## 1. Thứ tự và ranh giới

| Lát cắt | Điều kiện trước khi triển khai | Phạm vi bàn giao |
|---|---|---|
| ELMS-010B.1 | Đăng nhập, xác thực từng phiên, nhật ký và đọc chi nhánh của lần đầu đã tích hợp | AC-010B-01 tự đổi mật khẩu. Không thay lược đồ. |
| ELMS-010C.1 | Nền tảng lần đầu ổn định và kiểm thử hồi quy phiên | AC-010C-01, AC-010C-02, AC-010C-03 và AC-010C-04 cho người dùng, vai trò, quyền, sửa tên chi nhánh thật. Liên kết nhân viên thực tế cần 010D.1. |
| ELMS-010B.2 | 010C.1 cấp quyền đúng hành động và kiểm tra tài khoản đích | AC-010B-03–04 khóa quản trị và đặt lại. Có thể làm AC-010B-02 khôi phục demo riêng sau 010B.1 khi có kênh thử cách ly. |
| ELMS-010D.1 và 010D.2 | 010C.1 có quyền và chi nhánh | AC-010D-01–02 tổ chức, hồ sơ, kỹ năng, phân đội. AC-010D-03–04 lịch và ngừng làm việc sau 010D.1. |
| ELMS-120A | Bổ sung trường sự kiện cùng 010C.1, lần lượt tích hợp nguồn khi có | AC-120A-01, AC-120A-02 và AC-120A-03 đọc nhật ký. Chỉ nghiệm thu nguồn đã phát sinh thật. |

Đối chiếu mã hiện có tại [Organization.cs](../src/server/ELMS.Api/Domain/Organization.cs), [ElmsDb.cs](../src/server/ELMS.Api/Infrastructure/ElmsDb.cs), [Database.cs](../src/server/ELMS.Api/Infrastructure/Database.cs) và [Branches.cs](../src/server/ELMS.Api/Application/Branches.cs). Vai trò đang giữ Scope, Assignments có khóa (UserId,RoleId,BranchId), Access.Resolve tính riêng branch.read. AuditEntry có TraceId, UserId dạng chuỗi và ResourceId dạng Guid tùy chọn. Identity dùng ID chuỗi nên không ép mọi mã người dùng thành Guid. Tại thời điểm khảo sát 15:06 +07, Program.cs còn đang xây dựng. Hồ sơ này chưa xác nhận khả năng chạy của lần đầu.

### AC-IAM-01 và AC-IAM-02 · Hợp đồng chung

- Tiền tố /api/v1. Các tài nguyên danh sách hỗ trợ GET tập hợp và GET /{id}. Dùng page từ 1, pageSize mặc định 20 và tối đa 100, search tối đa 256 ký tự, sort theo danh sách trường cho phép, dấu trừ để đảo chiều, khóa phụ id. Áp dụng phạm vi rồi bộ lọc, đếm, sắp xếp và phân trang. Giữ cấu trúc items, page, pageSize, totalCount, totalPages. Phản hồi riêng tư dùng no-store.
- Trả 201 khi tạo kèm vị trí và bản ghi an toàn, 200 khi đọc hoặc sửa trả bản ghi, 204 khi lệnh hoàn tất không có nội dung. Problem Details có traceId và mã lỗi công khai. Sai dữ liệu trả 400, phiên không hợp lệ 401, thiếu hành động 403, không tồn tại hoặc ngoài phạm vi 404, bản cũ hoặc trùng mã 409, quá giới hạn 429. Không đưa giá trị nhạy cảm bị từ chối vào lỗi.
- Dùng version bất biến trong mỗi lần đọc, đổi sau mỗi lần ghi. Kiểm tra version và quyền lại trong giao dịch. Với Identity, dùng ConcurrencyStamp nội bộ, không trả SecurityStamp. Với tài nguyên mới dùng GUID làm phiên bản. Kiểm tra cả bản gốc lẫn đích khi chuyển liên kết. Mỗi lệnh gọi lớp Application, giao dịch SQLite ngắn trên cùng ElmsDb bao gồm mọi lần SaveChanges của Identity, thay đổi phiên và ghi nhật ký. Nếu lỗi, hoàn tác và ghi sự kiện từ chối bằng ngữ cảnh sạch để tránh lưu nhầm thay đổi. Không ghi thân yêu cầu, vòng lặp retry tự động với lệnh thay đổi mật khẩu hay trường ngoài danh sách cho phép.
- Angular làm mới quyền khi mở màn hình, xóa dữ liệu cũ khi đổi phiên hoặc mất quyền, bỏ kết quả bất đồng bộ thuộc phiên trước. Từng danh sách có bộ lọc, chi tiết, trạng thái đang tải, trống và lỗi kèm thử lại. Khi 409, cho tải lại bản mới. Không gửi version hoặc dữ liệu do trình duyệt chọn làm căn cứ cấp quyền.

## 2. ELMS-010B.1 · Tự đổi mật khẩu trước

**AC-010B-01, UC-F01-01.** Màn hình /account/change-password dành cho mọi tài khoản có phiên hợp lệ, kể cả khi không có branch.read. Ba ô bắt buộc có kiểu password, dùng current-password và new-password đúng mục đích điền tự động. Không cắt khoảng trắng. Không giữ giá trị sau khi rời trang, không ghi ra log hoặc bộ nhớ bền. Khóa nút khi đang gửi.

**POST /auth/change-password** nhận duy nhất currentPassword, newPassword, confirmPassword là chuỗi bắt buộc. Người dùng lấy từ phiên đã xác thực, không nhận ID đích. Kiểm tra xác nhận trùng chính xác, mật khẩu mới khác mật khẩu hiện tại và đạt chính sách Identity đang dùng. Sai thông tin trả 400, báo quy tắc chưa đạt nhưng không phản chiếu nội dung. Giới hạn 5 lần thử mỗi 5 phút theo tài khoản, quá ngưỡng trả 429. Không làm thay đổi quy tắc khóa đăng nhập của lần đầu.

1. Đọc lại người dùng và phiên đang hoạt động, kiểm tra Working, khóa và phiên bản. Gọi UserManager.ChangePasswordAsync. Dùng ConcurrencyStamp để ngăn hai yêu cầu cùng đổi thành công. Không tự ghi PasswordHash.
2. Sau thành công, cập nhật RevokedAtUtc cho **tất cả** Sessions chưa thu hồi của người đó, kể cả phiên hiện tại. Identity đổi SecurityStamp. Khi có khôi phục demo thì vô hiệu yêu cầu cũ cùng giao dịch. Ghi action auth.password.changed và kết quả, không ghi các giá trị trước hoặc sau.
3. Ngăn đăng nhập đồng thời bằng mật khẩu cũ tạo phiên muộn. Kiểm tra lại dấu bảo mật của tài khoản trong giao dịch cấp phiên sau bước kiểm tra mật khẩu. Nếu thay đổi thì từ chối cấp. Chỉ trả 204 sau commit. Angular xóa phiên và dữ liệu, chuyển đến đăng nhập, không tự đăng nhập lại. Lỗi mạng không rõ kết quả thì yêu cầu đăng nhập lại, tránh gửi lệnh lặp.

**Hợp đồng phản hồi.** Mỗi trường tối đa 1.024 đơn vị UTF-16, thân yêu cầu tối đa 16 KiB. Mọi lỗi là Problem Details có code và traceId.

| Trạng thái | code | Khi nào |
|---|---|---|
| 204 | — | Đã đổi, đã thu hồi mọi phiên của tài khoản |
| 400 | password_required | Thiếu, trống hoặc chỉ có khoảng trắng |
| 400 | password_too_long | Một trường vượt 1.024 đơn vị |
| 400 | password_mismatch | Xác nhận không trùng mật khẩu mới |
| 400 | password_unchanged | Mật khẩu mới trùng mật khẩu hiện tại |
| 400 | password_invalid | Sai mật khẩu hiện tại |
| 400 | password_policy | Chưa đạt chính sách Identity |
| 400 | invalid_request | JSON sai, trường hoặc tham số ngoài danh sách |
| 401 | session_invalid | Không có phiên hợp lệ |
| 409 | password_conflict | Tài khoản bị thay đổi đồng thời, mật khẩu không đổi bởi yêu cầu này |
| 413, 415 | invalid_request | Thân quá lớn hoặc sai Content-Type |
| 429 | too_many_attempts | Quá 5 lần trong 5 phút, tính chung mọi phiên của tài khoản |
| 500 | server_error | Lỗi máy chủ, giao dịch đã hoàn tác |

Nhật ký dùng action auth.password.changed khi thành công và auth.password.denied khi bị từ chối, kèm trạng thái và traceId. Phải ghi từ chối cả khi trình duyệt ngắt kết nối sớm.

**TC-010B-01** dùng hai phiên song song, xác minh cả hai bị 401, mật khẩu cũ thất bại, mật khẩu mới đăng nhập được sau khởi động lại. Thử sai mật khẩu hiện tại, mật khẩu yếu, trùng cũ, xác nhận lệch, khoảng trắng, 401, 429, hai lệnh đồng thời, đăng nhập cạnh tranh và lỗi ghi nhật ký. Khi bị từ chối không đổi mật khẩu hoặc thu hồi phiên ngoài quy tắc. Kiểm tra giao diện, API, SQLite và nhật ký. Không cần migration cho lát này.

## 3. ELMS-010C.1 · Quyền theo lần cấp

**AC-010C-01, AC-010C-02, AC-010C-03 và AC-010C-04, UC-F01-02 và UC-F01-04.** Màn hình /admin/users, /admin/roles, /admin/roles/{id}/permissions và /admin/users/{id}/roles. Chọn vai trò và phạm vi rõ ràng, xem trước quyền bị thêm và bỏ theo từng chi nhánh. Chi nhánh có biểu mẫu sửa tên độc lập quyền đọc. Người chỉ có quyền sửa có thể gửi lệnh đích đã biết và nhận 204, không được dùng lệnh này để đọc hồ sơ.

| API | Trường và giới hạn | Quyền |
|---|---|---|
| GET /users, /users/{id} | Tìm userName, lọc branchId và working, trả id, userName, working, adminLocked khi có, managementBranchId, employeeId khi có, version | user.read |
| POST /users | userName 1–128 ký tự sau chuẩn hóa Identity, managementBranchId, initialPassword, confirmPassword. Chưa cấp vai trò. | user.create |
| PUT /users/{id} | employeeId tùy chọn và version, chỉ nhận liên kết hồ sơ khi có 010D.1. Không cho sửa trạng thái, phạm vi hay tên đăng nhập ở đây. | user.update |
| GET /roles, /roles/{id} và POST /roles | Lọc mã và tên. Khi tạo, code 1–64 ký tự chữ Latin, số, dấu chấm, gạch dưới hoặc gạch nối, displayName 1–150 ký tự. Vai trò mới chưa có quyền. | role.read hoặc role.create theo thao tác |
| PUT /roles/{id} | displayName, version. Giữ mã bất biến. | role.update |
| GET /permissions và GET /roles/{id}/permissions | Danh mục module, action, key do máy chủ định nghĩa. Chi tiết trả permissionKeys và version. | permission.read |
| PUT /roles/{id}/permissions | permissionKeys là tập thay thế đầy đủ, version. Từ chối khóa lạ, trùng hoặc ảnh hưởng ngoài quyền. | permission.update |
| GET và PUT /users/{id}/roles | Đọc hoặc thay thế tập grants gồm roleId, scope và branchIds, version của tập. Không nhận trùng roleId. Mọi vai trò bị gỡ cũng phải nằm trong thẩm quyền. | grant.read hoặc grant.update |
| POST /branches/{id}/rename | name 1–150 ký tự sau bỏ khoảng trắng hai đầu, version. Trả 204. Bổ sung version cho chi tiết chi nhánh có quyền đọc. | branch.update |

Người có quyền cập nhật mà không có quyền đọc lấy version qua GET /branches/{id}/edit-version chỉ trả version, yêu cầu branch.update trên đích. Không trả mã hoặc tên. Tài khoản thử tạo bằng mật khẩu riêng do quản trị viên nhập và xác nhận theo Identity, không dùng mật khẩu cố định hay trả lại trong API. Chỉ dùng dữ liệu demo giả lập, không thiết lập quy trình trao mật khẩu thật. Tài khoản chưa liên kết nhân viên có thể dùng ngay nếu đang làm việc và đủ điều kiện, chưa mặc nhiên có quyền.

### Dữ liệu và chống tự nâng quyền

- Bổ sung AspNetUsers.ManagementBranchId có thể rỗng, chỉ quản trị toàn cục được thao tác tài khoản chưa xác định chi nhánh quản lý. Không lấy phạm vi quản trị mục tiêu từ quyền đọc chi nhánh của mục tiêu. Chi nhánh quản lý phải có thật và thuộc phạm vi hành động của người tạo. Tài khoản điều hành toàn cục chỉ được quản trị toàn cục xử lý. Bổ sung AspNetRoles.DisplayName từ tên hiện tại và Branches.Version. Duy trì mã chuẩn hóa duy nhất của Identity.
- Thêm MembershipScopes(UserId,RoleId,Scope) có khóa chính và khóa ngoại ghép tới AspNetUserRoles. Chép Role.Scope hiện có vào từng lần cấp, giữ Assignments nguyên trạng. Sau chuyển đổi chỉ đọc phạm vi từ lần cấp. Bản ghi thiếu hoặc sai phạm vi mặc định từ chối. Cập nhật cả seeder cho DB mới. Giữ cột cũ trong đợt chuyển đổi. Claim permission vẫn duy nhất theo RoleId, ClaimType, ClaimValue. Thay đổi quyền phải đổi version của vai trò hoặc tập cấp tương ứng.
- Branch nhận tập ID duy nhất có kiểm tra tồn tại, tập rỗng không có dữ liệu. Global chỉ cấp bởi chủ thể có quyền toàn cục tương ứng. Assigned và Customer không nhận branchIds, chỉ sử dụng phân công hoặc grant nguồn theo tài nguyên khi có F09 và F13. Chưa có nguồn thì không cấp dữ liệu. Không suy quyền danh bạ từ hai phạm vi này. GET /users/me giữ nghĩa scope và branchIds theo branch.read để tương thích, bổ sung phạm vi theo từng hành động nếu UI cần.
- Trên máy chủ giải quyết riêng từng khóa quyền. Chỉ hợp phạm vi của vai trò có đúng hành động. Tách quyền giao quyền khỏi quyền thực thi. Ngoài grant.update hoặc permission.update, yêu cầu người cấp có quyền ủy nhiệm rõ ràng cho khóa và phạm vi đích. Lưu giới hạn ủy nhiệm trong DelegablePermissions(RoleId,PermissionKey) khóa ghép duy nhất, áp dụng theo phạm vi của lần cấp vai trò quản trị. Không cho phép sửa giới hạn ủy nhiệm qua ma trận thông thường. Mặc định không có quyền ủy nhiệm. Chỉ khởi tạo vai trò quản trị thử riêng qua seeder demo được bật tường minh, không cấp thêm quyền cho tám tài khoản hồi quy.
- Chặn tự gán, đổi quyền vai trò của chính mình, sửa giới hạn ủy nhiệm và sửa vai trò dùng chung nếu không quản trị được mọi người, hành động và phạm vi chịu ảnh hưởng. Vai trò dùng chung chưa giới hạn phạm vi do quản trị toàn cục kiểm soát. Kiểm tra cả quyền cũ, quyền mới và người nhận có năng lực quản trị cao hơn trước khi đổi liên kết, khóa hoặc đặt lại. Từ chối toàn thao tác nếu một phần vượt quyền. Không có màn hình tự cấp quyền khởi tạo.
- **TC-010C-01–04** kiểm tra tạo và trùng tên chuẩn hóa, cấp đọc A và sửa B, sửa A bị chặn, thêm đọc B, thu hồi đọc B ngay trên phiên cũ rồi gỡ vai trò đọc cuối. Chạy đủ sáu dòng tài liệu 22, thử vai trò dùng chung, tự cấp, thay ID và dữ liệu thiếu phạm vi. Đối chiếu từng thay đổi với audit theo ID vai trò, người nhận, permissionKey, phạm vi và kết quả. Ca F02, F09, F13 giữ chưa xác minh đến khi có nguồn thực.

## 4. ELMS-010B.2 · Khôi phục thử và quản trị khóa

| AC và giao diện | Hợp đồng API | Điều kiện |
|---|---|---|
| AC-010B-02 · /forgot-password | POST /auth/forgot-password nhận userName 1–128 ký tự, trả 202 với cùng thông báo cho tên tồn tại, không tồn tại, khóa và nghỉ việc | Chỉ Development hoặc Demo, bật riêng bộ tiếp nhận mô phỏng. Giới hạn theo IP và định danh chuẩn hóa kể cả khi không có tài khoản. |
| AC-010B-02 · /reset-password | POST /auth/reset-password nhận userName, proof, newPassword, confirmPassword. Đúng trả 204, bằng chứng không hợp lệ trả cùng 400 | Chỉ tài khoản gắn bằng chứng. Không đưa proof vào URL, nội dung lỗi hay nhật ký. |
| AC-010B-03 · Chi tiết tài khoản | POST /users/{id}/lock hoặc /unlock với version, reason 1–300 ký tự. Trả 204 | Tương ứng user.lock hoặc user.unlock đúng phạm vi. Xác nhận rõ người đích trước lệnh. |
| AC-010B-04 · Đặt lại từ hồ sơ | POST /users/{id}/reset-password nhận version, actorPassword, newPassword, confirmPassword. Trả 204 | user.reset-password và xác minh lại mật khẩu quản trị viên. Không yêu cầu mật khẩu cũ của đích. Cấm đặt lại cho bản thân bằng đường quản trị. |

**Kênh thử cách ly.** Dùng bộ tiếp nhận riêng trong tiến trình thử, chỉ test fixture được cấp truy cập trực tiếp. Khi trình diễn thủ công, dùng công cụ nhận cục bộ qua named pipe giới hạn tài khoản hệ điều hành chạy demo, chỉ trên cùng máy, chạy riêng khỏi giao diện khách. Chỉ hỗ trợ tài khoản giả lập của bộ dữ liệu demo. Không ghi tệp thường, log, outbox tra cứu chung hoặc trả bằng chứng từ API công khai. Không kết nối email hoặc SMS. Nếu không có bộ tiếp nhận cách ly, không bật hai endpoint mô phỏng. Production không đăng ký tuyến hoặc bộ tiếp nhận này.

Dùng token đặt lại của Identity có mục đích riêng và thời hạn 10 phút. Bổ sung RecoveryRequests(Id,UserId,Purpose,IssuedAtUtc,ExpiresAtUtc,ConsumedAtUtc,CancelledAtUtc,Attempts,Version) gắn ID yêu cầu vào bằng chứng được bảo vệ bằng ASP.NET Core Data Protection. Không lưu token rõ. Chỉ có một yêu cầu còn hiệu lực cho mỗi người và mục đích, yêu cầu mới vô hiệu yêu cầu cũ. Chặn quá 3 lần yêu cầu mỗi tên trong 15 phút và 20 lần mỗi IP cùng kỳ, áp dụng trước tra cứu. Giới hạn xác minh 5 lần mỗi yêu cầu và 20 lần mỗi IP trong 15 phút. Khi vượt hạn trả 429. Lỗi xác minh không tiết lộ nguyên nhân nội bộ. Tiêu thụ bằng cập nhật có điều kiện đúng phiên bản, còn hạn, chưa dùng trong cùng giao dịch với UserManager.ResetPasswordAsync, thu hồi tất cả phiên và nhật ký. Một trong hai yêu cầu cạnh tranh được commit. Cấp bằng chứng và nhận lại qua kênh mô phỏng bên ngoài giao dịch DB.

**Khóa độc lập.** Thêm AspNetUsers.AdminLocked mặc định false. Với tài khoản thử demo.locked đã dùng LockoutEnd vô hạn, chuyển đúng cờ khóa quản trị và giải phóng giá trị vô hạn trong một migration có kiểm tra nguồn. Không tự diễn giải tài khoản khác có hạn bất thường. Giữ nguyên khóa tạm hữu hạn. Mỗi lần xác thực kiểm tra đồng thời Working, AdminLocked, LockoutEnd, phiên và nhân viên liên kết. Khóa quản trị thu hồi toàn bộ phiên và bằng chứng khôi phục. Mở khóa chỉ bỏ AdminLocked, không đổi Working, không hồi sinh phiên, không xóa khóa tạm. Đặt lại quản trị dùng Identity tạo và tiêu thụ token nội bộ trong cùng ca sử dụng, không trả ra bên ngoài. Giữ trạng thái khóa và nghỉ việc, thu hồi mọi phiên và yêu cầu khôi phục. Giới hạn thử xác thực lại như đổi mật khẩu.

**TC-010B-02–04** thử tên có và không có, sai tài khoản, dùng lại, hết hạn và gửi đồng thời, giới hạn thử và tuyến vắng trên Production. Kiểm tra khóa tạm năm lần sai trong chính sách tài liệu 22, khóa quản trị vẫn có tác dụng qua mốc 5 phút. Thử đặt lại khi khóa, mở khóa người nghỉ việc, tài khoản chỉ đọc và tài khoản quản trị ngoài phạm vi. Soát DB, nhật ký, mạng và ảnh đã lọc. Không đưa bằng chứng khôi phục vào báo cáo.

## 5. ELMS-010D · Tổ chức và lịch

Các màn hình /admin/organization, /admin/employees và /admin/schedule có danh sách và chi tiết. Mỗi tài nguyên tổ chức dưới đây dùng GET danh sách, GET /{id}, POST tạo, PUT /{id} cập nhật kèm version trừ lệnh riêng được nêu. Quyền là tiền tố trong bảng ghép .read, .create hoặc .update đúng thao tác. Lọc theo branchId, departmentId, teamId và employeeId nếu áp dụng. Mã chuẩn hóa như mã vai trò, tên hiển thị bắt buộc 1–150 ký tự. ID là GUID, khóa ngoại có chỉ mục và không xóa dây chuyền lịch sử.

| AC, tài nguyên và quyền | Trường và quy tắc |
|---|---|
| AC-010D-01 · /branches, branch | code, name. POST chỉ cho branch.create toàn cục, đổi tên dùng lệnh riêng ở mục 3, không mở thêm PUT tổng quát cho chi nhánh. |
| AC-010D-01 · /departments, department và /teams, team | code, name, branchId bắt buộc, team có departmentId tùy chọn cùng chi nhánh. Mã duy nhất theo chi nhánh và loại. |
| AC-010D-01 · /employees, employee | code duy nhất, displayName, branchId, departmentId tùy chọn cùng nơi, working bắt buộc lúc tạo. Không đổi working qua PUT. Liên kết tài khoản qua PUT /users/{id} yêu cầu cả user.update và employee.update trong phạm vi. |
| AC-010D-02 · /employee-credentials, credential | employeeId, kind là Skill hoặc Certificate, name, issuedOn và expiresOn theo ngày nếu có. Ngày hết hạn từ ngày cấp trở đi. |
| AC-010D-02 · /team-assignments, team-assignment | employeeId, teamId cùng chi nhánh, startsAtUtc, endsAtUtc có thể rỗng. Đổi đội bằng POST /team-assignments/{id}/transfer với teamId mới, effectiveAtUtc, version. Đóng kỳ cũ và thêm kỳ mới nguyên tử. Không sửa đè quá khứ qua PUT. |
| AC-010D-03 · /shifts, shift và /absences, absence | employeeId, startsAtUtc, endsAtUtc bắt buộc, kết thúc sau bắt đầu. GET /schedule?from=&to=&teamId=&employeeId= theo schedule.read và phạm vi tài nguyên, chỉ trả giờ và trạng thái cần thiết. |
| AC-010D-04 · POST /employees/{id}/terminate, employee.terminate | version, reason 1–300 ký tự, thời điểm nghỉ việc phía máy chủ. Ghi lịch sử và ngừng truy cập của tài khoản liên kết trong cùng giao dịch. |

Bổ sung Departments, Teams, Employees, EmployeeCredentials, TeamAssignments, Shifts, Absences và EmploymentHistory. Liên kết một nhân viên với tối đa một tài khoản qua AspNetUsers.EmployeeId duy nhất khi khác null. Dùng khóa ngoại ghép theo chi nhánh hoặc kiểm tra giao dịch tương đương. Không dùng mã giấy tờ cá nhân. Không cấp quyền từ kỹ năng, chức danh, lịch hoặc liên kết tài khoản. Ngăn thay liên kết để kích hoạt lại tài khoản đã nghỉ việc. Lịch giữ mốc UTC, hiển thị Asia/Ho_Chi_Minh theo cấu hình, khoảng thời gian gồm đầu và loại cuối. Tính giờ sẵn sàng bằng hợp các ca trừ hợp các khoảng nghỉ giao nhau. Hiển thị ca chồng lấn để đối soát, không tự áp dụng chế tài. Nghỉ theo lịch không đổi Working.

**TC-010D-01–04** dựng A/B, phòng, đội, kỹ thuật viên. Thử trùng mã, liên kết chéo, sửa thiếu quyền, chứng chỉ ngược ngày, phân đội theo mốc, ca trống hoặc đảo, nghỉ một phần và hai ca giao nhau. Chuyển nghỉ việc khi còn phiên, xác minh 401 ngay yêu cầu kế và không đăng nhập lại kể cả sau mở khóa. Sau khởi động lại kiểm tra lịch, phân công và hồ sơ còn nguyên.

## 6. ELMS-120A · Tra cứu sự kiện

**AC-120A-01, AC-120A-02 và AC-120A-03, UC-F14-04.** /admin/audit hiển thị theo múi giờ doanh nghiệp kèm nhãn, bộ lọc và chi tiết. Chỉ GET /audit-logs và GET /audit-logs/{id} yêu cầu audit.read. Không đăng ký lệnh tạo, sửa, xóa hay đổi trạng thái. Dùng định danh sự kiện ổn định, trả id, occurredAtUtc, action, status, traceId, userId, resource, resourceKey, branchId, summary và changes đã lọc khi xem chi tiết. Nhận actorId, fromUtc, toUtc, action, status, resource, resourceKey, branchId, traceId. Từ ngày không sau đến ngày. Giao diện đổi ngày cuối thành mốc đầu ngày kế tiếp loại trừ. Mặc định sắp xếp occurredAtUtc giảm rồi id giảm, khi đổi hướng giữ khóa phụ. Giữ mốc ID tối đa snapshotId lấy từ tập có quyền ở trang đầu cho các trang sau, không cho bản ghi mới đẩy trùng dòng. Mỗi trang áp dụng lại phạm vi trước lọc và đếm.

Mở rộng AuditLogs bằng BranchId nullable, ResourceKey dạng chuỗi cho đích Identity, Summary và ChangesJson lọc từ danh sách trường nghiệp vụ được phép. Giữ nguyên ResourceId và TraceId cũ. Chỉ mục (BranchId,OccurredAtUtc,Id), (UserId,OccurredAtUtc), (Action,OccurredAtUtc). Không đưa tên đăng nhập sai, thông tin xác thực, mã khôi phục, nội dung tệp, lý do tự do chưa lọc hay PII vào bản ghi. Ghi vai trò, quyền, thay đổi phạm vi trước và sau bằng ID khi phù hợp. Account có chi nhánh quản lý xác định lấy từ DB, tài nguyên có chi nhánh lấy từ thực thể đã kiểm chứng tại thời điểm sự kiện. Giao dịch nhiều chi nhánh, sự kiện không xác định rõ nguồn, từ chối truy cập chéo và dữ liệu cũ thiếu phạm vi để BranchId rỗng, chỉ audit.read toàn cục được đọc. Không suy ngược theo chi nhánh hiện tại của người thực hiện. Không nhận BranchId của client để gắn sự kiện. Không đặt thêm thời hạn lưu trữ.

**TC-120A-01–03** kiểm tra giờ trùng và chèn thêm giữa hai trang. Đối chiếu đăng nhập đúng, sai, đăng xuất, từ chối, khóa, đặt lại, quyền, phân công với nguồn. Lọc và mở chi tiết A, thử đọc B, sự kiện không rõ và sự kiện cũ. Thử sửa, xóa và kiểm tra không có đường ghi. Đối soát hợp đồng, chi phí, kho, lệnh dịch vụ và dữ liệu nhạy cảm khi từng nguồn có mặt.

## 7. Migration, hoàn tác và bằng chứng

1. Một Dev sở hữu migration nối tiếp sau InitialIdentity. Đầu tiên bổ sung trường và bảng cần cho 010C.1 và 120A, sao chép phạm vi và kiểm tra số cặp người dùng, vai trò, chi nhánh, đối chiếu sáu dòng tài liệu 22 trước khi bật lệnh cấp quyền. Sau đó thêm khóa và khôi phục theo 010B.2, tổ chức theo 010D. Không xóa lịch sử hoặc thay migration cũ. Seeder chỉ tạo dữ liệu thiếu, không khôi phục quyền đã thu hồi.
2. Thử DB rỗng và bản sao trước từng bước, chạy lại migration và khởi động lại. Một API ghi SQLite cục bộ, WAL, khóa ngoại, giao dịch ngắn. Đối chiếu số dòng, khóa, quyền, trạng thái phiên, ngày hiệu lực, tính duy nhất và khả năng từ chối mặc định. Không chạy song song migration với tiến trình đang ghi. Không hạ mã nguồn về bản chỉ đọc Role.Scope khi quyền theo lần cấp đã thay đổi.
3. Trước nâng cấp, tạm dừng ghi và tạo bản sao nhất quán SQLite kèm cấu hình và tệp liên quan. Khi lỗi, giữ bản lỗi, khôi phục bản tương thích vào vị trí riêng, đối chiếu dữ liệu và thu hồi các phiên, bằng chứng có thể được phục hồi ngoài ý muốn trước khi cho truy cập. Nếu có ghi mới sau mốc sao lưu, dừng để đối soát bảo toàn lịch sử và ưu tiên migration sửa tiếp. Không chạy Down làm mất dữ liệu.
4. AC-IAM-01 và AC-IAM-02 áp dụng cho mọi dòng. Tự động hóa TC-IAM-01–02 về lọc trước đếm, đổi người dùng, lỗi mạng, gửi phiên bản cũ và lỗi ghi audit. QA chạy các TC trên theo AC tương ứng bằng API và giao diện, đối chiếu SQLite trước sau, hồi quy E2E-10. QC kiểm tra liên kết UC → AC → UI → API → DB → quyền → TC → bằng chứng. Security kiểm tra độc lập xác thực, tự nâng quyền, quyền chéo, dữ liệu nhạy cảm và kênh thử cách ly. Ghi giờ, lệnh, mã thoát và kết quả đã lọc. Đây là thiết kế, chưa có kết quả kiểm thử sản phẩm.
