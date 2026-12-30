# G7 Security · ELMS-010C.1 · Quản trị người dùng, vai trò, ma trận quyền và cấp phạm vi

**Verdict: PASS**, còn mở S-01 (Thấp ở cấu hình hiện tại) và các khuyến nghị S-02 đến S-06. Không có phát hiện mức Trung bình trở lên chưa xử lý trong cấu hình đang giao.

- Thời gian: 29/12/2026, 21:11–21:42 (+07).
- Người kiểm: Security độc lập, không viết mã này.
- Đối tượng: thay đổi chưa commit trên nền `26957bf`. Tệp băm `010C1-R1.sha256` khớp 77/77 ở đầu lượt và 77/77 ở cuối lượt.
- Môi trường: Windows 11, .NET SDK 10.0.401, Node 22.13.0, Edge qua Playwright. DB, log và TEMP đặt trong `D:\CLAUDE\elms-verify\sec10c`. API dùng cổng ngẫu nhiên. Mật khẩu sinh ngẫu nhiên.
- Script của phiên trước đã được đọc lại trước khi dùng. API và web được dựng lại từ bản sao có mã băm khớp. Mọi số liệu dưới đây do lượt này chạy.

## 1. Kết quả theo yêu cầu

| # | Nội dung | Kết quả |
|---|---|---|
| 1 | Bất biến E ∪ D | PASS |
| 2 | Tự hưởng D qua tài khoản phụ, ngang quyền gỡ nhau | Chấp nhận được cho demo, có điều kiện (S-02, S-03) |
| 3 | Quản trị gốc cuối cùng | PASS khi chạy song song và khi xuất phát từ dữ liệu seeder. **Có lỗ hổng tiềm ẩn S-01** |
| 4 | Lộ dữ liệu | PASS |
| 5 | Thu hồi giữa chừng, cạnh tranh, ngắt sớm, giới hạn, khóa ghi | PASS, trừ 429 rồi ngắt sớm (BUG-008 đã biết) |
| 6 | Nhật ký | PASS, trừ BUG-008 và trường hợp DB bị khóa lâu |
| 7 | Từ chối mặc định, nâng cấp, seeder | PASS |
| 8 | Giao diện | PASS |

## 2. Phát hiện

### S-01 · Thấp hiện tại, có thể thành Trung bình · Khóa tạm làm mất tác dụng chốt quản trị gốc cuối cùng

**Vị trí:** `AdministrationStore.HasRoot()`, dùng trong `SaveGrants` và `SaveMatrix` (`src/server/ELMS.Api/Infrastructure/Administration.cs`). Mã làm đúng định nghĩa ở tài liệu 24 mục 3A.2, nên đây là lỗi thiết kế.

**Cơ chế:** tài khoản đang bị khóa không được tính là quản trị gốc. Khi gốc duy nhất bị khóa, số gốc trước lệnh bằng 0, nên điều kiện "trước có thì sau phải còn" bị bỏ qua.

**Tái hiện** (`node t.cjs root`):
1. Dùng gốc duy nhất demo.admin. Tạo thẳng trong DB hai người thao tác toàn cục:
   - P có grant.read, grant.update và D đủ 11 khóa (hồ sơ C18).
   - Q có permission.read, permission.update và D đủ 11 khóa (hồ sơ C19).
2. Khi chưa khóa, bốn lệnh phá gốc đều nhận 409 `last_global_admin` và DB giữ nguyên.
3. Người ngoài đăng nhập sai demo.admin 5 lần. Phiên đang mở của demo.admin nhận 401.
4. P gỡ vai trò của demo.admin nhận **204**, còn 0 gốc. Sau khi hết khóa, demo.admin đăng nhập được nhưng có 0/11 quyền.
5. Tương tự, Q bỏ grant.update khỏi vai trò gốc nhận **204**, còn 0 gốc. Q tự trả lại được.

**Vì sao xếp Thấp hiện tại:**
- Cần một người có D toàn cục đủ khóa nhưng không phải là gốc. API không cho sửa D, và seeder chỉ đặt D đủ khóa cho DemoGlobalAdmin, nên chưa tạo được P hoặc Q qua API.
- Đã thử 1.200 lệnh ngẫu nhiên xuất phát đúng từ seeder, chỉ đổi quyền qua API, kèm 313 lần khóa tạm. Có 64 lệnh được gửi khi mọi gốc đang bị khóa. Số lần mất gốc là 0.

