# QC độc lập · BUG-007 (gốc ELMS-010A, AC-M1-11) · G6

**Verdict: PASS.** Không có phát hiện bắt buộc trong phạm vi PM chốt.

**Cần PM quyết định:** tôi xác nhận còn một đường mất nhật ký cùng nguyên nhân, nằm ngoài phạm vi BUG-007. Yêu cầu bị 429 rồi ngắt sớm không để lại dòng nào (QC7-01, mục 5).

- **Bản xét:** `a19929c` cộng thay đổi chưa commit và AbortTests.cs.
- **Thời gian:** 29/12/2026, 11:37–11:57 +07.
- **Bản sao:** `D:\CLAUDE\elms-verify\qc7\base`.
- **Hash trước (11:37:51):** 150 tệp, lệch 0.
- **Hash sau (11:57:29):** 150 tệp đó vẫn khớp. Dự án có thêm `evidence/BUG007/QA.md` và `SECURITY.md`. Tôi không đọc hai tệp này để giữ độc lập.

## 1. Lệnh và kết quả

| Giờ +07 | Lệnh | Exit | Kết quả |
|---|---|---|---|
| 11:37 | `dotnet restore ELMS.slnx --locked-mode` | 0 | Đạt |
| 11:37–11:38 | `dotnet build ELMS.slnx -c Release` rồi `-c Debug`, kèm `--no-restore -m:1` | 0, 0 | 0 cảnh báo, 0 lỗi |
| 11:38:04–11:38:42 | `dotnet test ELMS.slnx -c Release --no-build` | 0 | 28/28 |
| 11:39:55–11:40:49 | Cùng lệnh, `--filter FullyQualifiedName~SweepTests` (bộ rà của QC, chỉ ở bản sao) | 0 | Xem mục 4 |
| 11:40:55–11:47:48 | `mut7.ps1`, lọc Bug007 | Xem mục 3 | |
| 11:44:21–11:46:09 | `node rst.mjs`: Kestrel thật, cổng ngẫu nhiên, DB tạm, gửi RST | 0 | Xem mục 4 |
| 11:48:10–11:52:37 | Lặp ca Bug007 | 0 | 15/15 lượt, mỗi lượt 7/7 |
| 11:52:37–11:56:12 | Lặp khi ép tải 24 tiến trình trên 12 CPU | 0 | 2/2 lượt, mỗi lượt 7/7 |
| 11:56:12–11:57:15 | Toàn bộ kiểm thử | 0 | 3/3 lượt, mỗi lượt 28/28 |

Log không có lỗi hết dung lượng.

## 2. Mã so với phạm vi và docs 21, 22

- **Quyết định quyền:** `Decide` (Branches.cs:32–33) đọc vai trò và phân công với `CancellationToken.None`. List (dòng 43) và Detail (dòng 49) đều dùng hàm này.
- **404 ngoài phạm vi:** truy vấn chi tiết không hủy theo kết nối (Branches.cs:51).
- **Danh sách được phép:** vẫn dừng theo kết nối (Branches.cs:44).
- **Đăng xuất:** không hủy theo kết nối (Program.cs:205–207). Thu hồi và nhật ký vẫn chung một giao dịch (Infrastructure/Sessions.cs:103–112), đúng docs/22 dòng 24.
- **Lọc phạm vi:** `BranchReader.Allowed` không đổi. Vẫn 403 khi thiếu quyền và 404 khi ngoài phạm vi, đúng docs/22 dòng 50.
- **Không đổi:** Infrastructure, Domain, migration, csproj, tệp khóa, docs, src/web. Đường dẫn, tham số và khai báo mã trả về giữ nguyên.
- **Móc thử:** không có trong ELMS.Api. `SqlProbe` và tham số `configure` chỉ nằm trong ELMS.Tests.

## 3. Đột biến

| Điểm đột biến | Exit | Ca thất bại | Khẳng định |
|---|---|---|---|
| Đối chứng: nối lại token nhưng không dùng | 0 | Không, 7/7 đạt | — |
| ReadRoles dùng token kết nối | 1 | 403 danh sách và 403 chi tiết | AbortTests.cs:55, không có dòng |
| ReadAssignments dùng token kết nối | 1 | Ba ca 403 | Dòng 55 |
| Truy vấn Detail dùng token kết nối | 1 | Ca 404 | Dòng 55 |
| Logout dùng token kết nối | 1 | Ca đăng xuất | Dòng 68, phiên chưa thu hồi |
| List bỏ token | 1 | Cả hai ca danh sách | Dòng 82, không có truy vấn bị hủy |
| Chỉ bước đếm bỏ token | 1 | Ca `SELECT COUNT(*)` | Dòng 82 |
| Chỉ bước phân trang bỏ token | 1 | Ca `LIMIT @` | Dòng 82 |
| Ghi nhật ký dùng token kết nối | 1 | Bốn ca từ chối | Dòng 55 |

**Mọi đột biến bị bắt ở đúng khẳng định**, mỗi đột biến chạy một lần.

**Phụ thuộc đồng hồ:** điểm ngắt gắn với câu SQL và chờ `RequestAborted` thật rồi mới đi tiếp (AbortTests.cs:26–31). Hai mốc 10 và 20 giây chỉ là hạn chờ tối đa. Không thấy ca nào không ổn định, nhưng phần ép tải chỉ có 2 lượt.

## 4. Rà các endpoint

**RST thật trên Kestrel**, ngắt sau 0–19 ms. Mỗi yêu cầu máy chủ đã nhận được đối chiếu RequestId với TraceId:

