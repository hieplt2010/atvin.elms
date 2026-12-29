# QC độc lập · ELMS-010B.1 · G6 lượt 1

**Verdict: FAIL.** Hồ sơ hợp đồng và truy vết chưa đủ. QC không tìm thấy sai lệch chức năng trong mã. Không có phát hiện mức blocker, critical hoặc high.

**Căn cứ chọn verdict.** G6 chỉ PASS khi "docs/standards/contracts… đầy đủ" (governance/02, dòng G6). DoD mục 2 yêu cầu tài liệu liên quan đã cập nhật.
- Hợp đồng API đã giao thiếu mã lỗi mà giao diện đang phụ thuộc, và docs/07 thiếu endpoint mới (QC-01).
- Chưa có dòng truy vết theo mẫu docs/19 (QC-02).

Hai điểm này chỉ cần sửa tài liệu, không cần sửa mã. QC không xem kết luận QA.

- Phạm vi: AC-010B-01, phần áp dụng của AC-IAM-01/02, TC-010B-01.
- Bản xét: commit `b9e9ad3`, cộng `project-control/TAKEOVER_AUDIT.md` chưa commit.
- Thời gian: 28/12/2026, 17:19:22–17:28:30 UTC+07.
- Môi trường: Windows 11, .NET SDK. Bản clone nằm tại `C:\Users\Administrator\AppData\Local\Temp\claude\s\785202291747\scratchpad\qc\repo`.

## 1. Lệnh đã chạy

| Giờ | Lệnh | Exit | Kết quả |
|---|---|---|---|
| 17:19:22 | `git status --short` | 0 | Chỉ TAKEOVER_AUDIT.md chưa theo dõi. Lặp lại lúc 17:28:30, không đổi |
| 17:21:29 | `git ls-files --eol`, grep migration, docs, mã | 0 | Xem mục 5 |
| 17:21:32 | `git clone --no-hardlinks`, đối chiếu SOURCE_SHA256.txt | 0 | Bản gốc lệch 0/118, bản clone lệch 86/118 |
| 17:21 | `dotnet restore ELMS.slnx --locked-mode` | 0 | Đạt |
| 17:21 | `dotnet build ELMS.slnx -c Release --no-restore -m:1` | 0 | 0 cảnh báo, 0 lỗi |
| 17:21:43–17:22:00 | `dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=normal"` | 0 | 16/16, gồm đủ 4 ca PasswordTests |
| 17:24:11–17:25:58 | Thử đột biến trong clone: vô hiệu so sánh SecurityStamp tại Infrastructure/Sessions.cs:42, chạy ca ConcurrentChanges 8 lần | 1 ở 5 lần, 0 ở 3 lần | Phát hiện lỗi 5/8 |
| 17:26:10–17:27:49 | Đối chứng mã gốc 8 lần, rồi đột biến thêm 4 lần | Gốc: 0 cả 8. Đột biến: 1 ở 1 lần, 0 ở 3 lần | Gốc 8/8 đạt, đột biến bị phát hiện 1/4 |
| 17:27:55 | Script PowerShell kiểm tra liên kết, băm 7 DB demo | 0 | 77 tệp .md, 265 liên kết, 0 đường dẫn hỏng. 12 ký tự đầu SHA-256 của 7 DB khớp TEST_REPORT |

- Bộ .NET dùng máy chủ trong bộ nhớ (WebApplicationFactory), không mở cổng 5080 hoặc 45271.
- Script kiểm tra liên kết bản đầu bị treo do lỗi cú pháp của QC, đã dừng và chạy lại bằng PowerShell. Lệnh đó tạo một tệp rỗng `/tmp/x` ngoài thư mục qc, đã xóa.

## 2. Truy vết

Ký hiệu ca thử:
- **T1** TwoSessionsRevokedAndExact1024CharactersSurviveRestart
- **T2** InvalidRequestsNeverRevokeAndShareRateLimitAcrossSessions
- **T3** ConcurrentChangesAndOldLoginLeaveNoLiveOldSession
- **T4** FailedAuditRollsBackIdentityAndRevocations
- **U1–U3** ba ca trong change-password.spec.ts, dòng 39, 53, 69
- **E** ca TC-010B-01 trong password.spec.ts:35

Bằng chứng chạy: QC chạy lại T1–T4. U và E chỉ đối chiếu hồ sơ: web/EVIDENCE.md:59–65, M1.md:125, TEST_REPORT.md:18–19, TAKEOVER_AUDIT.md:40–41.

Thiết kế: docs/24 mục 2, riêng AC-IAM theo mục 1. Trong bảng, `Infra` là ELMS.Api/Infrastructure/Sessions.cs, `App` là ELMS.Api/Application/Sessions.cs.

