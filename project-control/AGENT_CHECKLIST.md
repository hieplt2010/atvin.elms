# Checklist tiến độ theo vai trò ELMS

Theo dõi từng đầu việc theo mã Work Item và vai trò. PM quản lý trạng thái chính thức trong [Danh sách công việc](BACKLOG.md) và [Trạng thái dự án](STATUS.md). Điều kiện xét duyệt theo [các mốc G0–G9](../governance/02_STAGE_GATES.md).

## Sơ đồ chạy prompt cho PM

```mermaid
flowchart TD
    A["PM-00 · Xác lập cơ sở dự án và xét G0"] --> B["PM-08 · Kiểm tra khoảng trống F01–F16"]
    B --> C["PM-09 · Lập kế hoạch hoàn thiện theo phụ thuộc"]
    C --> D{"G0 đạt và kế hoạch được duyệt?"}
    D -- "Chưa" --> E["Xử lý trở ngại và xác nhận các quyết định còn mở"]
    E --> D
    D -- "Có" --> F["PM-07 · Chọn nhóm công việc theo sprint"]
    F --> G["PM-02 · Triển khai từng hạng mục qua G1–G7"]
    G --> H{"Còn hạng mục trong phạm vi?"}
    H -- "Có" --> F
    H -- "Đã hoàn tất" --> I["PM-10 · Nghiệm thu E2E-01–E2E-11"]
    I --> J{"Đủ bằng chứng nghiệm thu?"}
    J -- "Có lỗi" --> K["PM-03 · Sửa lỗi và kiểm tra lại độc lập"]
    K --> I
    J -- "Thiếu đầu vào" --> L["Ghi BLOCKED và bổ sung đầu vào"]
    L --> I
    J -- "Đủ" --> M["PM-05 · Đánh giá sẵn sàng phát hành G8"]
    M --> N{"G8 đạt và có phê duyệt phát hành?"}
    N -- "Chưa" --> O["Ghi NO-RELEASE và xử lý phần còn thiếu"]
    O --> M
    N -- "Có" --> P["Thực hiện theo quyền đã cấp và đóng hồ sơ G9"]
```

**Điểm tiếp tục hiện tại.** Đã có [kế hoạch PM-09](COMPLETION_PLAN.md). DEC-001–003 đã duyệt. G0 PASS, theo dõi [đợt đầu](M1.md). [Trạng thái dự án](STATUS.md)

| Prompt | Khi chạy | Kết quả cần ghi nhận |
|---|---|---|
| [PM-00](../prompts/00_PM_BOOTSTRAP_AUDIT.md) | Khởi động hoặc hoàn tất các phần G0 còn thiếu | Hiện trạng, phạm vi, quyết định còn mở và trạng thái G0 |
| [PM-08](../prompts/08_PM_FUNCTIONAL_GAP_AUDIT.md) | Rà soát toàn bộ sản phẩm hoặc khi cần làm mới kết quả | Ma trận F01–F16, khoảng trống và bằng chứng |
| [PM-09](../prompts/09_PM_FULL_PRODUCT_COMPLETION_PLAN.md) | Sau khi có kết quả PM-08 | Kế hoạch, thứ tự phụ thuộc, tiêu chí chấp nhận và quyết định cần duyệt |
| [PM-07](../prompts/07_PM_SPRINT_PLANNING.md) | Đầu mỗi sprint | Danh sách hạng mục theo ưu tiên, người phụ trách và mục tiêu sprint |
| [PM-02](../prompts/02_PM_FEATURE_DELIVERY.md) | Cho từng tính năng đã chọn | Hồ sơ triển khai, bàn giao, QA/QC độc lập và Security khi áp dụng |
| [PM-10](../prompts/10_PM_END_TO_END_ACCEPTANCE.md) | Khi có bản build và môi trường nghiệm thu | Kết quả E2E, bằng chứng và các lỗi cần kiểm tra lại |
| [PM-05](../prompts/05_PM_RELEASE_READINESS.md) | Trước quyết định phát hành | Kết luận RELEASE hoặc NO-RELEASE, trạng thái G8 và bằng chứng vận hành |