**Khắc phục:** giữ quy tắc hiện có và thêm quy tắc thứ hai. Nếu trước lệnh còn gốc khi không xét khóa, thì sau lệnh cũng phải còn. Có thể cho `HasRoot` trả ba mức: 2 là còn gốc không bị khóa, 1 là chỉ còn gốc đang bị khóa, 0 là không còn. Từ chối khi mức sau thấp hơn mức trước.

Đã thử cách này trên bản sao `sec10c\fix`: cả hai ca chuyển thành 409 `last_global_admin`, các ca còn lại vẫn đạt, mã thoát 0.

**Hạn xử lý:** nên sửa ngay vì thay đổi nhỏ. Bắt buộc trước 010B.2, 010D.2 hoặc trước khi thêm bất kỳ vai trò nào có khóa ủy nhiệm. Cần sửa cả định nghĩa ở 3A.2 và thêm ca tự động.

### S-02 · Khuyến nghị · Người có D tự hưởng quyền qua tài khoản phụ

**Đo được:**
- demo.admin.a gọi trực tiếp edit-version nhận 403, tự cấp nhận 403 `self_grant`.
- Người này tạo tài khoản phụ, cấp branch.update tại A, đăng nhập bằng tài khoản phụ và đổi được tên A (204).
- Mọi thử vượt phạm vi đều bị chặn: edit-version của B nhận 404. Cấp {A, B}, cấp Global và cấp DemoGlobalAdmin đều nhận 403.
- Khi demo.admin.a bị gỡ quyền, **tài khoản phụ vẫn giữ quyền**.

**Kết luận: chấp nhận được.** Quyền không vượt E ∪ D, đúng hệ quả đã ghi ở 3A.2. Nhật ký truy được cả chuỗi: tạo và cấp bởi demo.admin.a, đổi tên bởi tài khoản phụ.

**Điều kiện:**
- Coi việc cấp D(k) tương đương cấp k, và ghi rõ điều này trong hướng dẫn vận hành.
- Khi thu hồi một quản trị viên, phải rà các tài khoản và lần cấp do người đó tạo. 120A nên có bộ lọc theo tác nhân.
- Với nghiệp vụ cần tách nhiệm vụ như duyệt chi hoặc kho, không dựa vào E và D tách nhau. Cần quy tắc riêng.

### S-03 · Khuyến nghị · Quản trị ngang quyền gỡ lẫn nhau

- **Chấp nhận được cho demo.** Hai gốc gỡ nhau cùng lúc 13 vòng: mỗi vòng một lệnh 204, một lệnh 403, luôn còn đúng một gốc.
- Rủi ro còn lại: một tài khoản gốc bị chiếm có thể gỡ mọi gốc khác. Nhật ký có ghi nhưng không ai được báo.
- Trước khi dùng thật: có ít nhất hai gốc, cảnh báo khi quyền gốc đổi, và quy trình khôi phục ngoài hệ thống.

### S-04 · Khuyến nghị · Người tạo tài khoản biết mật khẩu ban đầu

- demo.admin.a tạo tài khoản, sau đó demo.admin cấp cho nó quyền toàn cục. Mật khẩu ban đầu vẫn đăng nhập được và có 11/11 quyền. Không có bước buộc đổi mật khẩu.
- Phù hợp với giới hạn demo đã duyệt. Trước khi dùng thật cần buộc đổi mật khẩu ở lần đăng nhập đầu. Trước mắt, không cấp quyền cao cho tài khoản do người khác đặt mật khẩu.

### S-05 · Thông tin · DB bị khóa ghi kéo dài

- Giữ khóa ghi: lệnh ghi trả 500 `server_error` sau khoảng 10,8 giây, lượt GET bị từ chối trả 500 sau 5,7 giây. GET hợp lệ vẫn trả 200 trong 0,5 giây.
- Dữ liệu giữ nguyên và không lộ gì, nhưng **không có dòng nhật ký nào trong DB**. Log ứng dụng có 3 dòng lỗi kèm mã đối chiếu cho ba lệnh ghi.
- Nên gộp vào ISSUE-012 và ISSUE-014.

### S-06 · Thông tin · Thông tin lộ theo thiết kế

- Người có user.create biết được tên đăng nhập đã tồn tại ở chi nhánh khác qua 409 `user_name_taken`. Có giới hạn 30 lệnh/phút và có nhật ký.
- Người chỉ quản trị chi nhánh thấy mã, tên và khóa của mọi vai trò họ cấp được, dù không có role.read. Không đặt thông tin nhạy cảm vào tên vai trò.
- Người ngoài có thể khóa tạm demo.admin bằng 5 lần đăng nhập sai, khiến phiên đang mở nhận 401. Hành vi này có từ trước, cần xử lý trước khi mở ra mạng.

