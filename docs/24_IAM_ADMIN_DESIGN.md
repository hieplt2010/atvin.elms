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

**AC-010C-01, AC-010C-02, AC-010C-03 và AC-010C-04, UC-F01-02 và UC-F01-04.** Chi tiết chốt để triển khai ở mục 3A. Màn hình /admin/users, /admin/roles, /admin/roles/{id}/permissions và /admin/users/{id}/roles. Chọn vai trò và phạm vi rõ ràng, xem trước quyền bị thêm và bỏ theo từng chi nhánh. Chi nhánh có biểu mẫu sửa tên độc lập quyền đọc. Người chỉ có quyền sửa có thể gửi lệnh đích đã biết và nhận 204, không được dùng lệnh này để đọc hồ sơ.

| API | Trường và giới hạn | Quyền |
|---|---|---|
| GET /users, /users/{id} | Tìm userName, lọc branchId và working, trả id, userName, working, managementBranchId. adminLocked thêm ở 010B.2, employeeId ở 010D.1. | user.read |
| POST /users | userName 1–128 ký tự sau chuẩn hóa Identity, managementBranchId, initialPassword, confirmPassword. Chưa cấp vai trò. | user.create |
| PUT /users/{id} | **Hoãn tới 010D.1**, xem 3A.5. Khi có: employeeId tùy chọn và version. Không cho sửa trạng thái, phạm vi hay tên đăng nhập ở đây. | user.update |
| GET /roles, /roles/{id} và POST /roles | Lọc mã và tên. Khi tạo, code 1–64 ký tự chữ Latin, số, dấu chấm, gạch dưới hoặc gạch nối, displayName 1–150 ký tự. Vai trò mới chưa có quyền. | role.read hoặc role.create theo thao tác |
| PUT /roles/{id} | displayName, version. Giữ mã bất biến. | role.update |
| GET /permissions và GET /roles/{id}/permissions | Danh mục module, action, key do máy chủ định nghĩa. Chi tiết trả permissionKeys và version. | permission.read, riêng danh mục nhận thêm grant.read |
| PUT /roles/{id}/permissions | permissionKeys là tập thay thế đầy đủ, version. Từ chối khóa lạ, trùng hoặc ảnh hưởng ngoài quyền. | permission.update |
| GET và PUT /users/{id}/roles | Đọc hoặc thay thế tập grants gồm roleId, scope và branchIds, version của tập. Không nhận trùng roleId. Mọi vai trò bị gỡ cũng phải nằm trong thẩm quyền. | grant.read hoặc grant.update |
| POST /branches/{id}/rename | name 1–150 ký tự sau bỏ khoảng trắng hai đầu, version. Trả 204. Version lấy qua edit-version, không thêm vào chi tiết chi nhánh. | branch.update |

Người sửa tên chi nhánh, kể cả khi không có quyền đọc, lấy version qua GET /branches/{id}/edit-version chỉ trả version, yêu cầu branch.update trên đích. Không trả mã hoặc tên. Tài khoản thử tạo bằng mật khẩu riêng do quản trị viên nhập và xác nhận theo Identity, không dùng mật khẩu cố định hay trả lại trong API. Chỉ dùng dữ liệu demo giả lập, không thiết lập quy trình trao mật khẩu thật. Tài khoản chưa liên kết nhân viên có thể dùng ngay nếu đang làm việc và đủ điều kiện, chưa mặc nhiên có quyền.

### Dữ liệu và chống tự nâng quyền

- Bổ sung AspNetUsers.ManagementBranchId có thể rỗng, chỉ quản trị toàn cục được thao tác tài khoản chưa xác định chi nhánh quản lý. Không lấy phạm vi quản trị mục tiêu từ quyền đọc chi nhánh của mục tiêu. Chi nhánh quản lý phải có thật và thuộc phạm vi hành động của người tạo. Tài khoản điều hành toàn cục chỉ được quản trị toàn cục xử lý. Bổ sung AspNetRoles.DisplayName từ tên hiện tại và Branches.Version. Duy trì mã chuẩn hóa duy nhất của Identity.
- Thêm MembershipScopes(UserId,RoleId,Scope) có khóa chính và khóa ngoại ghép tới AspNetUserRoles. Chép Role.Scope hiện có vào từng lần cấp, giữ Assignments nguyên trạng. Sau chuyển đổi chỉ đọc phạm vi từ lần cấp. Bản ghi thiếu hoặc sai phạm vi mặc định từ chối. Cập nhật cả seeder cho DB mới. Giữ cột cũ trong đợt chuyển đổi. Claim permission vẫn duy nhất theo RoleId, ClaimType, ClaimValue. Thay đổi quyền phải đổi version của vai trò hoặc tập cấp tương ứng.
- Branch nhận tập ID duy nhất có kiểm tra tồn tại, tập rỗng không có dữ liệu. Global chỉ cấp bởi chủ thể có quyền toàn cục tương ứng. Assigned và Customer không nhận branchIds, chỉ sử dụng phân công hoặc grant nguồn theo tài nguyên khi có F09 và F13. Chưa có nguồn thì không cấp dữ liệu. Không suy quyền danh bạ từ hai phạm vi này. GET /users/me giữ nghĩa scope và branchIds theo branch.read để tương thích, bổ sung trường access theo từng hành động (3A.4).
- Trên máy chủ giải quyết riêng từng khóa quyền. Chỉ hợp phạm vi của vai trò có đúng hành động. Tách quyền giao quyền khỏi quyền thực thi. Ngoài grant.update hoặc permission.update, yêu cầu người cấp có quyền ủy nhiệm rõ ràng cho khóa và phạm vi đích. Lưu giới hạn ủy nhiệm trong DelegablePermissions(RoleId,PermissionKey) khóa ghép duy nhất, áp dụng theo phạm vi của lần cấp vai trò quản trị. Không cho phép sửa giới hạn ủy nhiệm qua ma trận thông thường. Mặc định không có quyền ủy nhiệm. Chỉ khởi tạo vai trò quản trị thử riêng qua seeder demo được bật tường minh, không cấp thêm quyền cho tám tài khoản hồi quy.
- Chặn tự gán, đổi quyền vai trò của chính mình, sửa giới hạn ủy nhiệm và sửa vai trò dùng chung nếu không quản trị được mọi người, hành động và phạm vi chịu ảnh hưởng. Vai trò dùng chung chưa giới hạn phạm vi do quản trị toàn cục kiểm soát. Kiểm tra cả quyền cũ, quyền mới và người nhận có năng lực quản trị cao hơn trước khi đổi liên kết, khóa hoặc đặt lại. Từ chối toàn thao tác nếu một phần vượt quyền. Không có màn hình tự cấp quyền khởi tạo.
- **TC-010C-01–04** kiểm tra tạo và trùng tên chuẩn hóa, cấp đọc A và sửa B, sửa A bị chặn, thêm đọc B, thu hồi đọc B ngay trên phiên cũ rồi gỡ vai trò đọc cuối. Chạy đủ sáu dòng tài liệu 22, thử vai trò dùng chung, tự cấp, thay ID và dữ liệu thiếu phạm vi. Đối chiếu từng thay đổi với audit theo ID vai trò, người nhận, permissionKey, phạm vi và kết quả. Ca F02, F09, F13 giữ chưa xác minh đến khi có nguồn thực.

## 3A. ELMS-010C.1 · Đặc tả chốt để triển khai

Bổ sung ngày 29/12/2026 sau khi đối chiếu mã tại commit 26957bf. Mục này thắng mục 1 và 3 khi có khác biệt trong phạm vi 010C.1. Các mục ghi "đã thử" là kết quả chạy trên bản sao mã trong thư mục tạm, không phải bằng chứng kiểm thử sản phẩm.

### 3A.1 Danh mục khóa quyền