**Prompt theo tình huống**

- [PM-01](../prompts/01_PM_ONLY_TASK.md) là cửa vào chung khi người dùng giao một yêu cầu và để PM chọn quy trình phù hợp.
- [PM-03](../prompts/03_PM_BUGFIX.md) xử lý lỗi đã ghi nhận ở bất kỳ giai đoạn nào. Sau khi kiểm tra lại, quay về bước đã phát hiện lỗi.
- [PM-04](../prompts/04_PM_CHANGE_REQUEST.md) đánh giá thay đổi phạm vi. Sau khi có quyết định, quay về nơi cần cập nhật kế hoạch hoặc hạng mục.
- [PM-06](../prompts/06_PM_RESUME_AND_RECOVERY.md) đọc hồ sơ và tiếp tục từ bước dở dang khi phiên bị ngắt.

Sau mỗi prompt, PM đối chiếu kết quả, cập nhật checklist và ghi mốc chính thức trước khi chuyển bước.

## Biểu đồ tiến độ

### Tiến độ chung

Mỗi ô tương ứng một dòng theo dõi. Tổng cộng **13 dòng**.

- Hoàn tất lượt `█████░░░░░░░░` **5/13**
- Đang làm `░░░░░░░░░░░░░` **0/13**
- Bị chặn `█░░░░░░░░░░░░` **1/13**
- Chưa bắt đầu `███████░░░░░░` **7/13**

### Tiến độ theo vai trò

Mỗi ký hiệu tương ứng một dòng theo dõi. `■` Hoàn tất lượt · `▶` Đang làm · `!` Bị chặn · `·` Chưa bắt đầu.

| Vai trò | Biểu đồ | Tổng số dòng |
|---|---|---:|
| PM | ! | 1 |
| BA | ■·· | 3 |
| Architect | ■·· | 3 |
| Dev | ■· | 2 |
| QA | ■· | 2 |
| QC | ■· | 2 |
| Security | — | 0 |
| DevOps | — | 0 |

Biểu đồ tính theo dòng trong bảng, kể cả dòng gộp nhiều mã. «Hoàn tất lượt» tính cả các lượt đánh giá đã bàn giao có kết luận chưa đạt. PM cập nhật hai biểu đồ từ bảng sau mỗi lượt tổng hợp tiến độ.

## Đầu việc hiện tại và các bước chuẩn bị

