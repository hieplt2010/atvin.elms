# Kế hoạch hoàn thiện ELMS · PM-09

**ELMS-000 · 28/12/2026 · Đề xuất chờ duyệt.** Phạm vi là 16 phân hệ, 78 nhóm chức năng và 5 quy tắc chung theo [danh mục](../docs/15_FUNCTIONAL_CATALOG.md). Hiện chưa có ứng dụng. Chưa ấn định thời gian khi chưa có số liệu năng lực. Mốc dưới đây đo bằng kết quả chạy được.

## Quyết định để bắt đầu

1. Chủ dự án xác nhận quyền phê duyệt, kế hoạch và công nghệ trong ADR-PROD-001/002. Một ứng dụng nguyên khối chia mô-đun, .NET 10, Angular, EF Core/SQLite một phiên bản ứng dụng ghi, IndexedDB cho PWA và tệp lưu trên đĩa cục bộ.
2. Đề xuất chọn bình quân di động để giá xuất phản ánh giá nhập. Cần lưu đơn giá tại giao dịch và đối soát làm tròn. Phương án giá chuẩn cần quản lý phiên bản giá và chênh lệch.
3. Đề xuất định danh từng thang dự kiến từ hợp đồng, chỉ kích hoạt khi bàn giao. Phải kiểm soát trạng thái trước bàn giao để tránh cấp dịch vụ sớm. Tài sản bên ngoài có đường tiếp nhận riêng.

## Cách dùng kế hoạch

[Chỉ mục 78 việc con](PLAN_INDEX.md) liệt kê mã việc, mốc, AC, ca thử và luồng đối chiếu. Mỗi dòng UC của [nghiệp vụ và quyền](PLAN_BUSINESS.md) tương ứng một việc con trong bảng dưới. Tra cùng mã ở [thiết kế](PLAN_DESIGN.md) và [ca thử và demo](PLAN_TESTS.md). Ví dụ UC-F02-01 có mã việc ELMS-020-F02-01, tiêu chí AC-F02-01, ca thử TC-F02-01. Áp dụng quy tắc thay tiền tố này xuyên suốt, thêm hậu tố khi tách ca. Mã cố định sau khi duyệt, không đánh lại theo vị trí dòng. Bảng nguồn docs/15 quy định toàn bộ chi tiết kể cả khi bản tóm tắt rút gọn.

BA chịu trách nhiệm làm rõ từng UC, Architect chốt thiết kế, Dev phụ trách thực hiện từng việc con sau G3. Xem [backlog](BACKLOG.md) để biết đầu mối chuẩn bị. Tất cả đang đề xuất. Số ở cột cha và phụ thuộc mang tiền tố ELMS-. Mỗi dải bao gồm cả hai đầu. Công việc trong một hàng đi theo thứ tự ghi, kế thừa điều kiện của hàng. Các mốc trước phải đạt trước khi kết luận mốc sau. Có thể chuẩn bị tài liệu và ca thử độc lập sớm hơn.

## Đợt chuẩn bị và nền tảng

| Việc | Chủ trì và đầu vào | Kết quả nghiệm thu và cách chứng minh |
|---|---|---|
| 000 | PM, kiểm kê và quyết định chủ dự án | Ghi G0, phạm vi, trạng thái, chủ dự án và quyết định. Đối chiếu hồ sơ và biên bản duyệt. |
| 001 | BA sau G0 | Duyệt từng UC, điều kiện, nhánh lỗi, từ điển trường, trạng thái và AC. QC kiểm đếm 78 liên kết, đối chiếu 5 quy tắc chung. |
| 003 | BA và Architect sau 001 | Lập bảng vai trò × lệnh × phạm vi, sự kiện audit và lỗi trả về. Diễn tập truy cập đúng/sai chi nhánh trên cùng bản ghi. |
| 004 | BA và Architect sau 001 | Chốt mô hình thang dự kiến. Diễn tập ký hai thang, bàn giao một, gửi lại và tiếp nhận thang ngoài. |
| 005 | Architect và PM sau 000 | Chốt ADR giá. Diễn tập nhập 10 × 100 và 10 × 120, bình quân đề xuất 110, xuất 3 trị giá 330. Kiểm tra trả, đảo và làm tròn. |
| 002 | Dev sau 001, 003, 005, thiết kế và G3 | Angular gọi API kiểm tra ứng dụng, SQLite qua migration. Build sạch, đọc lại sau khởi động, chạy kiểm thử tích hợp DB tạm, không hiển thị bí mật. |
| 006 | QA thiết kế, Dev xây sau 002 | Chạy unit, tích hợp SQLite, UI và kiểm tra quyền trong môi trường cách ly. Chứng minh báo lỗi khi sai AC bằng mẫu kiểm soát, lưu kết quả gắn UC. |
| 007 | QA và QC sau 006 | Viết ca cùng từng lát cắt. Chạy lại đủ 11 kịch bản trên bản ứng viên sau F01–F16, lưu bằng chứng riêng từng ca và hồ sơ vận hành. |