Danh mục là hằng số trong mã máy chủ, không có bảng riêng và không có API sửa. Khóa vẫn lưu ở AspNetRoleClaims với ClaimType `permission`. Chỉ khai báo khóa đã có API thực thi. Khóa của 010B.2, 010D, 120A và F02 thêm cùng lát của chúng.

| key | module | action | name | scopeKind |
|---|---|---|---|---|
| branch.read | branch | read | Xem chi nhánh | Branch |
| branch.update | branch | update | Sửa tên chi nhánh | Branch |
| user.read | user | read | Xem người dùng | Branch |
| user.create | user | create | Tạo người dùng | Branch |
| grant.read | grant | read | Xem vai trò của người dùng | Branch |
| grant.update | grant | update | Cấp và thu hồi vai trò | Branch |
| role.read | role | read | Xem vai trò | Global |
| role.create | role | create | Tạo vai trò | Global |
| role.update | role | update | Sửa tên vai trò | Global |
| permission.read | permission | read | Xem ma trận quyền | Global |
| permission.update | permission | update | Sửa ma trận quyền | Global |

moduleName: Chi nhánh, Người dùng, Cấp vai trò (grant), Vai trò, Ma trận quyền. Thứ tự trả về là thứ tự bảng này.

- **scopeKind Branch**: khóa có tác dụng ở lần cấp Global hoặc Branch. Với người dùng, chi nhánh được so là `ManagementBranchId` của tài khoản đích.
- **scopeKind Global**: vai trò và ma trận là tài nguyên dùng chung, nên khóa chỉ có tác dụng khi lần cấp là Global. Cấp vai trò chứa khóa này ở phạm vi Branch không sinh quyền, API trả 403 như thiếu quyền.
- Lần cấp Assigned, Customer hoặc thiếu dòng phạm vi không cho tác dụng với bất kỳ khóa nào ở trên.

### 3A.2 Quy tắc chống tự nâng quyền

**Ký hiệu.** Độ phủ là `Global`, một tập chi nhánh, hoặc rỗng.

- **E(u, k)**, quyền thực thi: hợp độ phủ các lần cấp của u có vai trò chứa khóa k. Global phủ tất cả. Khóa scopeKind Global chỉ tính lần cấp Global.
- **D(u, k)**, quyền ủy nhiệm: tính như E nhưng lấy vai trò có dòng DelegablePermissions(RoleId, k), và không áp dụng hạn chế scopeKind. Có E không suy ra D và ngược lại.
- **Được phép hành động**: có ít nhất một lần cấp Global hoặc Branch của vai trò chứa k (khóa scopeKind Global: chỉ lần cấp Global). Tập chi nhánh rỗng vẫn được phép hành động nhưng không phủ gì, giống demo.empty hiện nay.
- **Nằm trong thẩm quyền của a**, với một lần cấp g gồm vai trò R và phạm vi P: đặt K = khóa quyền của R ∪ khóa ủy nhiệm của R. Cần E(a, grant.update) phủ P **và** D(a, k) phủ P với mọi k thuộc K. P là Global, Assigned, Customer, Branch với tập rỗng, hoặc thiếu dòng phạm vi đều đòi độ phủ **Global**. Vai trò chưa có khóa nào vẫn phải qua điều kiện grant.update.

**PUT /users/{id}/roles**, a là người thao tác, t là người nhận. Kiểm tra lần lượt, dừng ở lỗi đầu tiên:

| Bước | Điều kiện từ chối | Mã |
|---|---|---|
| G1 | a không được phép grant.update | 403 forbidden |
| G2 | Hình thức thân yêu cầu sai (3A.4), trừ branch_required xét ở G6 vì phụ thuộc dữ liệu đang lưu | 400 |
| G3 | t không tồn tại, hoặc E(a, grant.update) không phủ ManagementBranchId của t. ManagementBranchId rỗng đòi Global | 404 not_found |
| G4 | a = t, kể cả khi chỉ gỡ quyền | 403 self_grant |
| G5 | Có lần cấp **hiện tại** của t ngoài thẩm quyền của a, hoặc a không thấy trọn vẹn nó qua grant.read. Đây là định nghĩa "năng lực cao hơn", đồng thời bảo đảm mọi vai trò bị gỡ nằm trong thẩm quyền | 403 target_exceeds_authority |
| G6 | version khác, sau đó dòng Branch có tập rỗng mà không giống hệt dòng đang lưu | 409 version_conflict, 400 branch_required |
| G7 | Chỉ khi E(a, grant.update) là Global: roleId hoặc branchId không tồn tại | 400 role_unknown, branch_unknown |
| G8 | Có lần cấp **mới** ngoài thẩm quyền. Người chỉ có quyền theo chi nhánh gửi ID không tồn tại cũng nhận mã này, nên không dò được ID | 403 grant_exceeds_authority |
| G9 | Vi phạm quản trị gốc cuối cùng | 409 last_global_admin |

Ngang quyền được phép quản lý lẫn nhau: quản trị toàn cục có thể gỡ quản trị toàn cục khác.

**PUT /roles/{id}/permissions**, R là vai trò đích:

| Bước | Điều kiện từ chối | Mã |
|---|---|---|
| P1 | a không có permission.update ở phạm vi Global | 403 forbidden |
| P2 | Hình thức sai, khóa lạ, khóa trùng | 400 invalid_request, permission_unknown, duplicate_item |
| P3 | R không tồn tại | 404 not_found |
| P4 | a đang giữ R ở bất kỳ phạm vi nào | 403 self_role |
| P5 | D(a, k) không phải Global với một k thuộc khóa cũ ∪ khóa mới ∪ khóa ủy nhiệm của R | 403 role_exceeds_authority |
| P6 | version khác | 409 version_conflict |
| P7 | Vi phạm quản trị gốc cuối cùng | 409 last_global_admin |

Vai trò dùng chung có người giữ ngoài phạm vi được xử lý bằng P1 và P5: chỉ người quản trị trên toàn cục mới sửa được, nên không cần liệt kê người giữ. API không nhận khóa ủy nhiệm. PUT /roles/{id} chỉ đổi tên hiển thị, không đổi quyền nên không áp P4 và P5.

**Quản trị gốc** là tài khoản Working, không đang bị khóa (LockoutEnd rỗng hoặc đã qua), có cả E và D ở mức Global với hai khóa grant.update và permission.update. Nếu trước lệnh có ít nhất một thì sau lệnh phải còn ít nhất một, tính trong cùng giao dịch. Áp dụng thêm đúng quy tắc này cho tập quản trị gốc **không xét khóa tạm**, để người ngoài không thể vô hiệu chốt bằng cách đăng nhập sai (BUG-009). Vi phạm một trong hai quy tắc đều trả 409 last_global_admin. 010B.2 (khóa) và 010D.2 (nghỉ việc) phải dùng lại quy tắc này và hàm G5.

**Bất biến để Security kiểm tra.** Không chuỗi lệnh nào, kể cả tạo tài khoản phụ, cho ai quyền vượt E(a) ∪ D(a). Hệ quả cần chấp nhận: người giữ D(k) có thể tạo tài khoản khác rồi cấp k cho nó. Vì vậy D phải được cấp thận trọng như chính quyền đó.

**Bảng ca cho phép và từ chối.** G là demo.admin, BA là demo.admin.a (3A.9). Vai trò Editor chỉ có branch.update, Reader chỉ có branch.read. U_A là tài khoản do A quản lý, chưa có quyền. A, B là hai chi nhánh.