### BUG-008 (đã biết)

Tái hiện cho lệnh quản trị: 10 lệnh gửi rồi ngắt ngay khi đã quá giới hạn, thêm 0 dòng nhật ký. Chưa xác nhận được bao nhiêu lệnh đã tới ứng dụng. Khi sửa BUG-008 cần gồm cả `admin-write`.

## 3. Bằng chứng chi tiết

**Bất biến E ∪ D.** Mô hình viết riêng theo 3A.2. Quyền thực tế được đọc thẳng từ DB sau từng lệnh.

| Hạt giống | Lệnh | Lệnh đổi quyền | Lệch mã trả về | Lệch dữ liệu | Vi phạm | Tài khoản phụ thành người thao tác |
|---|---|---|---|---|---|---|
| 101 | 1.792 | 225 | 0 | 0 | 0 | 9 |
| 202 | 1.792 | 265 | 0 | 0 | 0 | 15 |
| 303 | 1.792 | 182 | 0 | 0 | 0 | 7 |
| 7 và 88, từ seeder | 1.200 | không đếm | không so | không so | 0 | có |

- Ở ba hạt giống đầu, mỗi lệnh có đúng một dòng nhật ký đúng tác nhân. Lệnh gửi nội dung giống hiện trạng không ghi, đúng 3A.6.
- Đối chứng: bản đột biến bỏ khóa ủy nhiệm khỏi `Controls` bị bộ thử phát hiện (mong 403 `target_exceeds_authority`, nhận 204), mã thoát 2.

**Quản trị gốc.** Gỡ vai trò song song với sửa ma trận 12 vòng: mỗi vòng một lệnh 204, một lệnh 409, không mất gốc.

**Lộ dữ liệu.**
- Tám nhóm yêu cầu tới đích lạ, đích ngoài phạm vi và ID sai dạng cho kết quả giống hệt nhau, trừ traceId và Date.
- hiddenGrants báo true mà không trả ID chi nhánh B.
- Người không có quyền nhận 403 ở cả 14 đường dẫn, trước khi xét hình thức.
- Thời gian GET, trung vị 80 lượt: đích của B so với đích không tồn tại là 43,6 và 42,7 ms (vai trò), 43,8 và 43,5 ms (chi tiết), 41,9 và 42,9 ms (edit-version). Không thấy khác biệt có ý nghĩa.
- Thời gian POST /users, trung vị 9 lượt: không quyền 39 ms, mật khẩu yếu 41 ms, ngoài phạm vi 141 ms, trùng tên 159 ms, tạo mới 130 ms. Bước băm chỉ chạy khi người gọi có user.create. Các khác biệt này đã thể hiện qua mã lỗi nên không lộ thêm.
- Thông báo lỗi không chứa chi tiết nội bộ.

**Thu hồi và cạnh tranh.**
- 15 vòng gồm gỡ vai trò, bỏ khóa khỏi ma trận, thu hồi phiên, ngừng làm việc và đổi mật khẩu. Không lệnh nào gửi sau khi thu hồi được chấp nhận.
- 8 lệnh song song cùng version, 12 vòng: mỗi vòng nhiều nhất một thay đổi được ghi.
- Tạo trùng tên đăng nhập hoặc mã vai trò song song: đúng một lệnh 201, bảy lệnh 409.
- Ngắt sớm 56 lệnh: máy chủ nhận 40, có 40 dòng nhật ký. 11 lần cấp có nhật ký khớp 11 lần cấp trong DB.
- `admin-write`: lệnh 1–30 không bị 429, lệnh 31–34 bị 429 dù đổi phiên và đổi loại lệnh. Người khác không bị ảnh hưởng.

**Nhật ký.**
- 22 ca gồm 400, 401, 403, 404, 409, 413 và 415: mỗi ca đúng một dòng, đúng tác nhân. Dòng từ chối có ChangesJson và BranchId rỗng.
- Tên đăng nhập không xuất hiện trong Summary và ChangesJson.
- Gây lỗi ghi nhật ký thành công cho cả sáu lệnh: đều trả 500, dữ liệu hoàn tác, có 6 dòng 500.
- Quét mật khẩu, token và khóa ký trong DB, WAL và log API: 0 lần trùng ở mọi bộ thử chạy trọn vẹn.

