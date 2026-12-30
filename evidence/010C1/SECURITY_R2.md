# G7 Security · ELMS-010C.1 · Lượt 2 · Kiểm tra lại BUG-009 (S-01)

**Verdict: PASS.** BUG-009 (S-01) đã khắc phục, đề nghị đóng. Còn một điểm cần đưa vào thiết kế 010B.2 (S-07). Các khuyến nghị S-02 đến S-06 của lượt 1 giữ nguyên.

- Thời gian: 29/12/2026, 21:50–21:59 (+07). Người kiểm: Security độc lập.
- `010C1-R2.sha256` khớp 77/77 lúc 21:50 và 77/77 lúc 21:59. Bản sao `sec10c\v2` khớp 37/37 tệp `src/server`.
- So với R1 chỉ có ba tệp đổi, đúng như PM nêu.
- Phiên công cụ bị ngắt sau khi các phép thử đã chạy. Cả sáu log đều trọn vẹn, có dòng kết thúc và mã thoát 0, nên không phải chạy lại phần nào.

## 1. Đọc phần đổi

`HasRoot` được thay bằng `RootLevel`, dùng ở cả `SaveGrants` và `SaveMatrix`:
- Mức 2: còn gốc không bị khóa. Mức 1: chỉ còn gốc đang bị khóa. Mức 0: không còn gốc.
- Lệnh bị từ chối khi mức sau thấp hơn mức trước. Hai lần tính nằm trong cùng giao dịch ghi.
- Người có Working = false không được tính ở mức nào.
- Khóa hết hạn giữa hai lần tính chỉ làm mức tăng, không tạo kẽ hở để mất gốc cuối.

Mã khớp quy tắc bổ sung ở tài liệu 24 mục 3A.2. Hai ca tự động mới dùng đăng nhập sai thật, phủ C18, C19, gốc đã nghỉ việc và hai gốc một bị khóa.

## 2. Kết quả

| Phần | Kết quả |
|---|---|
| Ca gốc của S-01, khóa bằng 5 lần đăng nhập sai thật | PASS. P gỡ vai trò và Q sửa ma trận đều nhận 409 `last_global_admin`. Hết khóa, demo.admin có 11/11 quyền |
| Hai gốc, một bị khóa thật | PASS. Gỡ gốc đang hoạt động và sửa ma trận chung: 409. Gỡ gốc bị khóa: 204 |
| Cả hai gốc bị khóa thật | PASS. Gỡ một: 204. Gỡ gốc cuối hoặc bỏ permission.update: 409 |
| Gốc Working = false | PASS. Không được tính là người thay thế, kể cả khi gốc còn lại bị khóa: 409. Gỡ chính gốc đã nghỉ: 204 |
| Khóa hết hạn giữa lệnh | PASS. 240 lệnh, 181 lệnh có lúc hết hạn nằm giữa khi gửi và khi nhận, cả 240 nhận 409 |
| Khóa thật tự hết hạn sau 5 phút | PASS. 9 lệnh trước và 13 lệnh sau lúc hết hạn đều nhận 409. demo.admin đăng nhập lại được |
| Gỡ hai gốc song song khi người ngoài đang khóa cả hai | PASS. 20 vòng, mỗi vòng một lệnh 204, một lệnh 409, luôn còn đúng một gốc |
| Hai gốc gỡ nhau song song | PASS. 13 vòng, mỗi vòng một lệnh 204, một lệnh 403, luôn còn đúng một gốc |
| Gỡ vai trò song song với sửa ma trận | PASS. 12 vòng, không mất gốc |
| `t.cjs race` | PASS. 15 vòng thu hồi giữa chừng, 0 lệnh gửi sau khi thu hồi được nhận. 8 lệnh cùng version và tạo trùng đều đúng |
| `seed.cjs`, hạt giống 9, từ seeder | PASS. 600 lệnh, 106 lệnh gửi khi mọi gốc bị khóa, 0 lần mất gốc, 0 vi phạm E ∪ D |
| `fuzz2.cjs`, hạt giống 404 | PASS. 1.792 lệnh, 165 lệnh đổi quyền, 0 lệch mã trả về, 0 lệch dữ liệu, 0 vi phạm E ∪ D, 0 sai nhật ký |
| Quét mật khẩu, token, khóa ký trong DB, WAL, log API | 0 lần trùng |

- Các ca gốc chạy song song nằm trong `t.cjs root`, không nằm trong `t.cjs race`. Tôi đã chạy cả hai.
- `fuzz2.cjs` là `fuzz.cjs` có mô hình bổ sung quy tắc thứ hai, vì mô hình cũ sẽ báo lệch sai. Hạt giống 404 không sinh ca nào chỉ do quy tắc này từ chối. Quy tắc đó được chứng minh bằng `t.cjs root`, `x.cjs` và `seed.cjs`.

## 3. Phát hiện mới

### S-07 · Thông tin, bắt buộc xử lý trong 010B.2 · Khóa vĩnh viễn được tính ngang khóa tạm

- **Tái hiện:** R2 là gốc mang `LockoutEnd` vĩnh viễn như demo.locked, R1 là gốc bị khóa tạm. P gỡ R1 nhận **204**. Gốc duy nhất còn lại là R2, không tự mở khóa được.
- **Vì sao chưa chặn G7:** lát này không có lệnh khóa vĩnh viễn, giá trị đó chỉ có ở demo.locked hoặc khi sửa thẳng DB. Cũng cần người thao tác kiểu P, hiện chưa tạo được qua API. Mã đúng với 3A.2 đang ghi.
- **Khắc phục khi làm 010B.2:** không tính tài khoản bị quản trị khóa ở mức 1. Tách trạng thái đó khỏi `LockoutEnd`, ví dụ bằng adminLocked, và thêm ca thử này.

## 4. Lệnh và mã thoát

Chạy tại `D:\CLAUDE\elms-verify\sec10c` qua `r3.sh`, sáu tiến trình đồng thời, log ở `r3`.

| Bắt đầu–kết thúc | Lệnh | Mã thoát |
|---|---|---|
| 21:50 | `dotnet build src/server/ELMS.Api -c Release -m:1 -p:UseAppHost=false` trong `v2`, 0 cảnh báo, 0 lỗi | 0 |
| 21:51:49–21:52:26 | `t.cjs root` | 0 |
| 21:51:50–21:52:38 | `t.cjs race` | 0 |
| 21:51:51–21:52:37 | `x.cjs two expire par` | 0 |
| 21:51:50–21:57:01 | `x.cjs real` | 0 |
| 21:51:48–21:54:26 | `seed.cjs 9 600` | 0 |
| 21:51:47–21:55:11 | `fuzz2.cjs 404 4 1` | 0 |

## 5. Phần chưa kiểm

- Không chạy lại `dotnet test`. Con số 59/59 là do PM báo.
- Không chạy lại các phần lộ dữ liệu, nhật ký, nâng cấp, seeder và giao diện vì mã liên quan không đổi. Dùng kết quả lượt 1.
- Ca khóa hết hạn giữa lệnh khóa thật một lần, sau đó đặt lại `LockoutEnd` trong DB để tạo nhiều thời điểm. `seed.cjs` cũng ghi thẳng `LockoutEnd`. Các ca còn lại dùng đăng nhập sai thật, trừ S-07.
- P, Q và gốc thứ hai được dựng thẳng trong DB thử.

Không sửa tệp dự án, không commit, không push. Không mở 7 DB gốc. Không còn tiến trình dotnet hoặc node đang chạy.
