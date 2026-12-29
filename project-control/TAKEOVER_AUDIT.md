# TAKEOVER AUDIT · 28/12/2026

PM tiếp nhận lập lúc 17:11–17:20 UTC+07, tại commit `b9e9ad3`. Chưa sửa mã nguồn. Báo cáo này xác minh hiện trạng, **không** thay cho G5, G6, G7.

> Giới hạn độc lập: phiên tiếp nhận cũng là phiên đã lập [bản bàn giao](HANDOFF.md). Vì vậy mọi kết quả dưới đây lấy từ lượt chạy mới trên bản clone GitHub, không dùng lại số liệu cũ. Kết luận gate thuộc về agent QA, QC, Security riêng.

## 1. Kết luận

Mã nguồn, Git và SQLite khớp với phần cốt lõi của báo cáo bàn giao. Có 1 sai sót trong bản bàn giao và 8 điểm cần lưu ý khác, gồm 2 điểm do QC bổ sung, không điểm nào chặn việc kiểm tra 010B.1. Đủ điều kiện chuyển 010B.1 sang kiểm tra độc lập.

## 2. Phân loại Work Item

DONE_VERIFIED nghĩa là đã có kết luận độc lập trong hồ sơ **và** chạy lại đạt trong lượt này. Riêng 000, 004 và 005 không có phần mềm để chạy, chỉ đối chiếu được phê duyệt và tài liệu.

| Work Item | Phân loại | Cơ sở |
|---|---|---|
| ELMS-000 | DONE_VERIFIED, chỉ ở mức hồ sơ | G0 có phê duyệt DEC-001. Repo và tài liệu nền có thật |
| ELMS-002A | DONE_VERIFIED | Build sạch từ clone, migration, khởi động lại đạt. G5–G7 tại evidence/m1 |
| ELMS-006A | DONE_VERIFIED | 16 ca .NET, 7 ca Angular, 17 ca E2E chạy lại đạt |
| ELMS-010A | DONE_VERIFIED | Ma trận quyền sáu trường hợp đạt ở API và giao diện |
| ELMS-004, 005 | DONE_VERIFIED, chỉ ở mức quyết định | ADR-M1-004, 005 có trong docs/22 và đã duyệt. Chưa có mã, thuộc F05/F06/F10/F11 |
| ELMS-010B.1 | IN_PROGRESS | Có mã và kiểm thử của Dev. Chưa có G5, G6, G7 |
| ELMS-001, 003 | IN_PROGRESS | Mới đạt phần dùng cho M1. Chi tiết từng UC làm theo đợt |
| ELMS-002, 006, 010 (nhóm cha) | IN_PROGRESS | Mới xong phần A, và 010B.1 đang dở |
| ELMS-010B.2, 010C, 010D, 120A | NOT_STARTED | Có yêu cầu và thiết kế, không có mã |
| ELMS-007, 020–130 | NOT_STARTED | Không có mã. E2E-01–11 chưa kịch bản nào được nghiệm thu trọn vẹn |
| — | BLOCKED | Không có hạng mục nào |

Mức phủ sản phẩm: F01 và F14 có một phần, 14 phân hệ còn lại chưa có mã.

## 3. Bằng chứng chạy lại

Bản clone mới của `main`. Windows 11, .NET SDK 10.0.401, Node 22.13.0, Edge.

| Kiểm tra | Giờ | Kết quả |
|---|---|---|
| Git: status, diff, so với origin/main, fsck | 17:11 | Sạch, 0 dòng diff, 0 commit lệch |
| `dotnet restore --locked-mode`, build Release và Debug | 17:12–17:13 | Exit 0, 0 cảnh báo, 0 lỗi |
| `dotnet test` Release | 17:13:13–17:13:45 | Exit 0, 16/16 |
| `npm run lint`, `npm run build`, `npm test` | 17:13:14–17:14:47 | Exit 0, 7/7 ca |
| `Start-Demo.ps1 -Test`, reporter JSON chỉ đổi trong clone | 17:15:23–17:18:00 | Exit 0. Đạt 17, lỗi 0, không ổn định 0, bỏ qua 0 |
| `Test-Restart.ps1` | 17:15:24–17:15:37 | Exit 0, phiên và nhật ký còn nguyên |
| Nâng cấp **bản sao** DB demo cũ từ 1 lên 2 migration | 17:15:24–17:15:27 | 2 chi nhánh, 8 tài khoản, 9 vai trò được gán, 3 phạm vi, nhật ký cũ không đổi. integrity ok |
| `dotnet ef migrations has-pending-model-changes` | 17:18 | Không có thay đổi model ngoài migration |

