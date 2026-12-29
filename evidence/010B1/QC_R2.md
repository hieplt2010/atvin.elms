# QC độc lập · ELMS-010B.1 · G6 lượt 2

**Verdict: PASS**, trong phạm vi AC-010B-01, TC-010B-01 và phần áp dụng của AC-IAM-01/02.

**Căn cứ chọn verdict:**
- Hai điểm bắt buộc của lượt 1 (QC-01, QC-02) đã sửa và khớp mã thật.
- Mọi dòng trong bảng hợp đồng docs/24 đều có kết quả chạy khớp.
- Các ca thử Bug003 và Bug006 thất bại ở đúng khẳng định khi bỏ phần sửa.
- Không còn phát hiện bắt buộc. Các điểm mới đều mức thấp.

G6 PASS không thay cho G5, G7 và chưa đủ để đóng Work Item (mục 6).

- Bản xét: `b9e9ad3` cộng thay đổi chưa commit.
- Thời gian: 29/12/2026, 09:55:56–10:25:33 UTC+07.
- Bản sao: `D:\CLAUDE\elms-verify\qc`. SHA-256 của 79 tệp src và docs khớp dự án khi bắt đầu và khi kết thúc.

**Sự cố ổ đĩa.** Bản sao đầu của tôi trên ổ C chưa cho kết quả nào thì hết chỗ. Mọi kết quả dưới đây chạy sau 10:10 trên ổ D. Log không có lỗi hết dung lượng. Trên ổ C tôi chỉ xóa `qc\r2` và `qc\repo` do tôi tạo.

## 1. Lệnh và kết quả

