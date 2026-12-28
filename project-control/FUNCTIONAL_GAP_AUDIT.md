# Kiểm tra khoảng trống chức năng ELMS — ELMS-000

- Thời điểm kiểm tra: 2026-12-25, UTC+07:00
- Phạm vi: F01–F16, 78 nhóm chức năng, E2E-01–E2E-11
- Vai trò: PM, BA, kiến trúc sư, Dev (chỉ đọc), QA và QC
- Phạm vi chỉnh sửa: tài liệu quản lý dự án. Mã nguồn và dữ liệu ứng dụng được giữ nguyên.
- Kết luận chung: **Bị chặn (`BLOCKED`)**

## Tổng quan độ bao phủ

| Chỉ số | Kết quả |
|---|---:|
| Phân hệ đã triển khai và xác minh | 0/16 (0%) |
| Phân hệ đã triển khai, chưa xác minh | 0/16 |
| Phân hệ triển khai một phần | 0/16 |
| Phân hệ chưa triển khai | 16/16 (100%) |
| Nhóm chức năng đã triển khai và xác minh | 0/78 (0%) |
| Mã UC ổn định có truy vết đầy đủ | 0/78 (0%) |
| Kịch bản E2E đạt | 0/11 (0%) |

Thư mục hiện chứa bộ tài liệu khởi tạo và quản lý dự án. Chưa có mã ứng dụng, cấu hình build, dự án Angular, mã xử lý endpoint, thực thể, migration, cơ sở dữ liệu SQLite, dự án kiểm thử, lệnh tạo dữ liệu mẫu hoặc mã báo cáo. Độ bao phủ chỉ tính theo bằng chứng triển khai thực tế.

## Ma trận bằng chứng F01–F16

Dấu `—` biểu thị chưa có bằng chứng triển khai. Cột báo cáo được theo dõi riêng theo yêu cầu kiểm tra.

| Phân hệ | Nhóm chức năng | UI | API | DB | Phân quyền | Kiểm tra dữ liệu | Nhật ký | Kiểm thử | Dữ liệu mẫu/demo | Báo cáo | Trạng thái |
|---|---:|---|---|---|---|---|---|---|---|---|---|
| F01 IAM và tổ chức | 4 | — | — | — | — | — | — | — | — | — | MISSING |
| F02 Khách hàng và địa điểm | 4 | — | — | — | — | — | — | — | — | — | MISSING |
| F03 Danh mục sản phẩm và tài sản thang máy | 5 | — | — | — | — | — | — | — | — | — | MISSING |
| F04 CRM và báo giá | 6 | — | — | — | — | — | — | — | — | — | MISSING |
| F05 Hợp đồng và thỏa thuận dịch vụ | 5 | — | — | — | — | — | — | — | — | — | MISSING |
| F06 Dự án và lắp đặt | 5 | — | — | — | — | — | — | — | — | — | MISSING |
| F07 Bảo hành | 4 | — | — | — | — | — | — | — | — | — | MISSING |
| F08 Lập kế hoạch bảo trì | 3 | — | — | — | — | — | — | — | — | — | MISSING |
| F09 Tiếp nhận dịch vụ, sửa chữa và FSM | 7 | — | — | — | — | — | — | — | — | — | MISSING |
| F10 Kho và phụ tùng | 6 | — | — | — | — | — | — | — | — | — | MISSING |
| F11 Quản lý chi phí | 5 | — | — | — | — | — | — | — | — | — | MISSING |
| F12 PWA ngoại tuyến cho kỹ thuật viên | 3 | — | — | — | — | — | — | — | — | — | MISSING |
| F13 Cổng khách hàng | 4 | — | — | — | — | — | — | — | — | — | MISSING |
| F14 Thông báo, tài liệu và nhật ký | 4 | — | — | — | — | — | — | — | — | — | MISSING |
| F15 Bảng điều khiển, KPI và báo cáo | 10 | — | — | — | — | — | — | — | — | — | MISSING |
| F16 Cấu hình và xử lý dữ liệu | 3 | — | — | — | — | — | — | — | — | — | MISSING |
| **Tổng** | **78** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **16 MISSING** |