**Nâng cấp và seeder.**
- DB tạo bằng mã `26957bf`, thêm dữ liệu bất thường, rồi nâng cấp: 10 tài khoản giữ nguyên quyền, 70 lượt gọi API quản trị đều nhận 403.
- Thiếu dòng phạm vi hoặc giá trị 0, 9, -1, 'Global': đều nhận 403, không có lỗi 500.
- Production (hai tổ hợp cờ) và Staging: 0 tài khoản. Development có cờ admin mà thiếu ELMS_SEED_DEMO: dừng khởi động. Tắt cờ admin: 8 tài khoản. Bật: 10 tài khoản.

**Giao diện trên Edge.**
- Mã độc trong tên vai trò và tên chi nhánh chỉ hiện dạng chữ ở 9 màn hình.
- Ô mật khẩu dùng `new-password`, bị xóa khi gửi, khi lỗi, khi rời trang và khi thành công. Không có gì trong bộ nhớ trình duyệt, URL hoặc console.
- Phản hồi cũ đến sau khi đổi người dùng không hiển thị. Mất quyền hoặc mất phiên thì dữ liệu cũ bị xóa.

## 4. Lệnh và mã thoát

Chạy tại `D:\CLAUDE\elms-verify\sec10c`, log ở thư mục con `r2`. `run.sh` gọi Node 22.13.0.

| Giờ kết thúc | Lệnh | Mã thoát |
|---|---|---|
| 21:14 | `dotnet build <new, old, mut>/src/server/ELMS.Api -c Release --no-incremental -m:1 -p:UseAppHost=false` | 0, 0, 0 |
| 21:14 | `ng build` trong `new/src/web` | 0 |
| 21:15:11 | `m.cjs` | 0 |
| 21:15:19 | `t.cjs self` | 0 |
| 21:15:46 | `t.cjs root` | **1**, hai ca của S-01 |
| 21:16:48 | `t.cjs leak` | 0 |
| 21:17:31 | `t.cjs audit` | 0 |
| 21:18:16 | `t.cjs race` | 0 |
| 21:19:00 | `ui.cjs` | 0 |
| 21:36–21:37 | `fuzz.cjs 101 4 1`, `202 4 1`, `303 4 1` | 0, 0, 0 |
| trước 21:26 | `fuzz.cjs 101 4 1` trên bản đột biến | 2, đúng mong đợi |
| 21:39:25 | `t.cjs root` trên bản sao đã vá | 0 |
| 21:41:00, 21:42:23 | `seed.cjs 7 600`, `seed.cjs 88 600` | 0, 0 |

**Lượt không tính là đạt:**
- `seed.cjs 7 900` hết giờ, mã thoát 124.
- `seed.cjs 7 600` lần đầu, mã thoát 1: vi phạm 0 nhưng 38 lệnh bị 429 do bộ thử gửi quá nhanh. Đã sửa nhịp gửi và chạy lại.
- `t.cjs root` trên thư mục `fix` lần đầu, mã thoát 1: bản vá chưa được áp dụng, nên đó thực chất là mã gốc và lặp lại đúng S-01.

## 5. Phần chưa kiểm

- Không chạy lại `dotnet test`, kiểm thử đơn vị web và E2E của dự án. Phần này thuộc QA và QC.
- Không thử nâng cấp trên bản sao 7 DB demo gốc. Chỉ thử trên DB tạo bằng mã cũ. Lượt này không mở 7 DB gốc.
- Production và Staging chỉ thử việc tạo dữ liệu, chưa thử HTTPS hoặc proxy.
- Chỉ thử trên Edge. Chưa đo thời gian phản hồi qua mạng thật hoặc với cỡ mẫu lớn.
- Trong bộ thử từ seeder, khóa tạm được ghi thẳng `LockoutEnd` vào DB. Bộ `root` dùng đăng nhập sai thật.
- Hiệu lực của Assigned và Customer chờ F09, F13. Lệnh khóa quản trị và nghỉ việc chờ 010B.2, 010D.2.

## 6. Đề nghị PM

1. Tạo mục theo dõi S-01, giao Architect sửa định nghĩa ở 3A.2 và Dev sửa `HasRoot`. Nếu sửa ngay trong lát này thì mã băm đổi: Security chỉ cần chạy lại `t.cjs root` và một lượt `seed.cjs`.
2. Ghi S-02, S-03, S-04 thành điều kiện trước khi dùng dữ liệu thật. Gộp S-05 vào ISSUE-012 và ISSUE-014.
3. Mở rộng phạm vi BUG-008 sang `admin-write`.

Không sửa tệp dự án, không commit, không push. Không còn tiến trình dotnet hoặc node nào do lượt này khởi động. Tiến độ từng mục ở `D:\CLAUDE\elms-verify\sec10c\TIEN_DO.md`, bản vá thử ở `D:\CLAUDE\elms-verify\sec10c\patchfix.cjs`.