| Yêu cầu | Nhận | Có đúng một dòng | Log Error |
|---|---|---|---|
| 403 GET /branches | 40 | 40 | 0 |
| 403 GET /branches/{id} | 40 | 40 | 0 |
| 404 GET /branches/{id} | 40 | 40 | 0 |
| 200 GET /branches | 40 | 0, đúng mong đợi | 0 |
| POST /auth/logout | 40 | 40, thu hồi 40/40 phiên | 0 |
| **429 POST /auth/change-password** | 40 | **10** | 0 |

**Ngắt cố định bằng TestServer:** ngắt từ đầu pipeline, một số ca ngắt thêm trước từng câu SQL.

| Nhóm | Khi ngắt |
|---|---|
| 401 của branches, chi tiết, users/me, logout | Đủ một dòng |
| 403, 404, id sai định dạng, đường dẫn lạ | Đủ một dòng ở mọi điểm ngắt đã thử |
| Đăng xuất ngắt từ đầu | Phiên bị thu hồi, một dòng Logout 204 |
| Đăng nhập sai, ngắt sau khi đã đọc thân | Đủ một dòng Login 401 |
| Đăng nhập, ngắt trước khi đọc thân | Không có dòng. Mật khẩu chưa được kiểm tra, không tính là lỗi |
| Đổi mật khẩu 400, ngắt trước khi đọc thân | Có một dòng, mã 500 |
| **429 đăng nhập và 429 đổi mật khẩu** | **Không có dòng nào** |
| 403 khi DB lỗi lúc ghi nhật ký | Không có dòng, có log Error |
| Đăng xuất khi DB lỗi lúc ghi nhật ký | Hoàn tác, phiên còn sống, có log Error |

`/users/me` không có nhánh từ chối nào sau xác thực phiên, nên câu tương ứng trong README là đúng. 400 tham số danh sách, 405 và đăng nhập 415 không có dòng kể cả khi không ngắt. Đó là hành vi sẵn có, không cùng nguyên nhân.

## 5. Phát hiện

**Bắt buộc:** không có.

**Khuyến nghị:**

| Mã | Mức | Phát hiện | Đề nghị |
|---|---|---|---|
| QC7-01 | Thấp | 429 rồi ngắt sớm thì mất nhật ký ở `/auth/login` và `/auth/change-password`. Khi không ngắt, cả hai có một dòng 429. Theo hiểu biết của tôi về bộ giới hạn tần suất của ASP.NET Core (chưa đối chiếu mã nguồn), nó kết thúc yêu cầu đã hủy mà không đặt mã 429, nên bước ghi nhật ký không chạy. Mật khẩu chưa được kiểm tra, không lộ dữ liệu, nhưng dấu vết dò mật khẩu bị thiếu. Lệch AC-M1-11 ở phần đăng nhập thất bại | Mở ISSUE riêng, giao Dev và Security đánh giá. Nên xử lý trước khi mở ra ngoài máy cục bộ |
| QC7-02 | Thấp | src/server/README.md:37 viết "mọi từ chối 403 hoặc 404 đều có dòng AccessDenied". Câu này nói quá: khi DB lỗi thì không có dòng, tôi đã tái hiện. Việc ghi cũng có hạn 5 giây | Sửa trước khi commit: "mọi từ chối của yêu cầu đã tới máy chủ, trừ khi việc ghi cơ sở dữ liệu gặp lỗi hoặc quá hạn" |
| QC7-03 | Thấp | README.md:60 nói lượt đăng nhập hoặc đổi mật khẩu đã nhận luôn có một dòng, chỉ trừ lỗi DB. QC7-01 cho thấy còn ngoại lệ 429 | Thêm ngoại lệ, dẫn tới ISSUE mới |
| QC7-04 | Thấp | Bảng BUG-007 trong M1.md (172–177) chưa gắn AC cho từng dòng. Dòng đăng xuất còn thuộc AC-M1-10, dòng từ chối còn liên quan AC-M1-03 và AC-M1-09 | Thêm cột AC |
| QC7-05 | Thấp | G4 ở M1.md:179 chỉ ghi kết quả, thiếu lệnh và exit code theo mục 2 của AGENTS.md. Phép thử RST trong EVIDENCE.md cũng chưa có lệnh chạy | Bổ sung lệnh và exit code |

**Tài liệu đã khớp:**
- UC-F01-01–04, UC-F14-04 và AC-M1-11 đúng với docs/21 dòng 30 và 37.
- Tên ba ca thử trong M1.md có thật.
- Liên kết nội bộ trong 5 tệp đã đổi không hỏng.
- ISSUES.md:23 mô tả đúng phạm vi.
- Kết quả của Dev trên bản mới khớp với số đo của tôi. Tôi không chạy lại toàn bộ mã cũ, chỉ kiểm từng điểm bằng đột biến.

## 6. Chưa kiểm tra

- Chưa chạy Playwright, Start-Demo.ps1 hoặc kiểm thử web. Thay đổi không chạm src/web.
- 429 của đăng nhập chỉ thử trên TestServer, chưa thử bằng RST thật.
- Chưa so tệp OpenAPI giữa hai bản, chỉ đối chiếu qua diff.
- Chưa thử ngắt khi máy chủ đang tắt.

STATUS, BACKLOG, AGENT_CHECKLIST và trạng thái BUG-007 do PM cập nhật khi đủ ba verdict.

**Dòng cho AGENT_CHECKLIST:** QC · BUG-007, kiểm tra độc lập · Hoàn tất 29/12/2026 11:57 +07 · G6 PASS · Khuyến nghị QC7-01 đến QC7-05. QC7-01 cần PM mở ISSUE, QC7-02 nên sửa trước khi commit.

Script và log: `D:\CLAUDE\elms-verify\qc7` (`mut7.ps1`, `SweepTests.cs`, `rst.mjs`, `sweep.log`, `log-*.txt`, `lap-*.txt`, `tai-*.txt`, `full-*.txt`).