| # | Người thao tác và lệnh | Kết quả |
|---|---|---|
| C01 | G cấp U_A Reader tại A và Editor tại B | 204 |
| C02 | BA cấp U_A Reader tại A | 204 |
| C03 | BA cấp U_A Editor tại A. BA có D nhưng không có E với branch.update | 204 |
| C04 | BA cấp U_A Reader tại B, hoặc tập {A, B} | 403 grant_exceeds_authority |
| C05 | BA cấp U_A Reader với Global, Assigned hoặc Customer | 403 grant_exceeds_authority |
| C06 | BA cấp U_A vai trò DemoBranchAdmin tại A | 403 grant_exceeds_authority |
| C07 | BA cấp U_A vai trò chưa có khóa nào tại A | 204 |
| C08 | BA cấp vai trò chưa có khóa nào với Assigned | 403 grant_exceeds_authority |
| C09 | BA gửi branchId hoặc roleId không tồn tại | 403 grant_exceeds_authority |
| C10 | G gửi branchId hoặc roleId không tồn tại | 400 branch_unknown, role_unknown |
| C11 | BA sửa U_A đang có thêm Editor tại B | 403 target_exceeds_authority |
| C12 | BA sửa tài khoản do B quản lý, tài khoản chưa có chi nhánh quản lý, ID bịa | 404 not_found, thân lỗi giống nhau trừ traceId |
| C13 | G hoặc BA sửa chính mình, kể cả gỡ bớt | 403 self_grant |
| C14 | G sửa ma trận vai trò DemoGlobalAdmin mà G đang giữ | 403 self_role |
| C15 | BA gọi mọi API vai trò hoặc ma trận | 403 forbidden |
| C16 | Người có permission.update Global nhưng D thiếu branch.update, sửa vai trò Editor hoặc thêm branch.update vào vai trò khác | 403 role_exceeds_authority |
| C17 | G gỡ DemoGlobalAdmin khỏi quản trị gốc thứ hai | 204 |
| C18 | P có grant.read, grant.update và D đủ khóa ở Global nhưng không có permission.update, gỡ quản trị gốc duy nhất | 409 last_global_admin |
| C19 | Q có permission.update và D đủ khóa ở Global nhưng không giữ vai trò X, bỏ grant.update khỏi X là vai trò của quản trị gốc duy nhất | 409 last_global_admin |
| C20 | G gửi scope Branch với tập rỗng, thiếu scope | 400 branch_required, scope_required |
| C21 | G cấp Reader với Assigned hoặc Customer | 204, người nhận gọi GET /branches vẫn 403 |

### 3A.3 Thứ tự kiểm tra và ranh giới mã lỗi

1. 401 session_invalid, rồi 429 too_many_attempts.
2. 400, 413, 415 invalid_request do khung đọc thân yêu cầu phát hiện (JSON sai, trường lạ, sai kiểu). Kết quả này chỉ phụ thuộc yêu cầu, không phụ thuộc dữ liệu, nên được phép xảy ra trước kiểm tra quyền.
3. 403 forbidden khi không được phép hành động, **trước** mọi truy vấn tài nguyên đích.
4. 400 cho hình thức và tham số.
5. 404 not_found khi đích không tồn tại hoặc ngoài độ phủ. Hai trường hợp phải giống hệt nhau về mã, code, detail.
6. 403 theo thẩm quyền, 409, 400 tham chiếu theo thứ tự trong bảng G và P.

ID trên đường dẫn không đúng dạng GUID coi là không tồn tại, trả 404. Bộ lọc branchId trỏ ra ngoài phạm vi trả 200 với danh sách rỗng, giống ID không tồn tại.

| Endpoint | 400 | 403 | 404 | 409 |
|---|---|---|---|---|
| GET /users | Tham số lạ, lặp, sai kiểu | forbidden | — | — |
| GET /users/{id} | — | forbidden | Không có hoặc ngoài user.read | — |
| POST /users | 3A.8 | forbidden, branch_out_of_scope | — | user_name_taken |
| GET /users/{id}/roles | — | forbidden | Không có hoặc ngoài grant.read | — |
| PUT /users/{id}/roles | Hình thức, role_unknown, branch_unknown | forbidden, self_grant, target_exceeds_authority, grant_exceeds_authority | Không có hoặc ngoài grant.update | version_conflict, last_global_admin |
| GET /roles, GET /permissions | Tham số | forbidden | — | — |
| GET /roles/{id}, GET /roles/{id}/permissions | — | forbidden | Không có | — |
| POST /roles | role_code_invalid, display_name_invalid | forbidden | — | role_code_taken |
| PUT /roles/{id} | display_name_invalid, invalid_request | forbidden | Không có | version_conflict |
| PUT /roles/{id}/permissions | permission_unknown, duplicate_item | forbidden, self_role, role_exceeds_authority | Không có | version_conflict, last_global_admin |
| GET /branches/{id}/edit-version | — | forbidden | Không có hoặc ngoài branch.update | — |
| POST /branches/{id}/rename | name_invalid, invalid_request | forbidden | Không có hoặc ngoài branch.update | version_conflict |

**Người chỉ có quyền sửa.** Mọi lệnh sửa thành công trả **204 không có thân**, thay cho quy ước "200 trả bản ghi" ở mục 1. edit-version chỉ trả version. Lỗi không nhắc tên, mã, giá trị hay ID của đích. POST trả 201 với đúng dữ liệu người gọi vừa gửi cùng ID mới, kể cả khi họ không có quyền đọc. Ngoại lệ còn lại: 409 user_name_taken cho người có user.create biết tên đăng nhập đã tồn tại ở nơi khác. Không tránh được vì tên là duy nhất toàn hệ thống. Bù lại có giới hạn tần suất và nhật ký.

**Mã chung.** Program.cs hiện trả code `invalid_request` cho cả 403 và 404. Sửa ánh xạ chung thành `forbidden` và `not_found` cho mọi endpoint, gồm cả hai endpoint chi nhánh cũ. Trạng thái HTTP không đổi. Handler đặt code riêng vào ctx.Items như cách `passwordOutcome` đang làm.

### 3A.4 Hợp đồng JSON

Tiền tố /api/v1. Trường lạ bị từ chối 400 như hiện nay. ID là chuỗi GUID chữ thường. `scope` là một trong `Global`, `Branch`, `Assigned`, `Customer`, phân biệt hoa thường, dạng chuỗi. Danh sách nhận tham số chung ở mục 1.

**GET /users**?page&pageSize&search&branchId&working&sort. search theo userName, branchId lọc theo managementBranchId, working là true hoặc false, sort là userName hoặc -userName, mặc định userName.

```json
{"items":[{"id":"5b0c…","userName":"demo.nv1","working":true,"managementBranchId":"a1f2…"}],
 "page":1,"pageSize":20,"totalCount":1,"totalPages":1}
```

GET /users/{id} trả một phần tử như trên. managementBranchId có thể null. Không trả tên chi nhánh vì đó là dữ liệu của branch.read. adminLocked bổ sung cùng 010B.2, employeeId cùng 010D.1. Chưa trả version tài khoản vì chưa có lệnh nào dùng.

**POST /users** → 201, Location: /api/v1/users/{id}

```json
{"userName":"demo.nv1","managementBranchId":"a1f2…","initialPassword":"…","confirmPassword":"…"}
```
```json
{"id":"5b0c…","userName":"demo.nv1","working":true,"managementBranchId":"a1f2…"}
```

**GET /roles**?page&pageSize&search&code&sort. search theo code hoặc displayName, code lọc đúng mã không phân biệt hoa thường, sort là code, -code, displayName, -displayName. Phần tử giống GET /roles/{id}:

```json
{"id":"77de…","code":"BranchEditor","displayName":"Sửa chi nhánh","version":"0d3e…"}
```

**POST /roles** nhận `{"code":"BranchEditor","displayName":"Sửa chi nhánh"}` → 201 cùng Location, trả bản ghi như trên. code khớp `^[A-Za-z0-9._-]{1,64}$` sau khi bỏ khoảng trắng hai đầu, bất biến, duy nhất theo chuẩn hóa của Identity. displayName 1–150 ký tự sau bỏ khoảng trắng hai đầu, không có ký tự điều khiển.

**PUT /roles/{id}** nhận `{"displayName":"Biên tập chi nhánh","version":"0d3e…"}` → 204.

**GET /permissions**. Cần permission.read Global, **hoặc** được phép grant.read. Danh mục là hằng số không chứa dữ liệu, màn hình cấp vai trò cần tên tiếng Việt.