| Giờ +07 | Lệnh | Exit | Kết quả |
|---|---|---|---|
| 10:10 | `dotnet restore ELMS.slnx --locked-mode` | 0 | Đạt |
| 10:10 | `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi |
| 10:11:15–10:12:41 | `dotnet test ELMS.slnx -c Release --no-build` | 0 | 21/21 |
| 10:13:04–10:25:12 | `mut.ps1`, các đột biến ở mục 4 | Xem mục 4 | |
| 10:19:11–10:19:43 | `node contract.mjs`: tiến trình API Release thật, cổng ngẫu nhiên, DB tạm | 0 | Mọi kiểm tra đạt, 0 FAIL |
| từ 10:20:23 | `npm.cmd run lint`, `npm.cmd test` | 0, 0 | Đạt, 9/9 |
| trước 10:23:12 | `npm.cmd test` với đột biến BUG-005 | 1 | 2 ca thất bại, 7 đạt |
| 10:23:11 | Kiểm tra liên kết Markdown và tên ca thử | 0 | 287 liên kết, 0 hỏng. 10/10 tên ca có thật |

Script và log nằm trong `D:\CLAUDE\elms-verify\qc`.

## 2. Hợp đồng docs/24 so với mã

| Dòng hợp đồng | Mã (Program.cs, trừ khi ghi khác) | Quan sát |
|---|---|---|
| 204, thu hồi mọi phiên | Infrastructure/Sessions.cs:77–85 | 204, một dòng `auth.password.changed`, 0 phiên sống |
| 400: required, too_long, mismatch, unchanged | Application/Sessions.cs:12–20 | Đúng code cả bốn |
| 400: invalid, policy | Infrastructure/Sessions.cs:74–75 | Đúng code cả hai |
| 400 `invalid_request` | Dòng 86 và kiểm tra query | JSON hỏng, trường thừa, query thừa: đúng |
| 401 `session_invalid` | JwtBearer | Đúng |
| 409 `password_conflict` | Infrastructure/Sessions.cs:72–73 | Đúng, qua ca tự động có mô phỏng xung đột |
| 413, 415 `invalid_request` | Giới hạn 16.384 byte ở dòng 88 | Thân khoảng 17.000 byte trả 413, `text/plain` trả 415 |
| 429 `too_many_attempts` | Dòng 81–83 | Lượt thứ 6 bị chặn |
| 500 `server_error`, hoàn tác | Khối catch | Đúng, phiên cũ vẫn 200 |
| Ghi từ chối khi ngắt sớm | AuditLimit 5 giây | Ngắt ở 15, 30, 50, 70, 100 ms: 5/5 dòng 400 |

Trong lượt chạy `contract.mjs`, mỗi lỗi 400, 401, 413, 415, 429 và 500 đều là Problem Details, có traceId, `no-store` và đúng một dòng `auth.password.denied` cùng mã trạng thái.

Cũng qua `contract.mjs`, 5 lần đăng nhập sai bị ngắt kết nối làm tài khoản bị khóa và để lại đủ 5 dòng nhật ký.

docs/07 (mục Auth) và docs/08 (bảng màn hình) đã có đúng mục mới.

## 3. Trạng thái QC-01 đến QC-08

| Mã | Trạng thái | Căn cứ |
|---|---|---|
| QC-01 | **Đóng** | Mục 2 |
| QC-02 | **Đóng** | M1.md có 6 dòng truy vết. Ca thử có thật và khớp AC. Phần N/A có lý do hợp lệ: endpoint không đọc danh sách hay tài nguyên theo phạm vi |
| QC-03 | Mở, không chặn | PM lưu kết quả từng ca E2E từ QA lượt 2 |
| QC-04 | **Đóng** | Ca Bug006 bắt đột biến 8/8. Nhánh 409 đã có ca riêng |
| QC-05 | Đóng một phần | ISSUE-008 đã sửa. Phần còn lại thuộc bước đóng |
| QC-06 | **Đóng** | Thông báo riêng cho 409, có ca thử |
| QC-07 | **Đóng** | Đã bỏ `maxlength`, báo lỗi trước khi gửi, có ca thử trên jsdom |
| QC-08 | Đóng một phần | docs/08 đã sửa. README gốc chưa nhắc chức năng này, khuyến nghị |

## 4. Thử đột biến

| Phần bị bỏ | Kết quả | Thất bại tại |
|---|---|---|
| So sánh SecurityStamp trong Sessions.Login | Bug006 FAIL 8/8 | PasswordTests.cs:275, nhận 200 thay vì 401 |
| Khôi phục mã gốc | Bug006 PASS 8/8 | — |
| Toàn bộ Program.cs về bản cũ | Cả ba ca Bug003 FAIL, 2/2 lượt | Dòng 190, 214, 255: thiếu dòng nhật ký |
| Đăng nhập dùng lại tín hiệu hủy của kết nối | Ca đăng nhập FAIL | Dòng 197 |
| Nhật ký đăng nhập dùng tín hiệu hủy | Ca đăng nhập FAIL | Dòng 190 |
| Nhật ký từ chối dùng tín hiệu hủy | Ca đổi mật khẩu FAIL | Dòng 214 |
| Nhận diện theo tên endpoint | Ca 415 FAIL | Dòng 255 |
| Bộ lọc catch cũ | Ca đổi mật khẩu FAIL | Dòng 228 |
| Lệnh đổi dùng tín hiệu hủy | Ca đổi mật khẩu FAIL | Dòng 236 |
| Nhánh 409 | Ca Conflicting FAIL | Nhận 400 thay vì 409 |
| Chốt `denialSaved` chống ghi trùng | **Không bị bắt**, 3/3 vẫn đạt | Xem QC-09 |
| BUG-005: khôi phục `maxlength` và thông báo cũ | 2 ca BUG-005 FAIL | Ca 409 tại change-password.spec.ts:109. Chưa đọc riêng dòng lỗi của ca `maxlength` |

Các dòng không ghi số lượt là chạy một lần.

## 5. Soát thay đổi

- **Phạm vi:** đúng BUG-003 đến BUG-006. Không đổi csproj, package.json, tệp khóa, migration hoặc lược đồ.
- **Móc thử:** `PasswordProbe` và `ProbeHasher` chỉ nằm trong ELMS.Tests/ApiFactory.cs. Mã sản phẩm không có điểm chèn.
- **Bí mật:** không thấy mật khẩu hoặc token cố định trong diff.
- **Evidence của Dev:** các kết luận chính tái lập được (21/21, 9/9, ba ca Bug003 thất bại trên mã cũ, Bug006 bắt đột biến). Dev có khai lượt dùng sai bộ lọc và không tính là bằng chứng. Bảng đo ngắt kết nối 25 lượt của Dev tôi không lặp lại nguyên vẹn, chỉ thử một lượt ở mỗi mốc trên bản mới.

### Phát hiện mới

Không có phát hiện **bắt buộc**. Các điểm sau là **khuyến nghị**, mức thấp:

| Mã | Phát hiện | Đề nghị |
|---|---|---|
| QC-09 | Không ca nào chứng minh tác dụng của chốt `denialSaved` | Thêm ca lỗi phát sinh sau khi nhật ký từ chối đã lưu |
| QC-10 | M1.md ghi 413 ở dòng AC-IAM-02 nhưng không ca nào trong dòng đó thử 413. Hành vi đã đạt khi chạy tiến trình thật | Ghi bằng chứng chạy thật hoặc thêm ca Kestrel |
| QC-11 | Đăng nhập sai Content-Type trả 415 và không có dòng nhật ký. Mật khẩu không được kiểm tra. BUG-003 mô tả chung nên dễ hiểu là đã sửa cả đăng nhập | Ghi rõ BUG-003 chỉ sửa 415 cho đổi mật khẩu. PM và Security quyết định phần đăng nhập |
| QC-12 | README server nói khi ngắt kết nối luôn "ghi đúng một dòng" cho cả đăng nhập. Theo mã, nếu đăng nhập vừa bị ngắt vừa gặp lỗi máy chủ thì khối catch bỏ qua. Chưa tái hiện | Giới hạn câu này vào trường hợp không có lỗi máy chủ |
| QC-13 | M1.md nói tên ca lấy từ ba tệp, nhưng ScopeMatrixAndQueries nằm trong ApiTests.cs. Mục 1 của TAKEOVER_AUDIT còn ghi "6 điểm lệch" dù bảng đã thêm TA-08, TA-09 | Sửa câu chữ |

## 6. Việc của bước đóng

Các việc này **không chặn G6**, nhưng phải xong trước khi đóng Work Item:
- Cập nhật STATUS, BACKLOG, AGENT_CHECKLIST, HANDOFF, OPEN-02 và trạng thái BUG-003 đến BUG-006 sau khi đủ ba verdict.
- M1.md: cột bằng chứng còn trỏ tới báo cáo lượt 1. Dòng Bug006 và 409 đang trỏ tới QC-04, vốn là mô tả thiếu sót. Cần thêm liên kết lượt 2.
- Lưu kết quả từng ca E2E (QC-03).
- SOURCE_SHA256.txt không còn khớp mã mới. HANDOFF nên bỏ bước đối chiếu này (TA-01).
- Các thay đổi chưa commit.

## 7. Chưa kiểm tra

- Không chạy Playwright, Start-Demo.ps1 hoặc Test-Restart.ps1. E2E lượt 2 thuộc QA.
- Chưa thử dán mật khẩu quá dài trên trình duyệt thật.
- Xung đột 409 chỉ được mô phỏng trên cùng kết nối, chưa thấy phát sinh tự nhiên.
- Không xét G5, G7, tải lớn, sao lưu và khôi phục.

**Dòng cho AGENT_CHECKLIST:** QC · Kiểm tra lại truy vết và BUG-003 đến BUG-006 · Hoàn tất lượt 29/12/2026 10:25:33 +07 · G6 PASS lượt 2 · QC-03, QC-05, QC-08 còn phần không chặn, QC-09 đến QC-13 khuyến nghị.