Các nhóm được đối chiếu theo thứ tự với 78 mục ở `docs/15_FUNCTIONAL_CATALOG.md:5-113`. Việc thiếu danh mục mã UC ổn định, câu chuyện người dùng và tiêu chí chấp nhận (AC) cho từng UC là vấn đề cản trở triển khai.

## Bằng chứng đã đối chiếu

- `README.md` xác định đây là bộ tài liệu khởi tạo Codex Agent Team. Bằng chứng triển khai phải được kiểm tra riêng.
- `docs/15_FUNCTIONAL_CATALOG.md:3-113` định nghĩa F01–F16 và yêu cầu UI, API, lưu trữ, phân quyền, kiểm tra dữ liệu, nhật ký, kiểm thử và báo cáo liên quan.
- `docs/19_REQUIREMENT_TRACEABILITY.md:3-36` yêu cầu mã UC ổn định và chuỗi truy vết đầy đủ. Tên menu, tên tệp, TODO, dữ liệu gán cứng, nội dung tĩnh và kết quả chỉ chạy giả lập đều không đủ để nghiệm thu.
- `docs/20_END_TO_END_ACCEPTANCE.md:5-36` định nghĩa E2E-01–E2E-11. Chưa có bộ kiểm thử chạy được hoặc kết quả tương ứng.
- `governance/11_FUNCTIONAL_COMPLETENESS_REVIEW.md` yêu cầu UI, API, nghiệp vụ, lưu trữ, phân quyền, kiểm tra dữ liệu, nhật ký, kiểm thử, dữ liệu mẫu/demo và đánh giá tác động liên quan.
- Kiểm kê chưa tìm thấy `.sln`, `.csproj`, `.cs`, dự án Angular, cây mã nguồn, migration, DB hoặc tệp kiểm thử. Tệp hiển thị duy nhất ngoài Markdown là `MANIFEST.json`. Các tệp ẩn TOML dùng để cấu hình agent.

Lệnh kiểm tra trên Windows PowerShell 5.1.26100.9818

```powershell
rg --files -g '!**/.git/**'
rg --files -g '*test*' -g '*spec*' -g '*.sln' -g '*.csproj' -g 'package.json' -g 'angular.json' -g 'playwright.config.*' -g 'cypress.config.*' -g '*.feature' -g '*.http' -g '!**/.git/**'
```

Lệnh đầu liệt kê tài liệu quản lý và `MANIFEST.json`. Lệnh thứ hai không tìm thấy dự án có thể build hoặc kiểm thử. Vì vậy, đợt này chưa chạy build hay kiểm thử chức năng.

## Kết luận độc lập

- BA ghi nhận `BLOCKED / NOT READY`. Cả 78 nhóm chức năng đều thiếu mã UC ổn định và AC riêng. Danh sách công việc ban đầu mâu thuẫn với phạm vi bắt buộc của F10/F11/F15.
- Kiến trúc sư ghi nhận `BLOCKED / MISSING`. Độ bao phủ là 0/16. Chưa có đặc tả đủ chi tiết và thành phần thực thi cho API, lược đồ dữ liệu, quyền và xử lý ngoại tuyến.
- Dev kiểm tra chỉ đọc và ghi nhận F01–F16 đều `MISSING`, 0/78 nhóm có triển khai và chưa có dự án để build hoặc kiểm thử.
- QA ghi nhận `BLOCKED / NOT VERIFIED`. Đã xác minh 0/16 phân hệ, 0/11 E2E đạt. Chưa thể mở G5.
- QC ghi nhận `BLOCKED / QC FAIL`. Độ bao phủ truy vết là 0%. Chưa đủ điều kiện phát hành.

## Vấn đề cản trở phát hành và mâu thuẫn