```json
{"items":[{"key":"branch.read","module":"branch","moduleName":"Chi nhánh","action":"read","name":"Xem chi nhánh","scopeKind":"Branch"}]}
```

**GET /roles/{id}/permissions**. delegableKeys là các khóa người gọi có D Global. editable cho biết lệnh PUT hiện có thể được nhận. editBlockedBy là null hoặc `forbidden`, `self_role`, `role_exceeds_authority`.

```json
{"roleId":"77de…","permissionKeys":["branch.update"],"version":"0d3e…",
 "delegableKeys":["branch.read","branch.update"],"editable":true,"editBlockedBy":null}
```

**PUT /roles/{id}/permissions** nhận `{"permissionKeys":["branch.read","branch.update"],"version":"0d3e…"}` → 204. Mảng rỗng hợp lệ và nghĩa là bỏ hết quyền. Thiếu mảng là 400.

**GET /users/{id}/roles**

```json
{"userId":"5b0c…","version":"9c41…",
 "grants":[{"roleId":"77de…","roleCode":"BranchEditor","roleDisplayName":"Sửa chi nhánh",
            "scope":"Branch","branchIds":["a1f2…"],"permissionKeys":["branch.update"]}],
 "hiddenGrants":false,"editable":true,"editBlockedBy":null,
 "assignableRoles":[{"roleId":"77de…","code":"BranchEditor","displayName":"Sửa chi nhánh",
                     "permissionKeys":["branch.update"],"scopes":["Branch"],"branchIds":["a1f2…"]}]}
```

- Người có grant.read Global thấy mọi lần cấp. Người có grant.read theo chi nhánh chỉ thấy lần cấp Branch và phần chi nhánh giao với quyền của họ. Có bất kỳ phần nào bị ẩn thì hiddenGrants = true, không nói là gì.
- Dòng thiếu MembershipScopes trả scope `None` cho người có quyền Global, để họ gỡ được. PUT không nhận `None`.
- assignableRoles tính theo 3A.2: người có thẩm quyền Global nhận đủ bốn scopes và `"branchIds":null` (mọi chi nhánh). Người theo chi nhánh nhận `["Branch"]` và tập chi nhánh được phép. Vai trò không cấp được thì không xuất hiện. Rỗng khi editable = false.
- editBlockedBy là null hoặc `forbidden`, `self_grant`, `target_exceeds_authority`.

**PUT /users/{id}/roles** → 204. Thay thế toàn bộ tập, `"grants":[]` là gỡ hết.

```json
{"version":"9c41…","grants":[{"roleId":"77de…","scope":"Branch","branchIds":["a1f2…"]},
                             {"roleId":"c0aa…","scope":"Global"}]}
```

| Hình thức sai | code |
|---|---|
| Thiếu version hoặc grants, phần tử null, thiếu roleId | invalid_request |
| Thiếu scope, scope khác bốn giá trị | scope_required, scope_invalid |
| Trùng roleId trong tập, trùng branchId trong một dòng | duplicate_item |
| Branch không có branchIds. Ngoại lệ: dòng giống hệt dòng đang lưu được giữ nguyên, để sửa được tài khoản kiểu demo.empty | branch_required |
| Phạm vi khác Branch mà branchIds có phần tử | branch_not_allowed |
| Quá 20 vai trò hoặc quá 300 branchIds cộng mọi dòng | too_many_items |

Mỗi branchId chiếm 39 byte, 300 ID và 20 dòng dưới 14 KiB nên vừa giới hạn thân 16 KiB hiện có. Không nới giới hạn. Người cần hơn 300 chi nhánh dùng Global.

**GET /branches/{id}/edit-version** → `{"version":"e2b7…"}`. **POST /branches/{id}/rename** nhận `{"name":"Chi nhánh Hà Nội","version":"e2b7…"}` → 204. name 1–150 ký tự sau bỏ khoảng trắng hai đầu, không có ký tự điều khiển. **GET /branches/{id}** giữ nguyên ba trường, không thêm version như mục 3 từng nêu: mọi người sửa đều lấy version qua edit-version, một đường duy nhất và không đổi hợp đồng cũ.

**GET /users/me** giữ nguyên id, userName, roles, permissions, scope, branchIds với nghĩa theo branch.read. Thêm trường `access`, xếp theo thứ tự danh mục, chỉ gồm khóa được phép hành động:

```json
{"id":"…","userName":"demo.admin.a","roles":["DemoBranchAdmin"],"permissions":["branch.read"],
 "scope":"Branch","branchIds":["a1f2…"],
 "access":[{"permission":"branch.read","scope":"Branch","branchIds":["a1f2…"]},
           {"permission":"grant.update","scope":"Branch","branchIds":["a1f2…"]}]}
```

Global có branchIds rỗng. UI chỉ dùng access để ẩn hoặc hiện, máy chủ luôn kiểm tra lại.

**Lỗi**: `{"status":409,"title":"…","detail":"…","code":"version_conflict","traceId":"…"}`. UI chọn thông báo theo code, không theo detail.

### 3A.5 PUT /users/{id} hoãn tới 010D.1

Trường duy nhất của endpoint là employeeId, trong khi bảng Employees chưa có. Không đăng ký tuyến, không khai báo khóa user.update, không tạo cột EmployeeId trong lát này. Một endpoint luôn trả lỗi hoặc nhận ID không kiểm chứng được sẽ tạo cảm giác hoàn thành giả.

Hệ quả với AC-010C-01: các vế tạo, tìm, xem chi tiết, sửa tên hiển thị vai trò, chặn trùng mã, chặn đọc danh bạ và khởi tạo thông tin xác thực được nghiệm thu ở 010C.1. Hai vế "liên kết hồ sơ hợp lệ" và "chặn liên kết không tồn tại" giữ trạng thái **chưa xác minh**, chuyển thành điều kiện nghiệm thu của 010D.1. Chưa có lệnh đổi managementBranchId, chọn sai lúc tạo thì chỉ quản trị toàn cục xử lý được tài khoản đó.

### 3A.6 Version

| Tập dữ liệu | Nguồn version | Đọc tại | Đổi khi |
|---|---|---|---|
| Tên hiển thị **và** tập quyền của vai trò | AspNetRoles.Version (cột bóng đã có) | GET /roles/{id}, GET /roles/{id}/permissions | Mỗi lần ghi một trong hai |
| Tập grants của người dùng | AspNetUsers.GrantsVersion (cột mới) | GET /users/{id}/roles | Mỗi lần tập đổi |
| Tên chi nhánh | Branches.Version (cột bóng đã có) | GET /branches/{id}/edit-version | Mỗi lần đổi tên |

- **Không** dùng ConcurrencyStamp hoặc Version của tài khoản cho grants. Identity đổi hai giá trị này khi người dùng đăng nhập sai, nên người ngoài có thể làm quản trị viên nhận 409 liên tục.
- Đổi GrantsVersion bằng ExecuteUpdateAsync có điều kiện `Id = t AND GrantsVersion = version`, cập nhật kèm UpdatedBy và UpdatedAtUtc, không đổi ConcurrencyStamp và Version. Số dòng khác 1 thì hoàn tác và trả 409.
- **Bắt buộc** cấu hình `Property(x => x.GrantsVersion).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore)`. UserStore.UpdateAsync ghi lại mọi cột, một lượt đăng nhập sai đang chạy sẽ khôi phục GrantsVersion cũ. Đã thử: thiếu cấu hình thì giá trị mới bị mất, có cấu hình thì giữ được.
- Khi sửa quyền vai trò, thao tác trực tiếp trên db.RoleClaims trong một SaveChanges và gán ConcurrencyStamp mới cho vai trò để thực thể ở trạng thái Modified, ElmsDb sẽ sinh Version mới. Không dùng RoleManager.AddClaimAsync vì mỗi khóa là một lần lưu.
- So version trong giao dịch. BeginTransactionAsync của SQLite lấy khóa ghi ngay từ đầu, hai lệnh ghi không thể xen kẽ. Đã thử: BEGIN thứ hai chờ rồi báo database is locked sau 5 giây, lượt đọc không bị chặn. Do đó trong hai người cùng version chắc chắn chỉ một người thành công.
- Gửi nội dung giống hệt hiện trạng với version đúng: trả 204, không ghi, không đổi version, không có nhật ký thay đổi.
- Version không phải bí mật và không phải căn cứ cấp quyền. Dữ liệu cũ có thể mang GUID toàn số 0, đó là giá trị hợp lệ.