000–005 phần hồ sơ dùng đối chiếu tài liệu khi chưa có phần mềm. Ở các việc thuần tài liệu, UI/API/DB là phạm vi thiết kế liên quan hoặc không áp dụng vì chưa tạo chức năng. Không suy ra G5/G6 sản phẩm từ việc duyệt tài liệu.

## Thứ tự thực hiện và điều kiện ra khỏi từng mốc

| Mốc | Cha | Nhóm việc con | Đầu vào | Kết quả cần chạy được |
|---|---|---|---|---|
| M1 | 010 | F01-01–04 | 002, 003, 006 | Đăng nhập, cấp quyền và chặn chéo chi nhánh. Ghi audit ngay từ thao tác đầu tiên. |
| M1 | 120 | F14-04, 03, 01, 02 | 010 | Tìm nhật ký, kiểm tra quyền tải tệp, phát sự kiện vào hộp thư mô phỏng, thử lại lỗi. |
| M1 | 130 | F16-01 | 010, 120 | Lưu cấu hình, dùng đúng phiên bản mẫu, lịch, SLA và hạn mức. |
| M2 | 020 | F02-01–02, F03-01–03, F02-04, F03-04–05, F02-03 | M1 | Một khách có nhiều địa điểm, ba thang cùng địa điểm, gồm thang ngoài. Tra lịch sử, đổi QR, kiểm tra gộp. Mở rộng lịch sử theo từng nguồn phát sinh. |
| M3 | 030 | F04-01–06, F05-01–05 | M2, 004 | Báo giá hai phiên bản, duyệt và chuyển sang hợp đồng. Chỉ A/B có phạm vi, C bị loại. |
| M3 | 040 | F06-01–05 | 030 | Giao việc lắp đặt, xử lý lỗi, kiểm định, bàn giao, kích hoạt đúng thang một lần. |
| M3 | 050 | F07-01–02 | 040 | Đăng ký bảo hành từ ngày bàn giao. Đối chiếu E2E-01. |
| M4 | 060 | F09-01–07 | M3 | Tiếp nhận, phân loại, tạo lệnh, đổi người, nhiều lần thực hiện, xác nhận và mở lại. Sửa thang ngoài không cần dự án, E2E-03. |
| M4 | 050 | F07-03–04, F08-01–03 | Lõi lệnh 060 | Duyệt và từ chối bảo hành có lý do. Sinh lịch hai lần, một lần phát sinh, kiểm tra hết hạn và ngoại lệ, E2E-02. |
| M5 | 100 | F10-01–06, F11-01–05 | 005, 040, 050 và 060 tại M4 | Nhập 10, giữ 4, xuất 3, trả 1 còn 8. Chuyển 2 không đổi tổng. Đối soát vật tư dự án, chi phí đã duyệt, E2E-06/09. |
| M6 | 070 | F12-01–03 | M5 | Đóng và mở lại trình duyệt khi mất mạng, đồng bộ hai lần, xử lý xung đột. E2E-07 và phần hiện trường của E2E-04. |
| M6 | 080 | F13-01–04 | M4, 120 | Khách báo sự cố, theo dõi SLA, xác nhận. Đổi ID sang khách khác bị chặn. E2E-05/08. |
| M7 | 090 | F15-01, 10 | M6 | Khung báo cáo, bộ lọc, truy nguồn và xuất CSV theo quyền. |
| M7 | 110 | F15-02–09 | 090, 100 | Từng nhóm KPI đối chiếu giao dịch, hoàn tất kiểm tra SLA, lịch sử và E2E-04/05/10. |
| M7 | 130 | F16-02–03 | 110 và các nguồn | Nhập có xem trước, báo lỗi từng dòng, xuất, tạo lại StandardDemo không trùng. E2E-11. |

Các điểm tích hợp phải kiểm tra lại trước khi chấp nhận toàn bộ UC. F04-06 dùng chung lệnh tạo hợp đồng F05-01. Tạo giao diện lệnh tối thiểu trong thiết kế chung trước khi nối hai phía. F06 ghi kế hoạch và lượng dùng, đến M5 mới xác nhận hạch toán kho. F09 nhận yêu cầu nội bộ trước, thêm nguồn portal ở M6. M4 chỉ kiểm tra phần nghiệp vụ bảo hành của UC-F07-03. Tại M5 bắt buộc kiểm tra lại chi phí nội bộ và chi phí ngoài phạm vi qua service_costs sau F11, đối soát loại tính phí trước khi nghiệm thu toàn bộ UC-F07-03. F08 dùng lõi F09. Các tab lịch sử, tệp và báo cáo bổ sung theo nguồn. Chưa đủ nguồn thì ghi còn thiếu. Không chấp nhận dữ liệu cố định.

## Kiểm soát từng lần bàn giao