1. **Cản trở** — Chưa có ứng dụng chạy được, lưu trữ, migration, dữ liệu mẫu hoặc bộ kiểm thử nền tảng.
2. **Cản trở** — Chưa truy vết được 78 nhóm chức năng theo chuỗi UC → câu chuyện người dùng → AC → UI/API/DB/quyền/kiểm thử/demo/bằng chứng.
3. **Cản trở** — Cả 11 kịch bản E2E đều chưa chạy.
4. **Nghiêm trọng** — Danh sách công việc từng xếp F10/F11/F15 vào tương lai. Đợt kiểm tra đã đưa các phân hệ này về phạm vi bắt buộc.
5. **Cao** — Chưa chốt phương pháp tính giá tồn kho, ảnh hưởng tới định giá và báo cáo chi phí.
6. **Cao** — E2E-01 và quy tắc kích hoạt khi bàn giao chưa làm rõ cách biểu diễn tài sản trước bàn giao.
7. **Cao** — Đặc tả API, DB và phân quyền chưa đủ chi tiết để triển khai F01–F16, đặc biệt là F10–F16.

## Thứ tự hoàn thiện đề xuất

### Danh sách công việc theo mức độ

| Hạng mục còn thiếu | Mức độ | Phụ thuộc | Ước lượng tương đối |
|---|---|---|---:|
| Danh mục UC, câu chuyện người dùng, AC và truy vết 78 nhóm | Cản trở | Xác nhận phạm vi sản phẩm | XL |
| Bộ dự án .NET/Angular/SQLite chạy được, migration và nền tảng build/kiểm thử | Cản trở | Danh mục UC và quyết định kiến trúc | XL |
| Bằng chứng kiểm thử chức năng, quyền và E2E-01–11 liên kết với UC | Chặn phát hành | F01–F16 đã triển khai | XL |
| Nền tảng IAM, phân quyền, phạm vi dữ liệu, kiểm tra dữ liệu và nhật ký | Nghiêm trọng | Đặc tả triển khai và bộ dự án nền tảng | XL |
| Dữ liệu danh mục và nền tảng nghiệp vụ F02–F03 | Nghiêm trọng | F01 | XL |
| Vòng đời nghiệp vụ và kiểm soát chuyển trạng thái F04–F09 | Nghiêm trọng | Nền tảng F01–F03 và F14 | XXL |
| Sổ kho và đối soát chi phí F10–F11 | Nghiêm trọng | ADR tính giá tồn kho, F03/F06/F09 | XXL |
| PWA ngoại tuyến, chống xử lý trùng và xử lý xung đột F12 | Nghiêm trọng | API F01/F09 | XL |
| Cổng khách hàng và cách ly dữ liệu F13 | Nghiêm trọng | F01/F03/F05/F09 | L |
| Tệp đính kèm, outbox và nhật ký dùng chung F14 | Cao | F01 và thiết kế lưu trữ | L |
| Cấu hình, nhập/xuất và tạo lại dữ liệu demo không trùng F16 | Cao | Lược đồ và UC ổn định | XL |
| KPI, báo cáo và truy xuống dữ liệu gốc F15 | Cao | Giao dịch nguồn đã lưu | XL |
| Quyết định cách tính giá tồn kho và mô hình tài sản trước bàn giao | Cao | Chủ sản phẩm và kiến trúc sư phê duyệt | S–M |

1. Phê duyệt phạm vi, danh mục UC/AC, phương pháp tính giá tồn kho và mô hình tài sản trước bàn giao.
2. Hoàn thiện đặc tả OpenAPI, lược đồ dữ liệu, quyền, nhật ký và trách nhiệm từng phân hệ.
3. Tạo bộ dự án .NET 10 + Angular + SQLite/EF Core chạy được, có migration, CI để build/kiểm thử và dữ liệu mẫu tái lập.
4. Triển khai nền tảng F01, tiếp theo là F02–F03 và các chức năng dùng chung của F14.
5. Triển khai quy trình nghiệp vụ F04–F09 theo thứ tự phụ thuộc.
6. Triển khai kho và chi phí F10–F11, sau đó đến PWA và cổng khách hàng F12–F13.
7. Hoàn thiện demo, nhập dữ liệu, cấu hình F16 và báo cáo/KPI F15 dựa trên giao dịch đã lưu.
8. Chạy kiểm thử chức năng, phân quyền, migration, dữ liệu mẫu, ngoại tuyến, đối soát và E2E-01–E2E-11. QA và QC xác nhận kết quả độc lập.

Quy trình tiếp theo là `prompts/09_PM_FULL_PRODUCT_COMPLETION_PLAN.md`. G0 vẫn chờ xác minh. Các mốc triển khai và phát hành chưa đạt.