### 3A.7 Lược đồ và migration

Một migration tên **IamAdministration**, nối sau TrackingFields.

| Đối tượng | Thay đổi |
|---|---|
| MembershipScopes | UserId, RoleId, Scope INTEGER, CHECK Scope IN (1,2,3,4). Khóa chính (UserId, RoleId). FK ghép tới AspNetUserRoles, ON DELETE CASCADE. Thuộc nhóm Tracked |
| DelegablePermissions | RoleId, PermissionKey, khóa chính ghép. FK tới AspNetRoles, CASCADE. Thuộc nhóm Tracked |
| AspNetUsers | ManagementBranchId TEXT NULL, FK tới Branches ON DELETE RESTRICT, có chỉ mục. GrantsVersion TEXT NOT NULL mặc định GUID 0 |
| AspNetRoles | DisplayName TEXT NOT NULL mặc định rỗng, sau đó UPDATE bằng Name. Cột Scope giữ lại nhưng **không còn được đọc**. Vai trò mới ghi Scope = None |
| AuditLogs | BranchId, ResourceKey, Summary, ChangesJson, đều TEXT NULL, không khóa ngoại. Chỉ mục (BranchId, OccurredAtUtc, Id), (UserId, OccurredAtUtc), (Action, OccurredAtUtc) |
| Branches | Không đổi lược đồ. Trong mã, Name đổi từ init sang set |

**Chép dữ liệu**: `INSERT INTO MembershipScopes … SELECT ur.UserId, ur.RoleId, r.Scope, … FROM AspNetUserRoles ur JOIN AspNetRoles r ON r.Id = ur.RoleId WHERE r.Scope IN (1,2,3,4)`. CreatedBy và UpdatedBy là `migration`, thời gian dùng strftime('%Y-%m-%d %H:%M:%f','now'). Lần cấp có vai trò Scope None không được chép nên bị từ chối mặc định. Assignments giữ nguyên.

**Bẫy cột có khóa ngoại.** Migration EF tự sinh cho ManagementBranchId sẽ dựng lại toàn bộ AspNetUsers, tách thành nhiều giao dịch và tạm tắt khóa ngoại. Nếu dừng giữa chừng, DB ở trạng thái dở dang. Thay cặp AddColumn và AddForeignKey của cột này bằng một câu SQL, giữ nguyên snapshot:

```sql
ALTER TABLE AspNetUsers ADD COLUMN ManagementBranchId TEXT NULL
  CONSTRAINT FK_AspNetUsers_Branches_ManagementBranchId REFERENCES Branches (Id) ON DELETE RESTRICT;
```

Đã thử trên DB dừng ở TrackingFields có dữ liệu: nâng cấp chạy trong một giao dịch, giữ đủ phiên, phân công và tài khoản, khóa ngoại có hiệu lực, chạy lại lần hai không đổi gì. Kiểm tra bằng `dotnet ef migrations script TrackingFields IamAdministration`: không được có `ef_temp_` hoặc `PRAGMA foreign_keys`.

**Kiểm tra dữ liệu**, chạy trên DB rỗng và trên bản sao DB demo cũ, không dùng bản gốc:

- Số dòng Users, Roles, UserRoles, RoleClaims, Assignments, Sessions, AuditLogs, Branches trước và sau bằng nhau.
- Số dòng MembershipScopes bằng số dòng AspNetUserRoles có vai trò Scope từ 1 đến 4. Với bộ tám tài khoản là 9 dòng vì demo.ab có hai vai trò.
- `PRAGMA foreign_key_check` rỗng, `PRAGMA integrity_check` là ok. Sáu dòng tài liệu 22 cho cùng kết quả.
- Xóa thủ công một dòng MembershipScopes: người đó mất quyền tương ứng ngay, không lỗi 500.

**Đọc phạm vi.** BranchReader.ReadRoles đổi nguồn Scope sang LEFT JOIN MembershipScopes, thiếu dòng cho Scope.None. Giữ tên vai trò trong GET /users/me. Scope và danh sách chi nhánh chỉ tính khi dòng phạm vi là Branch, dòng Assignments thừa bị bỏ qua.

**Identity và FK ghép.** RemoveFromRole rồi AddToRole xóa dòng AspNetUserRoles, kéo theo mất MembershipScopes và Assignments. Không dùng hai hàm này để sửa grants. Tính hiệu tập cũ và mới theo roleId rồi thao tác trực tiếp trên db.UserRoles, MembershipScopes và Assignments: vai trò bị gỡ thì xóa cả ba, vai trò giữ lại chỉ sửa phần khác biệt, chuyển khỏi Branch thì xóa Assignments của lần cấp đó, vai trò mới thì thêm. AddUser trong seeder phải thêm MembershipScopes trong cùng giao dịch, vì DB mới không đi qua bước chép dữ liệu.

**Tác nhân thật.** Thêm thuộc tính `Actor` (string, có thể null) vào ElmsDb, lệnh quản trị gán ID người thao tác trước khi ghi. SaveChangesAsync dùng Actor nếu có, nếu không giữ cách ghi "system" và "identity" hiện nay. ExecuteUpdate không đi qua SaveChanges nên phải tự gán UpdatedBy và UpdatedAtUtc.

**Hoàn tác.** Theo mục 7: khôi phục bản sao lưu, không chạy Down. Không chạy bản mã cũ trên DB đã nâng cấp vì nó đọc Role.Scope và có thể mở rộng quyền.

### 3A.8 Giao dịch, nhật ký và tạo tài khoản

**Khuôn chung cho sáu lệnh ghi.** Dùng CancellationToken.None từ khi vào handler đến khi commit.

1. Kiểm tra sơ bộ quyền hành động và hình thức, đọc bằng AsNoTracking. Từ chối sớm để không tốn băm mật khẩu.
2. BeginTransactionAsync. Gọi lại IsActive cho phiên (sai trả 401), đọc lại toàn bộ quyền của người thao tác, đích, version, rồi chạy đủ bảng quy tắc. Không dùng thực thể đã theo dõi từ bước 1 vì EF sẽ trả lại giá trị cũ.
3. Ghi thay đổi, kiểm tra quản trị gốc, ghi nhật ký thành công trong cùng giao dịch, commit. Lỗi ở bất kỳ đâu, kể cả nhật ký, hoàn tác toàn bộ và trả 500 server_error.
4. Khi bị từ chối: hoàn tác, ghi nhật ký từ chối bằng scope DI mới và giới hạn 5 giây như AuditPasswordDenial, không theo RequestAborted.

Trong Program.cs, thay điều kiện IsPasswordChange bằng hàm nhận diện lệnh cần nhật ký, trả về khóa hoặc null. Nhận theo phương thức và đường dẫn vì endpoint 415 không có tên. Áp dụng ở cả ba chỗ đang dùng: bộ lọc ngoại lệ, UseStatusCodePages và cờ denialSaved. Mỗi yêu cầu chỉ có một dòng từ chối, không ghi thêm AccessDenied.

