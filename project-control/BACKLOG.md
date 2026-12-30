# Danh sách công việc ELMS

PM quản lý danh sách này. Mỗi hạng mục cần mã riêng, người phụ trách, mức ưu tiên, tiêu chí chấp nhận và mốc xét duyệt.

| Mã | Hạng mục / Tính năng | Ưu tiên | Phụ trách | Trạng thái | Phụ thuộc |
|---|---|---|---|---|---|
| ELMS-000 | Kiểm tra kho mã và thiết lập cơ sở ban đầu | P0 | PM | G0 PASS | — |
| ELMS-001 | Danh mục UC ổn định, câu chuyện người dùng, AC cho từng UC và truy vết F01–F16 | P0 | BA | G1 cơ sở đạt | ELMS-000 |
| ELMS-002 | Bộ dự án .NET/Angular/SQLite chạy được, migration và nền tảng build/kiểm thử | P0 | Kiến trúc sư/Dev | 002A đạt G7 | ELMS-001, ELMS-003, ELMS-005 |
| ELMS-003 | Ma trận quyền, phạm vi dữ liệu, thiết kế kiểm tra dữ liệu và nhật ký dùng chung | P0 | BA/Kiến trúc sư | G2 phần đọc chi nhánh | ELMS-001 |
| ELMS-004 | Chốt vòng đời tài sản trước bàn giao và mô hình phạm vi hợp đồng | P0 | BA/Kiến trúc sư | Đã duyệt ADR-M1-004 | ELMS-001 |
| ELMS-005 | Phê duyệt ADR chọn phương pháp tính giá tồn kho | P0 | Kiến trúc sư/PM | Đã duyệt ADR-M1-005 | ELMS-000 |
| ELMS-006 | Nền tảng kiểm thử tự động và chuỗi truy vết UC → AC → ca kiểm thử | P0 | QA | 006A đạt G7 | ELMS-001, ELMS-002 |
| ELMS-007 | Tự động hóa E2E-01–E2E-11, bằng chứng kiểm tra thủ công và nghiệm thu phát hành | P0 | QA/QC | Đề xuất | ELMS-006, hoàn tất F01–F16 |
| ELMS-010 | Định danh, người dùng, vai trò, chi nhánh và phân quyền | P0 | BA | 010A, 010B.1 và 010C.1 đạt G7. Phần còn lại chưa có mã | ELMS-002, ELMS-003, ELMS-006 |
| ELMS-020 | Khách hàng, địa điểm, mẫu sản phẩm và tài sản thang máy | P0 | BA | Đề xuất | ELMS-010, ELMS-120, ELMS-130 (F16-01) |
| ELMS-030 | CRM, báo giá và phạm vi hợp đồng theo tài sản | P1 | BA | Đề xuất | ELMS-020, ELMS-004 |
| ELMS-040 | Dự án, lắp đặt, kiểm định và bàn giao | P1 | BA | Đề xuất | ELMS-030 |
| ELMS-050 | Bảo hành, kế hoạch bảo trì và lệnh dịch vụ | P0 | BA | Đề xuất | ELMS-040 cho F07-01–02, lõi ELMS-060 cho phần còn lại |
| ELMS-060 | Thực hiện dịch vụ, xếp lịch kỹ thuật viên và báo cáo công việc | P0 | BA | Đề xuất | ELMS-050 (F07-01–02), ELMS-030 |
| ELMS-070 | PWA ngoại tuyến và đồng bộ cho kỹ thuật viên | P1 | Kiến trúc sư | Đề xuất | ELMS-060, ELMS-100 |
| ELMS-080 | Cổng khách hàng | P2 | BA | Đề xuất | ELMS-030, ELMS-050, ELMS-060, ELMS-120 |
| ELMS-090 | Khung bảng điều khiển, bộ lọc và xuất CSV (F15-01, 10) | P2 | BA | Đề xuất | ELMS-070, ELMS-080, ELMS-100 |
| ELMS-100 | Kho, phụ tùng, sổ kho và chi phí sửa chữa (F10–F11) | P0 | BA | Đề xuất | ELMS-005, ELMS-040, ELMS-050, ELMS-060 |
| ELMS-110 | Công thức, truy nguồn và đối soát KPI (F15-02–09) | P1 | BA | Đề xuất | ELMS-090, ELMS-100 |
| ELMS-120 | Thông báo, tài liệu, outbox và nhật ký (F14) | P1 | BA/Kiến trúc sư | Đề xuất | ELMS-010 |
| ELMS-130 | Cấu hình, nhập/xuất và dữ liệu demo tái lập (F16) | P1 | BA/Kiến trúc sư | Đề xuất | ELMS-010, ELMS-120 cho cấu hình, ELMS-110 cho nhập và demo |

[Kế hoạch PM-09](COMPLETION_PLAN.md) phân rã từng hạng mục theo mã UC và mốc. Phụ thuộc theo phần trong bảng áp dụng trước khi tích hợp toàn bộ phân hệ.