| Mã | Agent | Đầu việc và điều kiện hoàn thành | Mốc | Trạng thái | Kết luận / Bằng chứng / Bước tiếp theo | Cập nhật |
|---|---|---|---|---|---|---|
| ELMS-000 | PM | Tổng hợp kết quả kiểm tra, xác lập cơ sở dự án và xác nhận chủ dự án | G0 | Bị chặn | Đã tổng hợp [báo cáo](FUNCTIONAL_GAP_AUDIT.md). G0 còn chờ xác minh. Xem [vấn đề đang mở](ISSUES.md). | Theo hồ sơ 2026-12-25 |
| ELMS-000 | BA | Kiểm kê F01–F16 và xác định khoảng trống UC/AC | G0 | Hoàn tất lượt | BLOCKED / NOT READY. Chuyển thiếu sót truy vết sang ELMS-001. | Theo hồ sơ 2026-12-25 |
| ELMS-000 | Architect | Đối chiếu kiến trúc, API, dữ liệu và quyền với hiện trạng | G0 | Hoàn tất lượt | BLOCKED / MISSING. Xem [báo cáo](FUNCTIONAL_GAP_AUDIT.md). | Theo hồ sơ 2026-12-25 |
| ELMS-000 | Dev | Kiểm kê mã nguồn, dự án build và bộ kiểm thử | G0 | Hoàn tất lượt | Chưa có thành phần triển khai. Xem [báo cáo](FUNCTIONAL_GAP_AUDIT.md). | Theo hồ sơ 2026-12-25 |
| ELMS-000 | QA | Xác định khả năng kiểm thử F01–F16 và E2E-01–E2E-11 | G0 | Hoàn tất lượt | BLOCKED / NOT VERIFIED. Chưa chạy E2E. | Theo hồ sơ 2026-12-25 |
| ELMS-000 | QC | Rà soát truy vết và bằng chứng độc lập | G0 | Hoàn tất lượt | BLOCKED / QC FAIL. Xem [báo cáo](FUNCTIONAL_GAP_AUDIT.md). | Theo hồ sơ 2026-12-25 |
| ELMS-001 | BA | Lập danh mục UC, câu chuyện người dùng và AC truy vết được cho 78 nhóm chức năng | G1 | Chưa mở G1 | Đã có bản nháp PM-09, chờ chốt nghiệp vụ. | — |
| ELMS-003/004 | BA | Chốt yêu cầu phân quyền và quy tắc tài sản trước bàn giao | G1 | Chưa bắt đầu | Bàn giao ma trận quyền và tiêu chí chấp nhận. | — |
| ELMS-003/004/005 | Architect | Thiết kế phạm vi dữ liệu, mô hình tài sản và lập ADR tính giá tồn kho | G2 | Chưa bắt đầu | Bàn giao thiết kế có truy vết và ADR để xét duyệt. | — |
| ELMS-002 | Architect | Thiết kế bộ dự án, migration và quy trình build/kiểm thử | G2 | Chưa bắt đầu | Bàn giao thiết kế để PM xét G3. | — |
| ELMS-002 | Dev | Tạo bộ dự án chạy được và bàn giao bằng chứng build, kiểm thử, migration | G4 | Chưa bắt đầu | Thực hiện sau G3 theo phụ thuộc trong danh sách công việc. | — |
| ELMS-006/007 | QA | Lập ca kiểm thử theo AC, chạy kiểm thử chức năng và E2E | G5 | Chưa bắt đầu | Ghi môi trường, lệnh, kết quả từng ca và kết luận độc lập. | — |
| ELMS-007 | QC | Đối chiếu truy vết từ yêu cầu đến bằng chứng và rà soát tài liệu | G6 | Chưa bắt đầu | Báo cáo thiếu sót và kết luận độc lập với QA. | — |

## Checklist áp dụng cho mỗi Work Item triển khai

PM sao chép các đầu việc áp dụng vào bảng tiến độ, gắn mã Work Item thực tế và tách riêng từng đầu việc cần theo dõi.

| Agent | Checklist bàn giao | Mốc |
|---|---|---|
| PM | ☐ Giao đầu việc, xác nhận phụ thuộc và điều kiện triển khai. ☐ Tổng hợp kết luận, xử lý trở ngại và quyết định chuyển mốc hoặc đóng việc. | G0, G3, G8, G9 |
| BA | ☐ Xác định tác nhân, luồng chính và ngoại lệ. ☐ Gắn mã UC/AC và xác nhận quy tắc nghiệp vụ, phạm vi dữ liệu. | G1 |
| Architect | ☐ Liên kết thiết kế với UC/AC. ☐ Chốt API, lược đồ, phân quyền, migration, khả năng hoàn tác và ADR khi áp dụng. | G2 |
| Dev | ☐ Triển khai theo phạm vi đã duyệt. ☐ Bàn giao tệp thay đổi, lệnh build/kiểm thử, mã thoát, kết quả và hạn chế. | G4 |
| QA | ☐ Chạy ca hợp lệ, ca từ chối, ca biên và hồi quy. ☐ Ghi bằng chứng, lỗi và kết quả kiểm tra lại. | G5 |
| QC | ☐ Rà soát truy vết, tài liệu và bằng chứng độc lập. ☐ Ghi các điểm chưa phù hợp và kết quả rà soát lại. | G6 |
| Security | ☐ Rà soát quyền, phạm vi dữ liệu và các rủi ro áp dụng. ☐ Ghi phát hiện, bằng chứng và kết quả kiểm tra lại. | G7 |
| DevOps | ☐ Chuẩn bị gói phát hành và cấu hình. ☐ Xác minh migration, sao lưu/khôi phục, hoàn tác và kiểm tra nhanh. | G8 |