| Lệnh | Action thành công | Action từ chối | BranchId | ChangesJson |
|---|---|---|---|---|
| POST /users | user.created | user.create.denied | managementBranchId | `{"managementBranchId":"…"}` |
| POST /roles | role.created | role.create.denied | null | `{"code":"…","displayName":"…"}` |
| PUT /roles/{id} | role.updated | role.update.denied | null | `{"displayName":{"before":"…","after":"…"}}` |
| PUT /roles/{id}/permissions | role.permissions.updated | permission.update.denied | null | `{"added":["…"],"removed":["…"]}` |
| PUT /users/{id}/roles | user.grants.updated | grant.update.denied | managementBranchId của đích nếu mọi phạm vi thêm, bỏ, đổi đều đúng chi nhánh đó, còn lại null | Mẫu dưới |
| POST /branches/{id}/rename | branch.renamed | branch.update.denied | ID chi nhánh | `{"name":{"before":"…","after":"…"}}` |

```json
{"added":[{"roleId":"…","permissionKeys":["branch.read"],"scope":"Branch","branchIds":["…"]}],
 "removed":[],
 "changed":[{"roleId":"…","permissionKeys":["branch.update"],
             "before":{"scope":"Branch","branchIds":["…"]},"after":{"scope":"Branch","branchIds":["…","…"]}}]}
```

- permissionKeys là ảnh chụp lúc cấp, để truy được quyền thực tế dù ma trận đổi sau đó (AC-010C-04).
- Resource là User, Role hoặc Branch cho lệnh thành công và từ chối. ResourceKey là ID đích dạng chuỗi GUID, ResourceId vẫn ghi cùng giá trị. ID trên đường dẫn không phải GUID thì để trống, không ghi văn bản do client gửi.
- Summary thành công là câu cố định theo Action, ví dụ "Thay đổi vai trò của người dùng". Summary từ chối là code lỗi, ví dụ `self_grant`. ChangesJson và BranchId của dòng từ chối luôn null, không ghi giá trị đã gửi.
- Không ghi userName, mật khẩu hay thông tin xác thực vào Summary và ChangesJson.
- Từ chối GET vẫn dùng AccessDenied như BUG-007: quyết định quyền và tra đích bằng CancellationToken.None, chỉ truy vấn dữ liệu sau khi được phép mới hủy theo kết nối. Bổ sung ResourceKey.
- Sự kiện đăng nhập, đăng xuất, đổi mật khẩu giữ BranchId null, 120A quyết định ánh xạ. Chưa có API đọc nhật ký.
- Giới hạn đã biết: yêu cầu bị 429 rồi ngắt sớm có thể thiếu nhật ký như BUG-008. Lát này không sửa và không tuyên bố đạt.

**Giới hạn tần suất.** Chính sách `admin-write`: 30 lệnh mỗi phút theo tài khoản, chung cho sáu lệnh ghi, không xếp hàng.

**POST /users.**

- userName bỏ khoảng trắng hai đầu như lúc đăng nhập, 1–128 ký tự, chỉ gồm ký tự mặc định của Identity: chữ Latin không dấu, số và `-._@+`. Sai trả user_name_invalid. Chuẩn hóa bằng UserManager, trùng trả 409 user_name_taken.
- Mật khẩu không cắt khoảng trắng. Kiểm tra lần lượt password_required, password_too_long (trên 1.024 đơn vị UTF-16), password_mismatch, password_policy theo PasswordValidators đang cấu hình. Giao diện nêu cùng quy tắc với màn hình đổi mật khẩu.
- managementBranchId bắt buộc có mặt trong thân, giá trị null chỉ dành cho người có user.create Global. Người theo chi nhánh gửi null, chi nhánh ngoài phạm vi hoặc ID không tồn tại đều nhận 403 branch_out_of_scope. Người Global gửi ID không tồn tại nhận 400 branch_unknown.
- Băm mật khẩu trước khi mở giao dịch để không giữ khóa ghi, gán PasswordHash rồi gọi UserManager.CreateAsync(account) không kèm mật khẩu trong giao dịch.
- Tài khoản mới có Working = true, LockoutEnabled = true, không vai trò, GrantsVersion ngẫu nhiên. Đăng nhập được ngay, GET /users/me trả access rỗng, GET /branches trả 403.

### 3A.9 Dữ liệu demo quản trị

Biến **ELMS_SEED_ADMIN_DEMO=true**, chỉ có tác dụng khi Development hoặc Demo **và** ELMS_SEED_DEMO=true. Bật mà ELMS_SEED_DEMO không bật thì dừng khởi động, báo tên biến. Production bỏ qua. Dùng chung ELMS_DEMO_PASSWORD. Không bật thì vẫn đúng tám tài khoản và các vai trò cũ.

| Tài khoản | Vai trò và phạm vi | Khóa quyền | Khóa ủy nhiệm | ManagementBranchId |
|---|---|---|---|---|
| demo.admin | DemoGlobalAdmin, Global | Cả 11 khóa | Cả 11 khóa | null |
| demo.admin.a | DemoBranchAdmin, Branch DEMO-A | branch.read, user.read, user.create, grant.read, grant.update | branch.read, branch.update | DEMO-A |

Chỉ tạo khi chưa có, vai trò hoặc tài khoản đã tồn tại thì không sửa, không khôi phục quyền đã thu hồi. Tám tài khoản cũ giữ ManagementBranchId null nên chỉ demo.admin quản lý được. Vai trò cũ và mới của seeder có DisplayName bằng Name.

**scripts/Start-Demo.ps1**, Dev API sở hữu: thêm `[switch]$Admin`. Truyền ELMS_SEED_ADMIN_DEMO cho tiến trình API là `true` khi có -Admin hoặc -Test, ngược lại là `false` tường minh để không thừa hưởng biến của phiên cha. Khi có -Admin, lời nhắc cuối nêu thêm demo.admin và demo.admin.a. Cập nhật phần trợ giúp. Giữ BOM.

### 3A.10 Giao diện

| Route | Nội dung | Hiện khi access có |
|---|---|---|
| /admin/users | Danh sách, tìm, lọc chi nhánh và trạng thái làm việc, sắp xếp, phân trang | user.read |
| /admin/users/new | Biểu mẫu tạo. Người có Global được chọn "Chưa xác định chi nhánh" | user.create |
| /admin/users/:id | Chi tiết, liên kết tới vai trò | user.read |
| /admin/users/:id/roles | Sửa tập grants và xem trước | grant.read |
| /admin/roles | Danh sách, biểu mẫu tạo ngay trên trang | role.read, nút tạo theo role.create |
| /admin/roles/:id/permissions | Ma trận theo module và action, kèm sửa tên hiển thị | permission.read, sửa tên cần thêm role.update |
| /branches/:id/rename | Một ô tên mới. Không hiển thị tên cũ nếu không có branch.read | branch.update |