- Đợt đầu sau G0 tập trung 001, 003, 004, 005 và thiết kế 002. Chốt 005 song song với việc BA phân tích 001. Sau 001, tách hồ sơ quyền và tài sản. Xác minh bộ công cụ theo [vận hành](PLAN_OPERATIONS.md). Chỉ lấy việc có G1–G3 vào phát triển. Mốc demo đầu là đăng nhập và kiểm tra quyền trên hai chi nhánh, ngay khi có 002, 006 và phần IAM liên quan.
- G1 yêu cầu vai trò, trạng thái, nhánh lỗi, trường, quyền và AC cụ thể. G2 chốt hợp đồng API, FK, chỉ mục, phiên bản, migration, phương án hoàn tác và ngoại tuyến. G3 xác định tệp sở hữu và chia nhỏ thêm nếu một nhóm có nhiều chuyển trạng thái. Dev sở hữu mã nguồn. Một người ghi migration, OpenAPI và cấu hình chung tại một thời điểm. PWA và portal có thể phát triển song song khi API ổn định và không sửa chung tệp.
- Mọi lát đi từ Angular qua API và nghiệp vụ tới SQLite, đọc lại sau khởi động. Danh sách có lọc, sắp xếp, phân trang, trạng thái tải, trống và lỗi. Kiểm tra dữ liệu, quyền, phản hồi và nhật ký cho mọi thay đổi. Lệnh riêng cho chuyển trạng thái. Giữ lịch sử dịch vụ, kho và tài chính. Số liệu phải có công thức và đường dẫn tới nguồn. Ghi lý do với mục không áp dụng.
- G4 đính kèm build, lint, unit, tích hợp và bản demo. Đề xuất lưu bằng chứng theo `evidence/<mã việc>/<lần chạy>/` với liên kết UC, AC, TC, phiên bản, môi trường, dữ liệu, lệnh, giờ, mã thoát, log đã lọc và ảnh. Chưa có bằng chứng chạy. G5 do QA thử đúng, sai, biên, quyền và hồi quy. G6 do QC kiểm độc lập chuỗi từ UC tới bằng chứng. Cả hai bắt đầu sau G4. Security kiểm G7 theo rủi ro dưới đây. Khi FAIL/BLOCKED ghi BUG liên kết, giao sửa và trả lại đúng người kiểm tra, giữ lịch sử.
- PWA chỉ lưu dữ liệu được cấp, thao tác và tệp trong IndexedDB. Kiểm tra thu hồi quyền khi đồng bộ, không cho phân công, phê duyệt hay đóng chính thức khi ngoại tuyến. Theo dõi từng thao tác khi nâng phiên bản, bảo toàn hàng đợi. Giao dịch nguồn phải cập nhật số liệu theo [danh mục KPI](../docs/18_KPI_AND_REPORTING_CATALOG.md), có ca mẫu số bằng 0, kỳ tính và thời gian tạm dừng. Đối soát CSV cùng bộ lọc.

## Phạm vi kiểm tra G7

| Nhóm | Thử từ chối hoặc xử lý ngoại lệ | Bằng chứng cần lưu |
|---|---|---|
| F01 | Phiên hết hạn, tự cấp quyền, vượt chi nhánh | Ma trận quyền, phản hồi và nhật ký đã lọc |
| F02–03 | Gộp trái quyền, QR ngoài phạm vi | Phạm vi truy vấn và nội dung QR không có dữ liệu cá nhân |
| F04–07 | Duyệt vượt hạn mức, dùng nhầm thang tại cùng địa điểm | Lịch sử duyệt và phạm vi từng thang |
| F08–09 | Đổi lịch, phân công, đóng và mở lại trái quyền | Trạng thái trước/sau và audit |
| F10–11 | Xuất âm trái phép, sửa đè chi phí, ghi trùng | Sổ kho, giao dịch bù và nhật ký ngoại lệ |
| F12 | Gửi lại, thu hồi phân công, duyệt ngoại tuyến | Kết quả từng thao tác, hàng đợi và DB |
| F13–14 | Đổi ID khách khác, tải tệp sai quyền, sai loại hoặc quá cỡ | 403/404 khi truy cập chéo, lỗi tệp và nhật ký |
| F15–16 | KPI/CSV vượt quyền, nhập lỗi âm thầm, reset trên production | Nguồn đối soát, báo lỗi nhập, kiểm tra cấu hình không có reset |

## M8 · Nghiệm thu và phát hành

Chạy đủ [12 demo](../docs/16_DATA_SIMULATION_AND_DEMO.md) và [11 kịch bản](../docs/20_END_TO_END_ACCEPTANCE.md), gồm nhánh khách vắng, GPS bị từ chối, QR hỏng, thiếu vật tư. Yêu cầu từng UC có kiểm chứng, toàn bộ 11 ca đạt, không còn lỗi cản trở, nghiêm trọng hoặc cao. Thử migration DB rỗng và bản trước, sao lưu và phục hồi cả tệp, hoàn tác và kiểm tra nhanh theo kế hoạch DevOps. G8 cần G5, G6 PASS và G7 PASS hoặc N/A có lý do, hồ sơ phiên bản và phê duyệt phát hành riêng. G9 theo [quy định](../governance/02_STAGE_GATES.md). Duyệt kế hoạch không cấp quyền phát hành hay gửi tin thật.