## Cách cập nhật

1. PM tạo dòng khi giao việc và chỉ rõ agent phụ trách. Agent ghi **Đang làm** khi bắt đầu.
2. Trước khi bàn giao, agent ghi **Hoàn tất lượt** hoặc **Bị chặn**, giờ cập nhật kèm múi giờ, bằng chứng và bước tiếp theo. Nếu có đánh giá, giữ kết luận gốc như `PASS`, `FAIL` hoặc `BLOCKED` trong cột kết luận. Hoàn tất lượt đánh giá và đạt tiêu chí là hai thông tin riêng.
3. Agent chỉ cập nhật dòng được giao. Khi được giao chỉ đọc, thiếu quyền ghi hoặc chạy song song với agent khác, gửi nội dung cập nhật trong bàn giao để PM ghi thay. Khi kiểm tra lại, giữ kết quả cũ trong hồ sơ bàn giao hoặc bằng chứng liên kết.
4. PM đối chiếu checklist với bằng chứng trước khi chuyển mốc hoặc đóng Work Item.

## ELMS-000 · Kiểm tra điều phối ngày 28/12/2026

PM ghi thay các agent chỉ đọc. [Bằng chứng và bước tiếp theo](HANDOFF_LOG.md#runtime-2812).

| Vai trò | Bắt đầu | Trạng thái | Kết quả |
|---|---|---|---|
| PM | 14:35:10 | Hoàn tất lượt 2026-12-28T14:39:13+07:00 | Điều phối PASS, G0 PENDING |
| BA | 14:35:25 | Hoàn tất 14:35:25 | BR-006, BR-010, BA-03, AC-01–03. Sau đó xác nhận BA28 |
| QC | 14:35:30 | Hoàn tất 14:35:31 | G0 và README cần sửa |
| Architect | 14:36:09 | Hoàn tất 14:36:09 | PM gốc duy nhất, tránh giao trùng |
| Dev | 14:36:13 | Hoàn tất 14:36:13 | Chưa có dự án build |
| Security | 14:36:18 | Kiểm tra lại 14:38:35 | Đã xử lý quyền phát hành, PASS tài liệu |
| DevOps | 14:36:24 | Hoàn tất 14:36:47 | 9 TOML hợp lệ, 7 đường dẫn đúng |
| QA | 14:38:26 | Hoàn tất 14:38:26 | PASS rà soát tài liệu, 4 tình huống |
| QC kiểm tra lại | 14:38:31 | Hoàn tất 14:38:31 | PASS tài liệu điều phối |

Giờ địa phương UTC+07. Các lượt kiểm tra trên không xét G5–G7.

## ELMS-000 · PM-09 ngày 28/12/2026

| Vai trò | Thời gian UTC+07 | Trạng thái | Bàn giao |
|---|---|---|---|
| PM | 14:51:52–14:56:41 | Đã trình duyệt | [Kế hoạch](COMPLETION_PLAN.md), chờ DEC-001–003 |
| BA | 14:52:06–14:53:50 | Hoàn tất lượt | [78 UC và AC](PLAN_BUSINESS.md), chưa duyệt G1 |
| Architect | 14:52:14–14:55:10 | Hoàn tất lượt | [78 thiết kế đề xuất](PLAN_DESIGN.md), chưa duyệt G2 |
| Dev | 14:52:26–14:52:40 | Hoàn tất lượt | 78 nhóm, tách phụ thuộc 050/060 và 090/110 |
| QA | 14:52:21–14:55:01 | Hoàn tất lượt | [78 ca dự kiến](PLAN_TESTS.md), chưa chạy |
| QC | 14:55:10–14:56:18 | PASS kế hoạch đề xuất | [Kiểm tra lại](HANDOFF_LOG.md), chưa xét G6 |
| Security | 14:52:35–14:52:40 | Hoàn tất lượt | [Rủi ro và ca thử âm](COMPLETION_PLAN.md), chưa xét G7 |
| DevOps | 14:52:31–14:53:53 | Hoàn tất lượt | [Kiểm kê môi trường và vận hành](PLAN_OPERATIONS.md), chưa build |

## M1 · ELMS-001 đến 006 và 010 · 28/12/2026 +07

| Vai trò | Bắt đầu | Phạm vi | Bàn giao |
|---|---|---|---|
| PM | 14:59 | G0 và điều phối | 15:25:10 [đạt G7 phần đầu](M1.md) |
| BA | 14:59:26 | 001, 003, 004, 005, 002, 006, 010 | Hoàn tất 15:00:27, [12 AC](../docs/21_M1_REQUIREMENTS.md) |
| Architect | 14:59:38 | 005, 002, G2 sau G1 | 15:02:39 [thiết kế](../docs/22_M1_DESIGN.md) |
| DevOps | 14:59:37 | Kiểm tra công cụ 002 | 14:59:50 có Node 22, [bằng chứng](M1.md) |
| Dev API | 15:03:18 | 002, 006, 010 | 15:17:30 [API](../src/server/EVIDENCE.md) |
| Dev UI | 15:03:22 | 002, 006, 010 | 15:16:52 [UI](../src/web/EVIDENCE.md) |
| QA | 15:18:14 | Kiểm thử | 15:23:23 [G5 PASS](../evidence/m1/QA.md) |
| QC | 15:18:50 | Truy vết | 15:21:00 [G6 FAIL](../evidence/m1/QC.md), BUG-002 |
| Security | 15:18:56 | Phân quyền | 15:21:14 [G7 PASS](../evidence/m1/SECURITY.md), lưu ý thấp về mật khẩu demo |
| DevOps chạy thử | 15:03:55 | ELMS-002A/006A, khởi động và kiểm thử cục bộ | 15:05:14 [script](../scripts/Start-Demo.ps1), chờ tích hợp |
| BA quản trị | 15:04:08 | ELMS-010B–D, 120A | 15:05:46 [17 AC](../docs/23_IAM_ADMIN_REQUIREMENTS.md) |
| Architect quản trị | 15:06:08 | ELMS-010B–D, 120A | 15:09:39 [thiết kế và phụ thuộc](../docs/24_IAM_ADMIN_DESIGN.md) |
| DevOps kiểm tra khởi động lại | 15:12:15 | ELMS-002A, SQLite | 15:12:35 [lần đầu](../evidence/m1/restart.md) |
| Dev UI BUG-002 | 15:21:15 | ELMS-006A/010A | 15:22:12 [8 ca mới](../src/web/e2e/matrix.spec.ts) |
| QA BUG-002 | 15:23:55 | AC-M1-09 | 15:24:46 [QA PASS](../evidence/m1/QA.md) |
| QC BUG-002 | 15:23:47 | AC-M1-09 | 15:24:03 [QC PASS](../evidence/m1/QC.md) |

## M1 · ELMS-010B.1 · AC-010B-01 · UTC+07

| Vai trò | Phạm vi | Trạng thái |
|---|---|---|
| PM | Điều phối | G3 PASS 15:25:10, G4 PASS 15:29:30 theo [M1](M1.md). [Bàn giao](HANDOFF.md) 17:05 |
| Dev API | Đổi mật khẩu và thu hồi phiên | Hoàn tất lượt 15:28:42, 16/16, [bằng chứng](../src/server/EVIDENCE.md) |
| Dev UI | Màn hình tài khoản và E2E | Hoàn tất lượt 15:27:28, 7/7, [bằng chứng](../src/web/EVIDENCE.md) |
| DevOps | ISSUE-009, đồng bộ hướng dẫn demo | Hoàn tất lượt 15:26:30, 11/11, [M1](M1.md) |
| Dev | BUG-003, BUG-005, BUG-006 | Hoàn tất lượt 29/12 09:52, [máy chủ](../src/server/EVIDENCE.md), [giao diện](../src/web/EVIDENCE.md) |
| QA | Kiểm thử nghiệp vụ | Lượt 1 [PASS](../evidence/010B1/QA.md). 29/12 bị BLOCKED do ổ C: đầy, chạy lại 10:51 [PASS](../evidence/010B1/QA_R2.md). Còn mở QA-04, QA-05, theo dõi QA-06 |
| QC | Truy vết và hồi quy | Lượt 1 [FAIL](../evidence/010B1/QC.md). Lượt 2, 29/12 10:25 [PASS](../evidence/010B1/QC_R2.md) |
| Security | Quyền phiên, dữ liệu nhạy cảm | Lượt 1 [PASS](../evidence/010B1/SECURITY.md) kèm F-01, F-02. Lượt 2, 29/12 10:35 [PASS](../evidence/010B1/SECURITY_R2.md), F-01 và F-02 đóng |

## BUG-007 · ELMS-010A · AC-M1-11 · 29/12/2026 +07

| Vai trò | Phạm vi | Trạng thái |
|---|---|---|
| PM | Chốt phạm vi, xác minh, xét gate | G4 11:36, đóng BUG-007 theo [M1](M1.md) |
| Dev | Branches.cs, Program.cs, AbortTests.cs | Hoàn tất lượt 11:34, 28/28, [bằng chứng](../src/server/EVIDENCE.md) |
| QA | Kiểm thử nghiệp vụ và hồi quy | Hoàn tất lượt 11:41, [PASS](../evidence/BUG007/QA.md) |
| QC | Truy vết và thử đột biến | Hoàn tất lượt 11:57, [PASS](../evidence/BUG007/QC.md), QC7-01 thành BUG-008 |
| Security | Phân quyền, đăng xuất, tải | Hoàn tất lượt 11:56, [PASS](../evidence/BUG007/SECURITY.md) |

## ELMS-010C.1 · AC-IAM-01/02, AC-010C-01…04 · 29/12/2026 +07

| Vai trò | Phạm vi | Trạng thái |
|---|---|---|
| PM | Phạm vi, gate, tích hợp | G2 và G3 PASS 15:08 theo [M1](M1.md). G4 PASS 15:35. G5, G6, G7 PASS, chốt 09:24 ngày 30/12 |
| Architect | Đặc tả chốt tại [thiết kế](../docs/24_IAM_ADMIN_DESIGN.md) và [API](../docs/07_API_SPEC.md) | Hoàn tất, đã bàn giao. Bị ngắt một lần do hết giới hạn sử dụng |
| Dev API | Migration, quyền, endpoint | Xong lượt 1 lúc 15:29, .NET 56/56. Sửa BUG-009 lúc 21:47, 59/59. Bổ sung kiểm thử BUG-010 lúc 00:56 ngày 30/12, 71/71, [bằng chứng](../src/server/EVIDENCE.md) |
| Dev UI | Màn hình quản trị, E2E | Xong lượt 1 lúc 15:24, Vitest 30/30, [bằng chứng](../src/web/EVIDENCE.md). E2E trên API thật do PM chạy 15:33, mã thoát 0 |
| QA | AC, biên, vai trò, E2E, hồi quy | Hoàn tất 22:17, [PASS](../evidence/010C1/QA.md). E2E 18/18, .NET 59/59, Vitest 30/30 |
| QC | Truy vết, tài liệu, thử đột biến | Lượt 1 [FAIL](../evidence/010C1/QC.md) 23:04. Lượt 2 [PASS](../evidence/010C1/QC_R2.md) 09:23 ngày 30/12, BUG-010 đóng |
| Security | Tự nâng quyền, lộ dữ liệu, cạnh tranh | Lượt 1 [PASS](../evidence/010C1/SECURITY.md) 21:42, phát hiện BUG-009. Lượt 2 [PASS](../evidence/010C1/SECURITY_R2.md) 21:59, BUG-009 đóng |
