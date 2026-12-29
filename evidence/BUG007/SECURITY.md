# G7 · BUG-007 (gốc ELMS-010A, AC-M1-11)

**Verdict: PASS. N-03 đóng.** Mọi yêu cầu máy chủ đã nhận trong phép đo ngắt kết nối đều có đúng một dòng nhật ký. Không thấy lộ dữ liệu hay vượt quyền. Có 1 phát hiện mới mức Thấp (N-05) và 1 mức Thông tin (N-06), không chặn G7.

Security độc lập, 29/12/2026, 11:37–11:56 UTC+07. Không sửa dự án.

## Điều kiện đo

- Mã mới chép từ dự án, khớp từng tệp trước khi build và sau khi đo. Mã cũ lấy từ a19929c. Tôi tự build cả hai.
- SHA-256 `ELMS.Api.dll`: mới a372d753…, cũ c4af9e69….
- DB, log, TEMP/TMP nằm trong `D:\CLAUDE\elms-verify\sec7`, cổng ngẫu nhiên.
- QA và QC có thể chạy cùng lúc, nên độ trễ chỉ để so tương đối.

## 1. Đo lại N-03

Mỗi ô gửi 40 yêu cầu, ngắt sau 0–5 ms tính từ lúc gửi. "Nhận" là số dòng bắt đầu yêu cầu trong log khung ASP.NET Core. Phần chênh giữa 40 và "nhận" là yêu cầu máy chủ chưa nhận, chỉ gặp với RST.

| Tình huống | Mới, FIN: nhận → nhật ký | Mới, RST | Cũ, FIN | Cũ, RST |
|---|---|---|---|---|
| 403 danh sách | 40 → 40 | 32 → 32 | 40 → 0 | 28 → 0 |
| 403 chi tiết | 40 → 40 | 28 → 28 | 40 → 0 | 34 → 0 |
| 404 ngoài phạm vi | 40 → 40 | 22 → 22 | 40 → 0 | 32 → 0 |
| Đăng xuất | 40 → 40, thu hồi 40 | 27 → 27, thu hồi 27 | 40 → 0, thu hồi 0 | 30 → 0, thu hồi 0 |

Không trùng traceId.

**Ảnh hưởng thực tế rộng hơn N-03 ban đầu:** ở mã cũ, đăng xuất bị ngắt sớm còn để phiên sống tới hết hạn 15 phút. Bản sửa đã khắc phục.

**Kiểm thử của Dev có tác dụng:** ghép `AbortTests.cs` vào mã cũ thì 5/7 ca thất bại. Hai ca còn lại kiểm hành vi hủy danh sách vốn không đổi.

## 2. Phân quyền

Mỗi kiểu thu hồi chạy 20 vòng, thu hồi giữa loạt yêu cầu đang chạy.

| Thu hồi | Gửi sau khi thu hồi xong | Còn thấy chi nhánh A | Từ chối → nhật ký |
|---|---|---|---|
| Phân công chi nhánh | 80 | 0 | 143 → 143 |
| Vai trò | 80 | 0 | 266 → 266 |
| Phiên | 80 | 0 | 157 → 157 |
| Ngừng tài khoản | 80 | 0 | 225 → 225 |

- Yêu cầu gửi trước lúc thu hồi có thể vẫn trả dữ liệu theo quyền đọc lúc đó. Thứ tự đọc quyền rồi đọc dữ liệu không đổi so với mã cũ.
- **Dò ID chi nhánh B từ tài khoản A:** ID của B, ID không tồn tại và chuỗi không phải GUID cho cùng một dạng 404 (mã, tiêu đề, thân, độ dài, trừ Date và traceId). Trung vị thời gian 28,9 và 28,6 ms, 150 mẫu mỗi loại, không thấy khác biệt.
- Tài khoản customer nhận cùng một dạng 403 cho mọi ID.
- Danh sách của A tìm `DEMO-B`: 0 kết quả, tổng 0.
- Client nửa đóng kết nối nhận 0 byte.

## 3. Rủi ro do bản sửa: ngập GET rồi ngắt

Gửi 2.000 yêu cầu ở nhịp mục tiêu 300/giây rồi ngắt. Người bị ảnh hưởng dùng tài khoản khác. Hai số là hai lượt đo.

| Tình huống | Bản | Đăng nhập chậm nhất | `/users/me` chậm nhất | Dòng nhật ký cuối sau | Nhật ký từ chối |
|---|---|---|---|---|---|
| A dò B | Mới | 9,9 / 12,6 giây | 7,9 / 12,0 giây | 18,4 / 21,5 giây | 852 / 1.021 |
| | Cũ | 5,7 / 5,7 giây | 6,3 / 4,5 giây | 7,5 / 12,1 giây | 276 / 444 |
| Customer 403 | Mới | 11,0 / 8,7 giây | 8,8 / 8,6 giây | 18,5 / 18,2 giây | 1.097 / 857 |
| | Cũ | 4,8 / 1,2 giây | 4,7 / 1,0 giây | 7,1 / 7,2 giây | 307 / 197 |
| Danh sách được phép | Mới | 6,1 / 9,0 giây | 4,0 / 7,3 giây | – | 0 / 0 |
| | Cũ | 4,4 / 2,9 giây | 4,3 / 3,3 giây | – | 16 / 0 (chưa rõ nguồn 16 dòng) |