- Dùng lại Workspace. Thêm mục "Người dùng" và "Vai trò" trên thanh đầu theo access. Trang mặc định sau đăng nhập vẫn là /branches. Trang chi tiết chi nhánh có liên kết sửa tên khi access branch.update phủ ID. Trang danh sách chi nhánh, cả khi 403, liệt kê liên kết sửa theo ID cho những chi nhánh có quyền sửa mà không có quyền xem.
- **Quyền trong phiên.** Session giữ tín hiệu `profile`, Workspace làm mới GET /users/me sau mỗi NavigationEnd bằng switchMap. Không gọi GET /users/me trong component Branches vì app.spec.ts kiểm tra đúng số yêu cầu. Xóa `profile` trong Session.end(). Guard chỉ kiểm tra có phiên như hiện nay, vào thẳng URL thiếu quyền thì màn hình hiển thị lỗi 403 từ API, không hiển thị dữ liệu.
- **Trạng thái** mỗi màn hình: đang tải, rỗng, lỗi kèm Thử lại (mất mạng, 5xx), 403, 404, đang lưu (khóa nút), lưu xong. Bắt đầu tải là xóa kết quả cũ, như hàm load hiện có. Nhận 403 hoặc 404 khi lưu thì xóa dữ liệu đang hiển thị và làm mới quyền, trừ các mã theo thẩm quyền ở bảng G và P: giữ biểu mẫu và báo lý do.
- **Cấp vai trò.** Mỗi dòng gồm vai trò, phạm vi và danh sách chi nhánh. Phạm vi không có giá trị mặc định, bắt buộc chọn. Chỉ cho chọn trong assignableRoles. editable = false thì khóa biểu mẫu và nêu lý do theo editBlockedBy. hiddenGrants = true thì báo "Người này có quyền ngoài phạm vi bạn quản lý". Assigned và Customer ghi rõ "Chưa có hiệu lực, chờ nghiệp vụ nguồn".
- **Xem trước** là hàm thuần trong tệp riêng, có kiểm thử. Với mỗi khóa, tính tập phủ trước và sau từ permissionKeys và phạm vi của toàn bộ grants, rồi liệt kê Thêm và Bỏ theo từng chi nhánh, "Toàn hệ thống" là một dòng riêng. Quyền vẫn còn nhờ vai trò khác thì không tính là bỏ. Khóa scopeKind Global ở phạm vi Branch ghi "không có hiệu lực ở phạm vi chi nhánh". Bắt buộc xem trước rồi mới có nút Lưu. Ma trận cũng hiển thị khóa thêm và bỏ trước khi lưu.
- Tên chi nhánh lấy từ GET /branches. Không có quyền xem hoặc không thấy tên thì hiển thị ID. Chọn chi nhánh qua ô tìm dùng tham số search.
- **409 version_conflict.** Giữ lựa chọn trên màn hình, khóa nút Lưu, báo "Dữ liệu đã được người khác thay đổi" và nút "Tải bản mới". Bấm thì thay toàn bộ bằng dữ liệu máy chủ. Không tự gửi lại, không tự gộp. Các mã 409 khác chỉ báo lỗi tại trường hoặc biểu mẫu.
- Lưu thành công thì tải lại từ máy chủ và báo đã lưu. Mất kết nối khi đang lưu: báo chưa rõ kết quả và yêu cầu tải lại trước khi sửa tiếp.
- Hai ô mật khẩu dùng autocomplete="new-password", xóa giá trị sau khi gửi hoặc rời trang. Đổi phiên thì mọi màn hình bị hủy vì Session.end() chuyển về /login, interceptor đã bỏ phản hồi của token cũ.
- Không thêm thư viện. Dùng thẻ select, checkbox và bảng có nhãn, thông báo dùng role="alert" hoặc aria-live như hiện có.

### 3A.11 Chia việc