Log của bộ .NET có vết lỗi SQLite `'test'`. Đây là lỗi do ca FailedAuditRollsBackIdentityAndRevocations cố ý tạo ra, không phải lỗi ứng dụng.

## 4. SQLite thực tế

11 bảng ứng dụng: 7 bảng Identity, Branches, Sessions, Assignments, AuditLogs. Có mã chi nhánh duy nhất, khóa ngoại, phiên gắn người dùng, cột theo dõi thay đổi và Version. AuditLogs không có khóa ngoại nên không bị xóa theo tài khoản. Không bảng nào ngoài phạm vi F01/F14.

## 5. Mâu thuẫn và sai lệch

Mới ghi nhận, chưa sửa.

| Mã | Mức | Phát hiện | Đề xuất |
|---|---|---|---|
| TA-01 | Trung bình | **Sai sót của bản bàn giao.** SOURCE_SHA256.txt chỉ đúng trên máy gốc. Bản clone lệch 86/118 tệp vì Git trên Windows đổi ký tự xuống dòng. Repo đang trộn 92 tệp LF, 26 CRLF, 23 hỗn hợp | Dùng Git làm chuẩn đối chiếu, bỏ bước băm. Cân nhắc thêm .gitattributes |
| TA-02 | Thấp | docs/09 mục 6 yêu cầu nhật ký có Summary, ChangesJson. AuditLogs chưa có | Bổ sung cùng 010C.1/120A theo docs/24 |
| TA-03 | Thấp | docs/04 khuyến nghị tên bảng snake_case như `users`. DB dùng PascalCase và tên Identity mặc định | Architect chọn một chuẩn trước khi thêm bảng F02 |
| TA-04 | Thấp | docs/04 ghi lệnh migration theo `backend/src/...`, mã thật ở `src/server` | Sửa tài liệu |
| TA-05 | Thấp | docs/02 tách Api, Application, Domain, Infrastructure thành các dự án. Mã dùng thư mục trong một dự án. docs/22 mục 1 cho phép | Xét lại trước khi thêm nhiều phân hệ |
| TA-06 | Thấp | Bảng đầu và biểu đồ AGENT_CHECKLIST còn ghi G0 bị chặn, 002 chưa bắt đầu | Dựng lại từ bảng ở mục 2 |
| TA-08 | Trung bình | QC phát hiện sau audit: docs/07 thiếu endpoint đổi mật khẩu, mã lỗi không có trong tài liệu, thiếu dòng truy vết 010B.1 | BUG-004 |
| TA-09 | Thấp | QC phát hiện sau audit: ISSUE-008 còn ghi chưa tạo kho Git | Đã sửa |
| TA-07 | Thông tin | Yêu cầu nhắc DECISIONS.md và CLAUDE.md. Repo dùng DECISION_LOG.md và AGENTS.md | Giữ nguyên, không tạo tệp trùng |

Repo GitHub đang công khai. Đây là lựa chọn của chủ dự án, cần xác nhận nếu không chủ ý.

## 6. Chưa xác minh

- Không thể chứng minh mức độ độc lập của các agent đã lập kết luận G5–G7 trước đây. Chỉ xác minh được kết quả tái lập.
- Chưa thử tải lớn, sao lưu và khôi phục, trình duyệt ngoài Edge.

## 7. Bước tiếp theo

Giao QA, QC, Security kiểm tra độc lập 010B.1. Chỉ mở việc mới khi có đủ ba kết luận.