- **RAM:** cao nhất 213 MB ở bản mới, 218 MB ở bản cũ. Không tăng.
- **Ngập bằng cách giữ kết nối** (40 luồng): hai bản tương đương, 36–40 giây, mỗi bản ghi đủ 2.000 dòng. Vì vậy bản sửa không tạo khả năng ghi nhật ký hàng loạt mới, chỉ bỏ "giảm giá" khi kẻ gửi ngắt sớm.
- Ở cả hai bản có lúc kết nối mới bị từ chối. Máy chủ phục vụ lại sau mỗi đợt, không treo.
- Danh sách được phép vẫn hủy theo kết nối. Bản mới chậm hơn ở cả hai lượt, nhưng dao động lớn nên chưa kết luận do mã.

## 4. Đăng xuất

| Ca | Kết quả |
|---|---|
| 5 lệnh đồng thời cùng phiên, 20 phiên | Mỗi phiên đúng một 204, còn lại 401. Nhật ký 20, thu hồi 20 |
| Nhật ký ghi lỗi, giữ và ngắt kết nối | 500 khi giữ. Thu hồi 0/7, hoàn tác đủ |
| Giết tiến trình giữa 40 đăng xuất, 6 lần | Thu hồi = nhật ký: 2, 3, 6, 10, 15, 20 |
| Đua với đổi mật khẩu, 5 lần | Phiên luôn 401, mật khẩu hiện hành luôn đúng |
| DB bị khóa ghi | 500 sau khoảng 5,4 giây. Không thu hồi, không nhật ký |

## Phát hiện mới

**N-05 · Thấp · GET bị từ chối rồi ngắt nay tốn trọn chi phí ghi DB**
- Điều kiện: cần tài khoản hợp lệ. Người dùng khác chờ lâu hơn khoảng 2 lần khi dò B, nhiều hơn ở ca customer 403.
- Quan hệ: là phần mở rộng của **R-03** (yêu cầu bị từ chối ghi DB không giới hạn). Khác **ISSUE-013**, vốn là hàng đợi đăng nhập theo tên; hai lỗi không dùng chung cơ chế nhưng cùng tranh tài nguyên máy chủ.
- Đề nghị: gộp vào R-03. Thêm giới hạn tần suất theo tài khoản cho nhóm API đã xác thực, trước khi mở ra ngoài máy cục bộ. Không quay lại cách hủy theo kết nối.
- Kiểm tra lại: ngập như trên thì nhận 429, và phần 429 không ghi DB từng dòng.

**N-06 · Thông tin · Thiếu dòng lỗi kèm traceId khi vừa ngắt vừa ghi nhật ký lỗi**
- Vị trí: điều kiện `catch` trong middleware đầu của `Program.cs`, có từ trước BUG-007. Với đường dẫn khác đổi mật khẩu, khi client đã ngắt thì dòng "Lỗi … tại {Trace}" không được ghi.
- Trong Development vẫn thấy lỗi SQL và lỗi chưa xử lý từ khung. Production chưa đo.
- Đề nghị: ghi dòng này cả khi đã ngắt, trừ lỗi hủy thông thường.

Câu "mọi từ chối 403 hoặc 404 đều có dòng AccessDenied" trong README máy chủ đúng khi DB ghi được. Nên thêm ngoại lệ DB lỗi hoặc bị khóa quá 5 giây.

## Lệnh

`bash run.sh <moi|cu> <phần>` gọi `node g7.cjs`, trong `D:\CLAUDE\elms-verify\sec7`. Node 22.13.0, .NET SDK 10.0.401.

| Lệnh | Giờ +07 | Exit |
|---|---|---|
| `dotnet build ELMS.slnx -c Release --no-restore -m:1`, hai bản | xong 11:37:45 | 0, 0 (0 lỗi, 0 cảnh báo) |
| `moi abort` | 11:40:11–11:41:03 | 0 |
| `cu abort` | 11:40:12–11:41:00 | 1, đối chứng thất bại như dự kiến |
| `moi logout` | 11:40:13–11:40:57 | 0. Ca giết tiến trình ở lượt này chưa rơi vào giữa, thay bằng `kill` |
| `moi kill` | 11:43:04–11:43:29 | 0 |
| `moi flood`, `cu flood`, bản script đầu | sau 11:43:29 | 1, 1: script dừng vì kết nối bị từ chối. Đã đổi sang nhịp gửi cố định |
| `moi flood` | 11:43:59–11:45:37, 11:48:24–11:50:09 | 0, 0 |
| `cu flood` | 11:45:38–11:47:03, 11:46:59–11:48:23 | 0, 0. Hai lượt chồng nhau 4 giây |
| `moi authz` | 11:50:10–11:51:32 | 0. Lượt trước lúc 11:40:12 cũng đạt, nhưng ít rơi vào giữa lúc xử lý hơn |
| `dotnet test -c Release --no-build`, mã mới | 11:51:49–11:52:25 | 0, Passed 28, Failed 0, Skipped 0 |
| `dotnet test --filter AbortTests`, mã cũ + kiểm thử mới | 11:52:25–11:56:04 | 1, Failed 5, Passed 2, như dự kiến |

Quét mật khẩu, token và khóa trong log và DB ở các lượt chạy xong: 0 lần trùng.

## Chưa kiểm

- HTTPS, proxy ngược, chế độ Production/Demo cho N-06.
- Ngắt đúng giữa hai truy vấn quyền qua HTTP thật: chỉ quét theo thời gian. Điểm ngắt chính xác do kiểm thử của Dev bao phủ.
- Thu hồi quyền kết hợp ngắt kết nối trong cùng một yêu cầu.
- Ngập từ nhiều máy, đĩa đầy, mất điện.
- Không quét lại gói phụ thuộc vì phạm vi không đổi phụ thuộc.

Script và log còn tại `D:\CLAUDE\elms-verify\sec7`. DB tạm đã xóa. `cu-flood1.log` và `moi-flood1.log` là lượt đầu của phép đo ngập.