| Mệnh đề | Mã | Ca thử | Kết quả truy vết |
|---|---|---|---|
| **AC-010B-01** đổi đúng rồi đăng nhập lại | Infra:62–86, Program.cs:169 | T1, U2, E | Đủ |
| Hai phiên cũ bị từ chối | Infra:78–82 | T1, E (hai ngữ cảnh trình duyệt) | Đủ |
| Mật khẩu cũ bị từ chối | Identity, Infra:69 | T1, E | Đủ |
| Sai mật khẩu hiện tại, xác nhận lệch, mật khẩu yếu: giữ nguyên | App:12–20, Infra:70–76 | T2, U1. E có sai và yếu, không có lệch | Đủ |
| Người không có branch.read vẫn dùng được | routes.ts:23–31 | E dùng demo.customer | Đủ |
| **AC-IAM-01** phiên sai trả 401, no-store | Program.cs:95, 168 | T1, T2 | Đủ |
| Không hiển thị dữ liệu cũ khi đổi phiên | session.ts:42–60, branches.ts:35 | E, hồi quy branches.spec | Đủ |
| Danh sách, 403, 404, phạm vi A/B | Không đổi trong lát này | ScopeMatrixAndQueries hồi quy | N/A cho endpoint mới, đề nghị PM xác nhận |
| **AC-IAM-02** kiểm tra trước ghi, không lưu một phần | App:12, Infra:65–84 | T2, T4 | Đủ |
| Nhật ký cùng giao dịch | Infra:83–84 | T1, T4 | Đủ |
| Ghi nhận từ chối | Program.cs:103–118, 210–216 | T2 (8 dòng), T4 (500) | Đủ |
| Xung đột phiên bản trả 409 | Infra:72–73, Program.cs:179 | T3 chỉ chấp nhận 204, 401 hoặc 409 | **NOT VERIFIED** nhánh 409 |
| Còn hiệu lực sau khởi động lại | SQLite | T1 | Đủ |
| **TC-010B-01** trùng cũ, khoảng trắng, 401, 429 | App:14–19, Program.cs:81–83 | T1, T2, U1–U3 | Đủ |
| Hai lệnh đồng thời | Infra:65–73 | T3 | Đủ, đúng một lệnh thành công |
| Đăng nhập cạnh tranh | Infra:39–43 | T3 | Có, nhưng phát hiện không ổn định (QC-04) |
| Lỗi ghi nhật ký | Infra:83, Program.cs:100–110 | T4 | Đủ |
| Kiểm tra giao diện, API, SQLite, nhật ký | — | E, T1–T4 | Đủ |
| Không cần migration | Migrations có 2 bộ, trước G3 | — | Đủ |

**Chưa có ca riêng cho endpoint này:**
- Tài khoản bị khóa hoặc nghỉ việc, phiên hết hạn. Chỉ có hồi quy chung của tầng xác thực cho nghỉ việc và hết hạn.
- Cửa sổ 5 phút tự mở lại.
- Mật khẩu không xuất hiện trong log console. T1 chỉ soát bảng AuditLogs.

## 3. Hợp đồng và giao diện

**Khớp thiết kế:**
- Đúng ba trường, từ chối trường lạ, lấy người dùng từ phiên.
- 5 lượt/5 phút theo tài khoản, tính chung các phiên.
- 204 sau commit, action `auth.password.changed`.
- Problem Details có traceId và code.

**Giao diện đạt khi đọc mã** (`src/web/src/app/change-password.ts`):
- Ba ô kiểu password, autocomplete đúng (dòng 28, 32, 37).
- Nhãn bao ô nhập, `aria-describedby` cho chính sách, `role="alert"` cho lỗi.
- Khóa nút khi gửi (41) và chặn gửi lặp (67).
- Xóa biểu mẫu khi rời trang (63), không ghi bộ nhớ bền.
- Thông báo tiếng Việt, không phản chiếu nội dung máy chủ.

Giá trị autocomplete và aria chưa có ca tự động.

## 4. Quy trình

| Kiểm tra | Kết quả |
|---|---|
| G1 15:05:55, G2 15:18:25, G3 15:25:10 trước khi viết mã | Phù hợp. Tệp mã liên quan có giờ sửa từ 15:26. Đây là bằng chứng gián tiếp vì chưa có Git lúc đó |
| Bằng chứng G4 có lệnh, exit code, giờ | Đủ cho .NET và Angular. E2E chỉ có kết quả tổng (QC-03) |
| Dependency, migration | Không thêm. package.json, tệp khóa, csproj và migration đều có giờ sửa trước G3 |
| Hướng dẫn | README của server và web, Start-Demo.ps1 đã cập nhật |
| Trạng thái 010B.1 | Nhất quán: G4 đạt, chờ G5–G7 trong STATUS, BACKLOG, M1, HANDOFF, CHECKLIST |

## 5. Đối chiếu TAKEOVER_AUDIT.md