Kế hoạch đã duyệt theo DEC-001. ELMS-000 dành cho kiểm tra và thiết lập nền tảng ban đầu. Từ ELMS-001 là các hạng mục thực hiện. PM gom đề xuất phạm vi, trình tự và tiêu chí chấp nhận để trình duyệt một lần. Trong phạm vi đã duyệt, PM tự điều phối.

**ELMS-000 · Kiểm tra điều phối** — AC-01 PM tự chọn và chờ agent, không cần người dùng gọi vai trò. AC-02 PM gom quyết định vượt quyền và tiếp tục phần độc lập. AC-03 PM tự giao sửa và kiểm tra lại khi có lỗi. [Bằng chứng](HANDOFF_LOG.md#runtime-2812).

## Đợt M1 đang thực hiện

[ELMS-002A, 006A, 010A](M1.md) là các phần việc nền tảng trực thuộc 002, 006 và 010. Trạng thái của phần việc không thay cho kết luận của cả nhóm.

| Việc kế tiếp | Phạm vi | Phụ thuộc | Chủ trì | Trạng thái |
|---|---|---|---|---|
| ELMS-010B | Tự đổi và khôi phục mật khẩu, khóa và đặt lại có kiểm soát | 010A, quyền quản trị cho thao tác quản trị | Dev | 010B.1 đạt G7 ngày 29/12/2026. Phần còn lại chưa có mã |
| ELMS-010C | Quản trị vai trò, ma trận và cấp phạm vi | 010A, 003 | Architect | 010C.1 đạt G7 ngày 30/12/2026 |
| ELMS-010D | Đơn vị, đội, nhân viên, kỹ năng và ca làm việc. Gồm liên kết tài khoản với nhân viên nhận từ AC-010C-01 (DEC-010C-01) | 010C | Architect | Đã có thiết kế |
| ELMS-120A | Tra cứu nhật ký theo phạm vi | 010A, 010C | Architect | Đã có thiết kế |

**Cập nhật 29/12/2026.** BUG-007 đã đóng. Trước khi mở ra ngoài máy cục bộ cần xử lý BUG-008, ISSUE-012, ISSUE-013 và ISSUE-014, xem [ISSUES](ISSUES.md). 010B.2, 010D và 120A mới có yêu cầu và thiết kế.

## Kết quả kiểm tra khoảng trống chức năng ngày 2026-12-25

- Độ bao phủ triển khai: `0/16` phân hệ và `0/78` nhóm chức năng. F01–F16 đều `MISSING`.
- Đã xác minh `0/78` nhóm chức năng. Có `0/11` kịch bản E2E đạt.
- Vấn đề chặn phát hành gồm thiếu ứng dụng và bộ build/kiểm thử, thiếu mã UC và truy vết đến câu chuyện người dùng và AC, chưa chốt cách tính giá tồn kho và vòng đời tài sản, chưa có kết quả QA/QC đạt.
- Ước lượng tương đối: ELMS-001 `XL`, ELMS-002 `XL`, ELMS-003 `L`, ELMS-004 `M`, ELMS-005 `S`, F01–F03 `XL`, F04–F09 `XXL`, F10–F12 `XXL`, F13–F16 `XL–XXL`, ELMS-006/007 `XL`.
- Ma trận và bằng chứng chi tiết nằm tại `project-control/FUNCTIONAL_GAP_AUDIT.md`.


## Phạm vi chức năng mở rộng v2.3
- [ ] F01 IAM và tổ chức
- [ ] F02 Khách hàng và địa điểm
- [ ] F03 Danh mục sản phẩm và tài sản thang máy
- [ ] F04 CRM và báo giá, khảo sát và vòng đời báo giá
- [ ] F05 Hợp đồng và thỏa thuận dịch vụ, phụ lục, gia hạn và phạm vi theo tài sản
- [ ] F06 Dự án và lắp đặt, kiểm định và bàn giao
- [ ] F07 Bảo hành, chính sách và xử lý yêu cầu
- [ ] F08 Lập kế hoạch bảo trì, kỳ bảo trì và đổi lịch
- [ ] F09 Tiếp nhận dịch vụ, sửa chữa và FSM
- [ ] F10 Kho và phụ tùng, sổ kho và quản lý vật tư giao kỹ thuật viên
- [ ] F11 Quản lý chi phí dự toán và thực tế cho dịch vụ và dự án
- [ ] F12 PWA ngoại tuyến cho kỹ thuật viên, đồng bộ, vật tư và chi phí
- [ ] F13 Cổng khách hàng, phân quyền dữ liệu
- [ ] F14 Thông báo, tài liệu và nhật ký
- [ ] F15 Bảng điều khiển, KPI và báo cáo
- [ ] F16 Cấu hình và xử lý dữ liệu demo
- [ ] E2E-01 đến E2E-11 được nghiệm thu
