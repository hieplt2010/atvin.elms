# Decision Log

| ID | Date | Decision | Rationale / alternatives | Impact | Approver |
|---|---|---|---|---|---|
| ADR-PROD-001 | Baseline | MVP uses .NET 10 + Angular + SQLite; Modular Monolith | Fast MVP; keep migration path to PostgreSQL/SQL Server | Architecture, deployment | Product owner (confirm) |
| ADR-PROD-002 | Baseline | Technician offline data uses browser IndexedDB | Offline-first PWA; separate from server SQLite | Sync and conflict handling | Product owner (confirm) |

New decisions must include status: Proposed / Accepted / Rejected / Superseded. Do not silently rewrite accepted decisions.

## Gói quyết định PM-09 · 28/12/2026

| Mã | Trạng thái | Đề xuất và hệ quả | Phê duyệt |
|---|---|---|---|
| DEC-001 | Accepted | Xác nhận người giao việc là chủ dự án, ADR-PROD-001/002, phạm vi F01–F16 và [kế hoạch](COMPLETION_PLAN.md). Dùng thư mục này làm dự án mới. PM điều phối theo gate, chưa cấp quyền phát hành. | Chủ dự án |
| DEC-002 | Accepted | ELMS-004, ISSUE-005. Định danh từng thang dự kiến, kích hoạt khi bàn giao. Chặn dịch vụ sớm và kích hoạt trùng. Phương án khác là ánh xạ dòng hợp đồng khi bàn giao. | Chủ dự án |
| DEC-003 | Accepted | ELMS-005, ISSUE-004. Một phương pháp bình quân di động cho sổ kho và báo cáo thay cho giá chuẩn. Cần chốt chi tiết tính, lưu giá tại thời điểm xuất và quy tắc làm tròn tại G2. | Chủ dự án |

Xem [thiết kế đề xuất](PLAN_DESIGN.md). Ngày 28/12/2026 lúc 14:58 +07, chủ dự án xác nhận “Duyệt toàn bộ DEC-001 đến DEC-003. PM tự điều phối triển khai theo kế hoạch.” ADR-PROD-001/002 được xác nhận theo DEC-001. Các dòng ban đầu là lịch sử. Không bao gồm phát hành.

## Quyết định triển khai M1

- 15:02:50 +07 ngày 28/12/2026, PM duyệt ADR-M1-004 và ADR-M1-005 theo DEC-002/003 cùng các thư viện có lý do ở [thiết kế](../docs/22_M1_DESIGN.md).
- DEC-004 · Accepted · 15:05:15 +07. Architect và PM chấp thuận ghim Microsoft.Bcl.Cryptography 10.0.16 trực tiếp trong API vì restore phát hiện NU1903 ở phụ thuộc bắc cầu 10.0.2. Phải kiểm tra lại cả tệp khóa API và Tests và chạy lại kiểm tra NuGet trước bàn giao.
- DEC-005 · 15:10:50 +07 · Architect và PM duyệt thử ràng buộc phiên bản gián tiếp của beasties, glob, minimatch, semver 7 và tar vì npm audit báo 5 cảnh báo mức cao trong công cụ phát triển. Chỉ chấp nhận sau kiểm tra tệp khóa, cây gói, audit, build và kiểm thử.
- DEC-005 · Accepted sau xác minh ngày 28/12/2026. [Bằng chứng cài đặt sạch, audit và build](../src/web/EVIDENCE.md), tích hợp Playwright đạt lần đầu lúc 15:17:31. Đổi cổng giao diện cục bộ sang 45271 do BUG-001. Không thay đổi địa chỉ API.

## Quyết định chưa chốt khi bàn giao

Ghi ngày 28/12/2026. Các mã OPEN ở trạng thái **Proposed**, chờ chủ dự án, trừ OPEN-01 đã **Accepted**. Dự án dùng tệp này thay cho DECISIONS.md, không tạo tệp trùng.

| Mã | Cần quyết định | Khuyến nghị | Hệ quả nếu chưa chốt |
|---|---|---|---|
| OPEN-01 | Khởi tạo Git và commit trạng thái hiện tại | **Accepted** ngày 28/12/2026. Chủ dự án yêu cầu đẩy toàn bộ lên [GitHub](https://github.com/hieplt2010/atvin.elms). Commit nền a79afb8 trên main | Đã thực hiện |
| OPEN-02 | Cách bảo đảm QA, QC, Security độc lập ở công cụ mới. Các vai trò trong .codex/agents là cấu hình của Codex | Dùng subagent riêng cho từng vai trò, chỉ đọc, dựa trên mô tả hiện có | Đã áp dụng cho 010B.1 theo yêu cầu tiếp nhận của chủ dự án ngày 28/12/2026: ba subagent riêng, báo cáo lưu nguyên văn tại [evidence](../evidence/010B1/QA_R2.md) |
| OPEN-03 | Thứ tự sau 010B.1 | Theo tài liệu 24, làm 010C.1 rồi 010B.2. AC-010B-02 có thể làm riêng sau 010B.1 | **Accepted** ngày 29/12/2026. Chủ dự án yêu cầu bắt đầu 010C.1 sau khi PM nêu thứ tự 010C.1 rồi 010B.2 |
| OPEN-04 | Giữ hay dọn 7 DB demo trong LocalAppData | 010B.1 đã đạt G7 ngày 29/12/2026. Vẫn giữ nguyên cho tới khi chủ dự án quyết định | Không ảnh hưởng tiến độ |
| DEC-010C-01 | AC-010C-01 cần liên kết hồ sơ nhân viên nhưng bảng nhân viên chỉ có ở 010D.1 | PM hoãn PUT /users/{id} và hai vế liên kết sang 010D.1, không bỏ khỏi phạm vi | **Accepted** ngày 29/12/2026, PM. 010C.1 chỉ được nghiệm thu phần còn lại của AC-010C-01 |
| OPEN-05 | Cách tạo quản trị viên đầu tiên ở Production. Hiện chưa có | Lệnh chạy một lần tại máy chủ, làm thành việc riêng trước G8 | Chờ chủ dự án. Không chặn 010C.1 |
| OPEN-06 | Có bắt đổi mật khẩu ở lần đăng nhập đầu không. Người tạo tài khoản biết mật khẩu ban đầu | Có, làm cùng 010B.2 | Chờ chủ dự án. Không chặn 010C.1, chỉ dùng dữ liệu giả lập |

Quyền phát hành vẫn chưa được cấp theo DEC-001.