| Khẳng định | Kết quả QC |
|---|---|
| Commit b9e9ad3, không lệch origin/main | Đúng theo tham chiếu cục bộ, QC không fetch |
| Build sạch, .NET 16/16 | Đúng, đã chạy lại |
| Clone lệch 86/118 tệp | Đúng |
| 92 LF, 26 CRLF, 23 hỗn hợp | Đúng |
| 11 bảng, gồm 7 bảng Identity | Đúng theo ElmsDbModelSnapshot.cs |
| AuditLogs thiếu Summary, ChangesJson | Đúng, Organization.cs:18–28 |
| docs/04 dùng `backend/src` và snake_case | Đúng, dòng 8, 14, 81–82 |
| 17 ca E2E đạt | Số ca khớp mã (8+8+1). Kết quả chạy chưa được QC tái lập, không có output lưu kèm |

**Chưa chính xác:**
- Danh sách sai lệch bỏ sót QC-01 và ISSUE-008 (QC-05).
- ELMS-000, 004, 005 ghi DONE_VERIFIED nhưng không có bằng chứng "chạy lại đạt" như định nghĩa tại dòng 13.

## 6. Phát hiện

| Mã | Mức | Phát hiện | Hành động |
|---|---|---|---|
| QC-01 | Trung bình | Hợp đồng API chưa đủ. docs/07_API_SPEC.md:14–18 thiếu `POST /auth/change-password`. Các mã `password_*`, `session_invalid`, `too_many_attempts` (Program.cs:127–139) không được liệt kê trong tài liệu nào, trong khi change-password.ts:12–16 phụ thuộc 6 mã. docs/24:28 không nêu 409 và giới hạn 1.024 ký tự. Tên `auth.password.denied` chỉ có trong README server | **Bắt buộc.** Thêm endpoint vào docs/07. Ghi bảng trạng thái, code, giới hạn và action vào docs/24 mục 2 hoặc README server, có liên kết |
| QC-02 | Trung bình | docs/19 mục 4 và docs/24:111 yêu cầu chuỗi UC → AC → UI → API → DB → quyền → TC → bằng chứng. M1.md:40–54 chỉ có ma trận AC-M1, không có dòng cho 010B.1. Thông tin đang rải ở nhiều tệp | **Bắt buộc.** Thêm dòng AC-010B-01 và AC-IAM-01/02 vào M1.md, nêu phần N/A và NOT VERIFIED. Có thể dùng bảng ở mục 2 |
| QC-03 | Trung bình | governance/09 mục 4 cần kết quả từng ca. Script không hiện output Playwright. M1.md:125 và TEST_REPORT.md:22 chỉ có kết quả tổng. TAKEOVER_AUDIT.md:41 có số đếm từ JSON nhưng không lưu tệp | Khuyến nghị lưu danh sách ca đã lọc bí mật vào evidence. Có thể dùng output QA nếu QA lưu theo ca |
| QC-04 | Trung bình | T3 phụ thuộc lịch chạy. Khi bỏ kiểm tra SecurityStamp, T3 chỉ phát hiện 6/12 lần. Mã gốc đạt 8/8. Nhánh 409 không được chứng minh | Khuyến nghị thêm ca xác định thứ tự: đổi mật khẩu xen giữa bước kiểm tra mật khẩu và cấp phiên |
| QC-05 | Thấp | ISSUES.md:12 còn ghi "Chưa tạo kho Git", trái ISSUES.md:16. AGENT_CHECKLIST.md:52–96 vẫn ghi G0 bị chặn (đã biết, TA-06). OPEN-02 vẫn Proposed dù đang dùng agent riêng | Khuyến nghị đồng bộ khi cập nhật G5–G7 |
| QC-06 | Thấp | Khi 409, change-password.ts:83–85 báo "Chưa xác nhận được kết quả", trong khi máy chủ đã xác định xung đột | Khuyến nghị dùng thông báo riêng |
| QC-07 | Thấp | `maxlength="1024"` khiến trình duyệt có thể cắt nội dung dán quá dài mà không báo. Suy ra từ mã, chưa tái hiện | Khuyến nghị báo lỗi thay vì cắt |
| QC-08 | Thấp | docs/08 mục 3 chưa có màn hình đổi mật khẩu. README.md gốc chưa nhắc chức năng này | Khuyến nghị bổ sung |

## 7. Chưa kiểm tra

- Không chạy Angular, Playwright, Start-Demo.ps1 hoặc Test-Restart.ps1.
- Không kiểm tra trợ năng bằng công cụ, tải lớn, sao lưu và khôi phục, trình duyệt ngoài Edge.
- Không xét G5, G7 hoặc tính độc lập của các agent trước.

**Để xét lại G6:** hoàn tất QC-01 và QC-02 rồi giao QC lượt 2. Lượt này chỉ cần đối chiếu tài liệu nếu mã không đổi.

**Dòng cho AGENT_CHECKLIST:** QC · Truy vết và hồi quy · Hoàn tất lượt 17:28:30 +07 · G6 FAIL · QC-01, QC-02 bắt buộc · chờ sửa tài liệu và kiểm tra lại.
