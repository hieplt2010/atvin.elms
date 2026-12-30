# Máy chủ ELMS · ELMS-002A, 006A, 010A, 010B.1, 010C.1

Phạm vi theo [yêu cầu](../../docs/21_M1_REQUIREMENTS.md) và [thiết kế](../../docs/22_M1_DESIGN.md). Xem [nhật ký Dev](EVIDENCE.md). Đợt này cung cấp đăng nhập, đăng xuất, đổi mật khẩu cá nhân, hồ sơ hiện tại, đọc chi nhánh và API quản trị người dùng, vai trò, quyền.

## Chuẩn bị

Chạy trong thư mục `src/server` với SDK .NET 10.0.401. Dừng phiên chạy cùng cấu hình Debug hoặc Release trước khi build lại trên Windows để tránh khóa tệp DLL.

```powershell
dotnet tool restore
dotnet restore ELMS.slnx --locked-mode
dotnet build ELMS.slnx -c Release --no-restore -m:1
dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=minimal"
dotnet package list --project ELMS.slnx --vulnerable --include-transitive --no-restore
```

Bộ thử tự tạo thư mục tạm riêng, khóa và mật khẩu ngẫu nhiên cho từng ca. Các ca tích hợp dùng WebApplicationFactory, SQLite trên đĩa và migration thật. Chỉ thư mục tạm của ca kiểm thử được dọn khi kết thúc.

## Chạy riêng API

Với bản demo đầy đủ, dùng quy trình ở thư mục gốc. Khi chạy riêng, cấp các biến môi trường cho tiến trình từ kho bí mật hoặc phiên thử cục bộ. Không ghi giá trị bí mật vào lịch sử lệnh, mã hoặc tài liệu.

| Biến | Ý nghĩa |
|---|---|
| ASPNETCORE_ENVIRONMENT | Development khi dùng HTTP trên loopback. Demo và Production cần HTTPS. |
| ELMS_DB_PATH | Đường dẫn tệp SQLite trên đĩa bền vững cục bộ, thư mục cha đã tồn tại, tách riêng từng môi trường. |
| ELMS_JWT_KEY | Base64 của ít nhất 32 byte ngẫu nhiên. Giữ cùng khóa để kiểm tra phiên sau khi khởi động lại. |
| ELMS_SEED_DEMO | Giá trị true chỉ có hiệu lực trong Development và Demo. Không dùng DB thử trong Production. |
| ELMS_DEMO_PASSWORD | Bắt buộc khi khởi tạo dữ liệu thử. Dùng mật khẩu ngẫu nhiên dài, gồm chữ hoa, chữ thường, số và ký tự đặc biệt. |
| ELMS_SEED_ADMIN_DEMO | Giá trị true tạo thêm demo.admin và demo.admin.a, dùng chung mật khẩu demo. Chỉ có hiệu lực trong Development và Demo. Cần ELMS_SEED_DEMO=true, thiếu thì API dừng khi khởi động. |

```powershell
dotnet run --project ELMS.Api -c Release --no-build --no-launch-profile --urls http://127.0.0.1:5080
```

Kiểm tra đặc tả ở `/openapi/v1.json` trong Development. Đường dẫn API bắt đầu bằng `/api/v1`. Chỉ thử bằng tài khoản theo [ma trận thử](../../docs/22_M1_DESIGN.md). Mỗi lần đăng nhập tạo phiên riêng có hạn 15 phút. Mỗi nguồn được 30 lượt đăng nhập/phút, không xếp hàng. Sau 5 lần sai liên tiếp, tài khoản bị khóa 5 phút. Proxy phát triển dùng chung địa chỉ nguồn nên phân bổ lượt thử phù hợp. Chỉ ghi mã đối chiếu và kết quả, không sao chép Bearer token.

Khi trình duyệt ngắt kết nối sớm, máy chủ vẫn quyết định quyền cho `/branches` và `/branches/{id}`, nên từ chối 403 hoặc 404 của yêu cầu đã tới ứng dụng đều có dòng AccessDenied, trừ khi việc ghi cơ sở dữ liệu gặp lỗi hoặc quá hạn. Đăng xuất đã nhận thì thu hồi phiên và ghi nhật ký tới cùng. Riêng việc đếm và phân trang của danh sách đã được phép vẫn dừng theo kết nối, không tạo dòng nhật ký. `/users/me` cũng dừng theo kết nối vì không có nhánh từ chối quyền sau bước xác thực phiên.

## Dữ liệu và hoàn tác

API tự áp migration lúc khởi động rồi bật WAL. Mỗi kết nối bật khóa ngoại, thời gian chờ 5 giây. Chỉ một API ghi cùng một tệp. Dữ liệu thử bổ sung theo mã, tên đăng nhập và vai trò còn thiếu, không đặt lại mật khẩu hay quyền trên tài khoản đã có. Khi cần thử lại từ đầu, chọn đường dẫn DB mới.

Trước thay đổi, sao lưu nhất quán bằng SQLite backup và xác minh trên bản sao. Khi lỗi, dừng tiến trình ghi, giữ nguyên dữ liệu và nhật ký, khôi phục bản sao sang đường dẫn mới, đối soát rồi chạy phiên bản ứng dụng tương thích. Không hạ migration trên dữ liệu thật. Migration IamAdministration (010C.1) chuyển phạm vi từ vai trò sang từng lần cấp. Không chạy bản mã cũ trên DB đã nâng cấp vì bản cũ đọc cột Role.Scope và có thể mở rộng quyền.

## Tổ chức mã

