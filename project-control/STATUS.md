# Trạng thái dự án ELMS

- Trạng thái chung: Đang thực hiện M1.
- Giai đoạn hiện tại: Đã kiểm tra độ đầy đủ chức năng, đã lập [kế hoạch PM-09](COMPLETION_PLAN.md), đã duyệt [DEC-001–003](DECISION_LOG.md).
- Mốc hiện tại: G1–G7 PASS cho 002A, 006A, 010A, 010B.1 và 010C.1 (30/12/2026). Chưa xét G8, G9 cho phần nào.
- Chủ sản phẩm / người phê duyệt: Người giao việc theo DEC-001.
- PM: Agent chính của phiên tiếp nhận (Claude Code), điều phối các vai trò bằng subagent độc lập.
- Bàn giao: đã tiếp nhận ngày 28/12/2026. Xem [kết quả đối chiếu](TAKEOVER_AUDIT.md) và [bản bàn giao](HANDOFF.md).
- Cập nhật lần cuối: 2026-12-30 09:24 +07.

## Điều phối ngày 28/12/2026

PM là đầu mối duy nhất. Kiểm tra điều phối trong phiên PASS, 7/7 vai trò đã trả kết quả. QA, QC và Security PASS trong phạm vi tài liệu điều phối. Xem [kết quả kiểm tra runtime](HANDOFF_LOG.md#runtime-2812). G0 đã được xét lại sau phê duyệt.

## Trạng thái hiện tại

| Nhóm | Phần việc |
|---|---|
| Đã đạt G7 | 002A, 006A, 010A, 010B.1, 010C.1 |
| Lỗi còn mở | Không còn lỗi mức trung bình trở lên từ kiểm tra M1. BUG-008 và ISSUE-012 đến 023 mức thấp hoặc theo dõi, xem [ISSUES](ISSUES.md) |
| Chưa có mã | 010B.2, 010D, 120A, ELMS-020 đến 130, 007 |

Kiểm tra độc lập 010C.1: .NET 71/71, Vitest 30/30, [Playwright 18/18](../evidence/010C1/QA.md).

Kiểm tra độc lập 010B.1 lượt 2 ngày 29/12: .NET 21/21, Angular 9/9, [Playwright 17/17](../evidence/010B1/E2E_R2.md), khởi động lại SQLite đạt. Mã nguồn trên [GitHub](https://github.com/hieplt2010/atvin.elms) nhánh main, gồm cả 010C.1.

## Đợt hiện tại

Xem [hồ sơ M1](M1.md) và [quyết định được duyệt](DECISION_LOG.md).

## Kết quả bản đầu ngày 28/12

- Đã có [máy chủ](../src/server/README.md), [giao diện](../src/web/README.md) và [lệnh chạy thử](../README.md). Hai migration và dữ liệu giả lập cho hai chi nhánh.
- [Dev API](../src/server/EVIDENCE.md) 12/12, [Dev UI](../src/web/EVIDENCE.md) 4/4, 16 ca Playwright sau khi bổ sung ma trận theo BUG-002. [QA](../evidence/m1/QA.md), [QC](../evidence/m1/QC.md) và [Security](../evidence/m1/SECURITY.md) đã kiểm tra độc lập. Đây là một phần của E2E-10. Chưa nghiệm thu trọn vẹn phân hệ hay kịch bản E2E nào.
- Trạng thái triển khai hiện tại là F01 và F14 một phần, 14 phân hệ còn lại chưa triển khai. Giữ riêng lịch sử kiểm kê bên dưới.

## Mốc kiểm kê ban đầu ngày 25/12/2026

- Mã nguồn ứng dụng: `MISSING`. Kiểm kê chưa tìm thấy `.sln`, `.csproj`, dự án Angular, mã nguồn, migration hoặc cơ sở dữ liệu.
- Độ bao phủ: `0/16` phân hệ đã triển khai và `0/78` nhóm chức năng đã triển khai, xác minh.
- Phân loại: 0 đã triển khai và xác minh, 0 đã triển khai chưa xác minh, 0 triển khai một phần, 16 chưa triển khai, 0 mâu thuẫn ở cấp triển khai.
- Build và kiểm thử: Chưa chạy (`NOT RUN`) vì thiếu dự án thực thi.
- Nghiệm thu E2E: 0/11 đạt. Cả 11 kịch bản đều chưa chạy.
- Bằng chứng điều phối: BA, kiến trúc sư, Dev (chỉ đọc), QA và QC đã hoàn tất kiểm tra độc lập ngày 2026-12-25.
- QA ghi nhận `BLOCKED / NOT VERIFIED`. Chưa thể mở G5.
- QC ghi nhận `BLOCKED / QC FAIL`. Độ bao phủ truy vết là 0%.
- Phát hành: Bị chặn (`BLOCKED`).

## Hạng mục đang theo dõi

Xem [checklist tiến độ theo vai trò](AGENT_CHECKLIST.md) để theo dõi từng đầu việc và kết quả bàn giao của agent.

| Mã | Hạng mục | Phụ trách | Trạng thái | Mốc | Trở ngại |
|---|---|---|---|---|---|
| ELMS-000 | Kiểm tra kho mã và thiết lập cơ sở dự án | PM | Đã xác lập cơ sở | G0 PASS | DEC-001–003 đã được phê duyệt |

## Quy tắc ID
- `ELMS-000` dành riêng cho khởi tạo, kiểm tra kho mã và xác lập cơ sở dự án.
- Từ `ELMS-001` là các hạng mục sản phẩm và phát triển.
- Lỗi dùng mã `BUG-<n>` và liên kết hạng mục gốc. Quyết định dùng `DEC-<n>`. Rủi ro dùng `R-<n>`.

## Quyết định gần đây
Xem `DECISION_LOG.md`. Các quyết định mang nhãn `Proposed` hoặc `Confirm` vẫn chờ chủ dự án chấp thuận.

## Rủi ro và trở ngại
Xem `RISKS.md` và `ISSUES.md`.

## Bằng chứng kiểm tra giai đoạn lập kế hoạch

- Ngày 28/12, [78 mã UC](PLAN_INDEX.md) đã khớp giữa các bảng nghiệp vụ, thiết kế, kiểm thử và chỉ mục. 11 mã E2E có trong kế hoạch. Mức thực thi vẫn là 0/11. Tại thời điểm PM-09 chưa mở G1–G3.
- [DevOps](PLAN_OPERATIONS.md) xác nhận có .NET SDK 10.0.401. Sau PM-09 đã chốt bộ phiên bản tại docs/22_M1_DESIGN.md. Thư mục ban đầu không có Git.

- Ma trận và danh sách công việc chi tiết nằm tại `project-control/FUNCTIONAL_GAP_AUDIT.md`.
- Kiểm kê lúc 2026-12-25T15:58:36+07:00 ghi nhận 54 tệp hiển thị (53 Markdown và `MANIFEST.json`) cùng 9 tệp TOML cấu hình ẩn. Chưa tìm thấy tệp ứng dụng.
- QA chưa tìm thấy dự án để build hoặc kiểm thử. Chưa có ca kiểm thử chức năng nào được chạy.

## Việc tiếp theo
1. ELMS-010C.1 đạt G7 ngày 30/12/2026, xem [M1](M1.md). Chủ dự án yêu cầu commit và đẩy lên GitHub ngày 30/12/2026.
2. BUG-007 đã đóng ngày 29/12/2026, [QA](../evidence/BUG007/QA.md), [QC](../evidence/BUG007/QC.md) và [Security](../evidence/BUG007/SECURITY.md) PASS.
3. Tiếp theo là 010B.2, khóa quản trị và đặt lại mật khẩu, gồm ISSUE-021. Cần chủ dự án trả lời OPEN-06 trước khi chốt thiết kế.

Theo dõi [đợt M1](M1.md) và [backlog](BACKLOG.md). Mỗi phần việc qua G1–G7 riêng, sau đó nghiệm thu nội bộ hoặc chuẩn bị G8 theo mức độ hoàn thiện.