| Vai trò | Sở hữu | Không sửa |
|---|---|---|
| Dev API | src/server/**, scripts/Start-Demo.ps1 | src/web/** |
| Dev UI | src/web/** | src/server/**, scripts/** |

Gợi ý tệp API: Domain/Permissions.cs (danh mục, độ phủ, quy tắc thuần của 3A.2), Application/Administration.cs (DTO, giao diện, ca sử dụng), Infrastructure/Administration.cs (truy vấn, giao dịch), AdminEndpoints.cs (đăng ký tuyến). Gợi ý tệp UI: src/app/admin/ cho các màn hình, admin/preview.ts cho hàm xem trước.

1. Dev API: migration, đổi nguồn phạm vi, seeder, chạy lại toàn bộ kiểm thử cũ. Mốc này phải xanh trước khi mở lệnh ghi.
2. Dev API: quy tắc thuần và API. Song song, Dev UI làm trên JSON mẫu của 3A.4 bằng HttpTestingController.
3. Ghép nối bằng Start-Demo.ps1 -Test, Dev UI chạy E2E trên API thật. Lệch hợp đồng thì báo PM, không tự sửa phía kia.

Kiểm thử cũ bị ảnh hưởng: ApiTests.LiveAccountAndContract đếm 6 đường dẫn OpenAPI, nay là **15**. Giữ nguyên các ca khác, gồm đếm tám tài khoản. E2E dùng chung giới hạn 30 lượt đăng nhập mỗi phút, bộ hiện có đã dùng nhiều lượt, nên ca quản trị phải gộp luồng và hạn chế đăng nhập lại. Ca đổi tên chi nhánh phải trả lại tên cũ và dữ liệu mới tạo dùng tên riêng từng lượt, vì tệp E2E khác đọc cùng DB.

### 3A.12 Ca thử

| Mã | Nội dung | AC |
|---|---|---|
| TC-010C-01a | Tạo người dùng và vai trò, tìm, lọc, sắp xếp, phân trang, chi tiết, sửa tên hiển thị, đọc lại sau khởi động lại | AC-010C-01, AC-IAM-01, 02 |
| TC-010C-01b | Trùng userName và code khác hoa thường, ký tự sai, độ dài 0, 1, 128, 129, 64, 65, 150, 151, đủ mã lỗi mật khẩu | AC-010C-01 |
| TC-010C-01c | demo.admin.a chỉ thấy tài khoản A trong danh sách, tổng số, lọc và chi tiết. Tám tài khoản hồi quy nhận 403 ở mọi API mới. Không phiên nhận 401 | AC-010C-01, AC-IAM-01 |
| TC-010C-01d | Tài khoản mới đăng nhập được, access rỗng, GET /branches 403 | AC-010C-01, 03 |
| TC-010C-02a | Chuỗi đầy đủ của AC-010C-02 trên một phiên cũ của người nhận: đọc A sửa B, sửa A 404, đổi tên B 204 mà không đọc được B, thêm đọc B, bỏ đọc B, gỡ vai trò đọc cuối 403 | AC-010C-02 |
| TC-010C-02b | Lưu ma trận, tải lại đúng ô. Bỏ khóa khỏi vai trò có hiệu lực ngay với người đang giữ | AC-010C-02 |
| TC-010C-02c | Hàm xem trước: thêm, bỏ, quyền trùng từ hai vai trò, Global che chi nhánh, phạm vi chưa có hiệu lực | AC-010C-02 |
| TC-010C-03a | Sáu dòng tài liệu 22 trên DB mới và DB nâng cấp | AC-010C-03 |
| TC-010C-03b | C01–C21, so DB trước và sau mỗi ca bị từ chối | AC-010C-03 |
| TC-010C-03c | Thiếu dòng MembershipScopes, thiếu scope, dữ liệu gửi thừa trường, quá 20 vai trò, 300 và 301 branchIds | AC-010C-03, AC-IAM-02 |
| TC-010C-03d | 404 của đích ngoài phạm vi và đích không tồn tại giống hệt nhau trừ traceId, trên mọi endpoint có phạm vi | AC-010C-03, AC-IAM-01 |
| TC-010C-04a | Mỗi lệnh thành công một dòng nhật ký đúng tác nhân, ResourceKey, BranchId, ChangesJson. UpdatedBy là người thao tác thật | AC-010C-04, AC-IAM-02 |
| TC-010C-04b | Mỗi lệnh bị từ chối đúng một dòng. Ngắt kết nối ở câu đọc quyền, ngắt trước câu ghi: từ chối vẫn có nhật ký, lệnh hợp lệ vẫn hoàn tất và có nhật ký | AC-IAM-02, AC-M1-11 |
| TC-010C-04c | Nhật ký thành công bị lỗi ghi: trả 500, không thay đổi nào được lưu, version giữ nguyên | AC-IAM-02 |
| TC-010C-04d | Quét DB và nhật ký không có mật khẩu, token, userName trong Summary và ChangesJson | AC-010C-04 |
| TC-010C-04e | Migration theo 3A.7 | AC-010C-03, AC-IAM-02 |

**Cạnh tranh đồng thời, kết quả xác định.** Dùng DbTransactionInterceptor.TransactionStartingAsync, gắn qua ConfigureDbContext như AbortTests. Khi lệnh thứ nhất sắp mở giao dịch, chạy trọn lệnh thứ hai rồi mới cho lệnh thứ nhất đi tiếp. Đã thử điểm chèn này được gọi. Chỉ kích hoạt một lần và xóa trước khi chạy lệnh lồng. Không chèn bên trong giao dịch vì lệnh lồng sẽ chờ khóa tới hết hạn.

| Ca | Lệnh chèn giữa chừng | Lệnh thứ nhất phải nhận |
|---|---|---|
| R1 | Quản trị khác sửa grants của cùng người với cùng version | 409, chỉ thay đổi của lệnh chèn được lưu |
| R2 | Sửa ma trận cùng vai trò. Lặp lại với cặp đổi tên hiển thị và ma trận | 409 |
| R3 | Đổi tên cùng chi nhánh | 409 |
| R4 | Người thao tác bị thu hồi grant.update | 403 forbidden, không ghi |
| R5 | Hai quản trị gốc cùng gỡ nhau | 403 forbidden, còn đúng một quản trị gốc |
| R6 | Người thao tác đăng xuất | 401, không ghi |
| R7 | Tạo cùng userName hoặc cùng code | 409, chỉ một bản ghi |
| R8 | Đăng nhập sai của người nhận: đọc tài khoản trước, sửa grants xong mới ghi lượt sai. Chèn bằng PasswordProbe có sẵn thay cho interceptor | GrantsVersion mới còn nguyên, lượt sai được đếm |

R1 cũng chạy trên giao diện bằng hai ngữ cảnh trình duyệt mở cùng version, lưu lần lượt. QC thử đột biến: bỏ kiểm tra lại trong giao dịch phải làm R4 đỏ, bỏ cấu hình Ignore phải làm R8 đỏ.

**Chưa xác minh trong lát này**: sửa khách hàng (F02), công việc được giao (F09), cổng khách hàng (F13), liên kết nhân viên (010D.1), đọc nhật ký (120A). Assigned và Customer mới chỉ được chứng minh là không cho quyền danh bạ.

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

**TC-010D-01–04** kiểm tra liên kết tài khoản với nhân viên qua PUT /users/{id}, gồm hồ sơ không tồn tại và ngoài phạm vi (DEC-010C-01), và dựng A/B, phòng, đội, kỹ thuật viên. Thử trùng mã, liên kết chéo, sửa thiếu quyền, chứng chỉ ngược ngày, phân đội theo mốc, ca trống hoặc đảo, nghỉ một phần và hai ca giao nhau. Chuyển nghỉ việc khi còn phiên, xác minh 401 ngay yêu cầu kế và không đăng nhập lại kể cả sau mở khóa. Sau khởi động lại kiểm tra lịch, phân công và hồ sơ còn nguyên.

## 6. ELMS-120A · Tra cứu sự kiện

**AC-120A-01, AC-120A-02 và AC-120A-03, UC-F14-04.** /admin/audit hiển thị theo múi giờ doanh nghiệp kèm nhãn, bộ lọc và chi tiết. Chỉ GET /audit-logs và GET /audit-logs/{id} yêu cầu audit.read. Không đăng ký lệnh tạo, sửa, xóa hay đổi trạng thái. Dùng định danh sự kiện ổn định, trả id, occurredAtUtc, action, status, traceId, userId, resource, resourceKey, branchId, summary và changes đã lọc khi xem chi tiết. Nhận actorId, fromUtc, toUtc, action, status, resource, resourceKey, branchId, traceId. Từ ngày không sau đến ngày. Giao diện đổi ngày cuối thành mốc đầu ngày kế tiếp loại trừ. Mặc định sắp xếp occurredAtUtc giảm rồi id giảm, khi đổi hướng giữ khóa phụ. Giữ mốc ID tối đa snapshotId lấy từ tập có quyền ở trang đầu cho các trang sau, không cho bản ghi mới đẩy trùng dòng. Mỗi trang áp dụng lại phạm vi trước lọc và đếm.

Mở rộng AuditLogs bằng BranchId nullable, ResourceKey dạng chuỗi cho đích Identity, Summary và ChangesJson lọc từ danh sách trường nghiệp vụ được phép. Giữ nguyên ResourceId và TraceId cũ. Chỉ mục (BranchId,OccurredAtUtc,Id), (UserId,OccurredAtUtc), (Action,OccurredAtUtc). Không đưa tên đăng nhập sai, thông tin xác thực, mã khôi phục, nội dung tệp, lý do tự do chưa lọc hay PII vào bản ghi. Ghi vai trò, quyền, thay đổi phạm vi trước và sau bằng ID khi phù hợp. Account có chi nhánh quản lý xác định lấy từ DB, tài nguyên có chi nhánh lấy từ thực thể đã kiểm chứng tại thời điểm sự kiện. Giao dịch nhiều chi nhánh, sự kiện không xác định rõ nguồn, từ chối truy cập chéo và dữ liệu cũ thiếu phạm vi để BranchId rỗng, chỉ audit.read toàn cục được đọc. Không suy ngược theo chi nhánh hiện tại của người thực hiện. Không nhận BranchId của client để gắn sự kiện. Không đặt thêm thời hạn lưu trữ.

**TC-120A-01–03** kiểm tra giờ trùng và chèn thêm giữa hai trang. Đối chiếu đăng nhập đúng, sai, đăng xuất, từ chối, khóa, đặt lại, quyền, phân công với nguồn. Lọc và mở chi tiết A, thử đọc B, sự kiện không rõ và sự kiện cũ. Thử sửa, xóa và kiểm tra không có đường ghi. Đối soát hợp đồng, chi phí, kho, lệnh dịch vụ và dữ liệu nhạy cảm khi từng nguồn có mặt.

## 7. Migration, hoàn tác và bằng chứng

1. Một Dev sở hữu migration nối tiếp sau InitialIdentity. Đầu tiên bổ sung trường và bảng cần cho 010C.1 và 120A, sao chép phạm vi và kiểm tra số cặp người dùng, vai trò, chi nhánh, đối chiếu sáu dòng tài liệu 22 trước khi bật lệnh cấp quyền. Sau đó thêm khóa và khôi phục theo 010B.2, tổ chức theo 010D. Không xóa lịch sử hoặc thay migration cũ. Seeder chỉ tạo dữ liệu thiếu, không khôi phục quyền đã thu hồi.
2. Thử DB rỗng và bản sao trước từng bước, chạy lại migration và khởi động lại. Một API ghi SQLite cục bộ, WAL, khóa ngoại, giao dịch ngắn. Đối chiếu số dòng, khóa, quyền, trạng thái phiên, ngày hiệu lực, tính duy nhất và khả năng từ chối mặc định. Không chạy song song migration với tiến trình đang ghi. Không hạ mã nguồn về bản chỉ đọc Role.Scope khi quyền theo lần cấp đã thay đổi.
3. Trước nâng cấp, tạm dừng ghi và tạo bản sao nhất quán SQLite kèm cấu hình và tệp liên quan. Khi lỗi, giữ bản lỗi, khôi phục bản tương thích vào vị trí riêng, đối chiếu dữ liệu và thu hồi các phiên, bằng chứng có thể được phục hồi ngoài ý muốn trước khi cho truy cập. Nếu có ghi mới sau mốc sao lưu, dừng để đối soát bảo toàn lịch sử và ưu tiên migration sửa tiếp. Không chạy Down làm mất dữ liệu.
4. AC-IAM-01 và AC-IAM-02 áp dụng cho mọi dòng. Tự động hóa TC-IAM-01–02 về lọc trước đếm, đổi người dùng, lỗi mạng, gửi phiên bản cũ và lỗi ghi audit. QA chạy các TC trên theo AC tương ứng bằng API và giao diện, đối chiếu SQLite trước sau, hồi quy E2E-10. QC kiểm tra liên kết UC → AC → UI → API → DB → quyền → TC → bằng chứng. Security kiểm tra độc lập xác thực, tự nâng quyền, quyền chéo, dữ liệu nhạy cảm và kênh thử cách ly. Ghi giờ, lệnh, mã thoát và kết quả đã lọc. Đây là thiết kế, chưa có kết quả kiểm thử sản phẩm.