- `ELMS.Api/Program.cs` lắp ghép dịch vụ, giới hạn đăng nhập, xác thực, xác định lỗi và ánh xạ HTTP.
- `Domain` định nghĩa chi nhánh, phiên, nhật ký và quy tắc hợp quyền.
- `Application` chứa DTO, hợp đồng lưu trữ, kiểm tra tham số và xử lý đọc có giới hạn phạm vi.
- `Infrastructure` triển khai Identity, JWT, EF Core, khởi tạo dữ liệu thử, nhật ký và migration. Mật khẩu do Identity quản lý. Mã hóa ký tự khi tìm kiếm dùng hàm lower Unicode của .NET trên kết nối SQLite.
- `ELMS.Tests` gồm các kiểm thử đơn vị và tích hợp. Log mỗi yêu cầu bị từ chối chỉ lưu định danh tài nguyên hợp lệ nếu có, tránh ghi chuỗi tùy ý từ URL.

## Đổi mật khẩu của chính mình

[AC-010B-01](../../docs/23_IAM_ADMIN_REQUIREMENTS.md) và [TC-010B-01](../../docs/24_IAM_ADMIN_DESIGN.md) áp dụng cho mọi phiên hợp lệ, kể cả người không có quyền đọc chi nhánh. Gửi POST `/api/v1/auth/change-password` với ba trường chuỗi `currentPassword`, `newPassword`, `confirmPassword`. Không gửi mã người dùng hoặc trường khác. Mỗi trường tối đa 1.024 đơn vị UTF-16 theo giới hạn đăng nhập. Thân yêu cầu tối đa 16 KiB (16.384 byte), áp dụng cho mọi API, vượt quá trả 413. Giữ nguyên khoảng trắng. Mật khẩu mới khác mật khẩu hiện tại và khớp xác nhận. Identity yêu cầu tối thiểu 6 ký tự gồm chữ thường, chữ hoa, số và ký tự đặc biệt. Khuyến nghị mật khẩu thử ngẫu nhiên ít nhất 12 ký tự.

- Tối đa 5 lượt trong cửa sổ 5 phút theo tài khoản, tính chung các phiên trong tiến trình. Không thay đổi giới hạn riêng của đăng nhập.
- 204 xác nhận đổi mật khẩu và thu hồi mọi phiên của tài khoản. Đăng nhập lại bằng mật khẩu mới. Nếu mất kết nối, kiểm tra bằng đăng nhập lại, không tự động gửi lại lệnh.
- Lỗi 400 do dữ liệu, 401 do phiên, 409 do xung đột, 413 do thân quá lớn, 415 do sai Content-Type, 429 do vượt giới hạn. Problem Details có code, traceId và giải thích quy tắc khi cần. Tra cứu sự kiện auth.password.changed hoặc auth.password.denied theo traceId.
- Khi trình duyệt ngắt kết nối giữa chừng, máy chủ vẫn xử lý xong lượt đăng nhập hoặc đổi mật khẩu đã nhận và ghi một dòng nhật ký, trừ khi chính việc ghi cơ sở dữ liệu gặp lỗi, hoặc lượt đó bị giới hạn tần suất 429 rồi ngắt sớm (BUG-008 trong [danh sách vấn đề](../../project-control/ISSUES.md)). Vì vậy lệnh đổi có thể đã thành công dù người dùng không nhận được phản hồi. Việc ghi nhật ký từ chối có hạn riêng 5 giây, không phụ thuộc kết nối.
- Không thêm migration, phụ thuộc hay tài khoản mẫu. Nếu cần hoàn tác phần mềm, dừng phiên bản mới và giữ nguyên dữ liệu mật khẩu, dấu bảo mật và các phiên đã thu hồi. Không khôi phục mật khẩu cũ từ bản sao.

## Quản trị người dùng, vai trò và quyền

Hợp đồng và quy tắc ở [tài liệu 24 mục 3A](../../docs/24_IAM_ADMIN_DESIGN.md).

- `Domain/Permissions.cs` chứa danh mục 11 khóa và quy tắc chống tự nâng quyền dạng hàm thuần. `Application/Administration.cs` kiểm tra quyền hành động rồi tới hình thức. `Infrastructure/Administration.cs` truy vấn và ghi. `AdminEndpoints.cs` đăng ký tuyến, thông báo theo mã lỗi và nhận diện lệnh cần nhật ký từ chối.
- Quyền thực thi và quyền ủy nhiệm (DelegablePermissions) tách nhau. Người giữ quyền ủy nhiệm một khóa có thể cấp khóa đó cho tài khoản khác, nên cấp quyền ủy nhiệm thận trọng như chính khóa. Chưa có API sửa quyền ủy nhiệm.
- Lần cấp thiếu dòng MembershipScopes không cho quyền nào. Phạm vi Assigned và Customer lưu được nhưng chưa có hiệu lực.
- Mỗi lệnh ghi kiểm tra lại phiên và quyền trong giao dịch. Nhật ký thành công nằm cùng giao dịch, ghi nhật ký lỗi thì hoàn tác toàn bộ và trả 500.
- Lệnh sửa thành công trả 204 không có thân. 409 version_conflict nghĩa là dữ liệu đã đổi, cần tải lại.
- Sáu lệnh ghi dùng chung giới hạn 30 lượt mỗi phút theo tài khoản, tính cả lượt bị từ chối.
- Khi ngắt kết nối, lệnh đã nhận vẫn chạy xong. Riêng lượt bị 429 rồi ngắt sớm có thể thiếu nhật ký như BUG-008.
