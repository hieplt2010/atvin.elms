# M1 · ELMS-002A · Dữ liệu và phiên sau khi khởi động lại

DevOps chạy [Test-Restart.ps1](../../scripts/Test-Restart.ps1) tại thư mục gốc ngày 28/12/2026, 15:12:15–15:12:35 +07. Windows x64, PowerShell 5.1, .NET 10 bản Debug đã build, Python 3.12.14 và SQLite 3.53.1. Mã thoát **0**. Kiểm tra nhanh đạt trong phạm vi [AC-M1-06, 10 và phần nhật ký của 11](../../docs/21_M1_REQUIREMENTS.md).

```powershell
powershell.exe -NoProfile -File .\scripts\Test-Restart.ps1
```

Mã SHA-256 của bản sao `ELMS.Api.dll` dùng cho cả hai tiến trình là `a4715bacf02ea482953b418ee207ff41ab4628d1ffede79f82bddb5e511fd14c`. Script dùng thư viện chuẩn Python từ môi trường Codex hoặc đường dẫn Python 3 truyền qua `-Python`. Không dùng DB có sẵn. Hai tiến trình cùng dùng tệp SQLite thử trong thư mục tạm, cùng khóa và mật khẩu sinh ngẫu nhiên trong bộ nhớ. Script chỉ kết thúc tiến trình API do nó khởi tạo và thu dọn thư mục thử riêng.

| Bước | Quan sát |
|---|---|
| Lần đầu trên 127.0.0.1 cổng 55052 | Đăng nhập hai lần đều HTTP 200. Phiên thứ nhất đọc đúng DEMO-A và DEMO-B với hai ID khác nhau, đăng xuất trả 204. Có 3 dòng nhật ký với tác nhân, thời gian và mã đối chiếu. |
| Chạy lại trên 127.0.0.1 cổng 58029 | Ba dòng nhật ký còn nguyên. Phiên đã đăng xuất đọc danh sách nhận 401. Phiên đối chứng chưa đăng xuất và lần đăng nhập mới đều đọc được đúng hai chi nhánh, ID theo từng mã không đổi. |
| Sau khi dừng API lần hai | Truy vấn SQLite chỉ đọc xác nhận bảng Branches có 2 dòng. Ba dòng nhật ký đầu không đổi, nối thêm AccessDenied 401 và Login 200. |

Kết quả cuối của lệnh là `PASS: persisted 3 audit rows, added AccessDenied 401 and Login 200, DB branches 2`. Phép thử này chưa kiểm tra giao diện hay khôi phục từ bản sao lưu. QA, QC và Security xét độc lập theo phạm vi được giao.
