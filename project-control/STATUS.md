# Trạng thái dự án ELMS

- Trạng thái chung: Đang thực hiện M1.
- Giai đoạn hiện tại: Đã kiểm tra độ đầy đủ chức năng, đã lập [kế hoạch PM-09](COMPLETION_PLAN.md), đã duyệt [DEC-001–003](DECISION_LOG.md).
- Mốc hiện tại: G0 PASS lúc 14:59 +07 ngày 28/12/2026. G1–G7 PASS cho 002A, 006A, 010A. 010B.1 đã được ghi G4 PASS lúc 15:29:30, chưa có kết quả G5, G6, G7.
- Chủ sản phẩm / người phê duyệt: Người giao việc theo DEC-001.
- PM: Codex chính điều phối các vai trò.
- Bàn giao: **HANDOFF READY** ngày 28/12/2026, tạm dừng nhận việc mới. Xem [bản bàn giao](HANDOFF.md) và [báo cáo kiểm thử](TEST_REPORT.md).
- Cập nhật lần cuối: 2026-12-28 khoảng 17:05 +07 (bàn giao).

## Điều phối ngày 28/12/2026

PM là đầu mối duy nhất. Kiểm tra điều phối trong phiên PASS, 7/7 vai trò đã trả kết quả. QA, QC và Security PASS trong phạm vi tài liệu điều phối. Xem [kết quả kiểm tra runtime](HANDOFF_LOG.md#runtime-2812). G0 đã được xét lại sau phê duyệt.

## Trạng thái khi bàn giao

| Nhóm | Phần việc |
|---|---|
| Đã đạt G7 | 002A, 006A, 010A |
| Đang làm dở | 010B.1, mã xong, chờ QA, QC, Security độc lập |
| Chưa có mã | 010B.2, 010C, 010D, 120A, ELMS-020 đến 130, 007 |

Chạy lại lúc 16:56–17:00 trên bản sao: .NET 16/16, Angular 7/7, Playwright 17 ca, khởi động lại SQLite đạt. Kết quả này không thay cho G5–G7. Mã nguồn đã có trên [GitHub](https://github.com/hieplt2010/atvin.elms), nhánh main, commit nền a79afb8.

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
Trước hết cho QA, QC và Security kiểm tra độc lập 010B.1 theo [bản bàn giao](HANDOFF.md).

Theo dõi [đợt M1](M1.md) và [backlog](BACKLOG.md). Mỗi phần việc qua G1–G7 riêng, sau đó nghiệm thu nội bộ hoặc chuẩn bị G8 theo mức độ hoàn thiện.
