# ELMS-000 · PM-09 · Kế hoạch nghiệp vụ cho ELMS-001

Đề xuất phân rã theo đúng thứ tự [danh mục bắt buộc](../docs/15_FUNCTIONAL_CATALOG.md). Mỗi dòng gồm một ca sử dụng (UC), mục tiêu của người thực hiện, phạm vi gốc và tiêu chí chấp nhận (AC). Mã AC thay tiền tố UC bằng AC và giữ nguyên phần số. Các quyền là đề xuất để đối chiếu tại ELMS-003. G0 đang chờ, chưa duyệt G1, chưa kiểm thử.

Áp dụng toàn bộ quy tắc chung cuối danh mục và yêu cầu truy vết của tài liệu 19. Mỗi ca dùng dữ liệu giả lập hợp lệ theo tài liệu 16 qua API và SQLite. Kiểm tra lại sau tải trang, từ chối thao tác ngoài quyền ở cả API và truy vấn, không thay đổi dữ liệu nghiệp vụ khi bị từ chối. Mỗi KPI phải có công thức, đơn vị, kỳ, nguồn và kiểm thử mẫu số 0 hoặc dữ liệu thiếu theo tài liệu 18. Chờ ELMS-004 về tài sản trước bàn giao và ELMS-005 về giá tồn kho. QA đối chiếu các kịch bản trong tài liệu 20 khi có bản chạy.

## F01. IAM & tổ chức

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F01-01 | Người dùng và quản trị viên quản lý truy cập. Đăng nhập/đăng xuất, đổi/quên mật khẩu (luồng reset local/demo), khóa/mở tài khoản, reset mật khẩu bởi admin. | Đổi và đặt lại mật khẩu demo thành công, đăng xuất vô hiệu phiên, khóa chặn đăng nhập đến khi mở. | Tài khoản mình, quản trị theo quyền |
| UC-F01-02 | Quản trị viên phân quyền. User, role, permission theo module/action, gán nhiều role, phạm vi Global/Branch/Assigned/Customer. | Gán hai vai trò và xác minh từng thao tác trên cả bốn phạm vi, từ chối quyền chưa cấp. | Quản trị quyền trong phạm vi cấp |
| UC-F01-03 | Quản lý tổ chức bố trí đội. Chi nhánh, phòng ban, đội kỹ thuật, nhân viên, hồ sơ kỹ năng/chứng chỉ, trạng thái làm việc, lịch làm việc/ca và phân công đội. | Tra ca hiển thị đúng đội, kỹ năng và chứng chỉ, báo lỗi nếu ca kết thúc trước giờ bắt đầu. | Quản lý nhân sự chi nhánh |
| UC-F01-04 | Quản trị viên đối chiếu ma trận. Ma trận quyền có màn hình quản trị, kiểm tra quyền ở API và data query. | Thu hồi quyền đọc loại dữ liệu khỏi truy vấn và chặn API trực tiếp. | Quản trị quyền được giao |

## F02. Customer & Site

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F02-01 | Kinh doanh quản lý khách hàng. Customer cá nhân/tổ chức, mã tự sinh/kiểm tra trùng, nhiều contact, phân loại, nguồn, trạng thái, người phụ trách, chi nhánh. | Lưu đủ hai liên hệ trên một mã tự sinh, chặn mã trùng. | Ghi khách hàng chi nhánh |
| UC-F02-02 | CSKH chuẩn bị chuyến đi. Site nhiều địa chỉ/liên hệ, tọa độ, hướng dẫn tiếp cận, giờ làm việc, ghi chú an toàn. | Mở lại thấy đúng hai liên hệ, giờ và lưu ý an toàn, chặn vĩ độ ngoài ±90°. | Ghi địa điểm thuộc khách được giao |
| UC-F02-03 | CSKH tra cứu lịch sử. Timeline tương tác, tài liệu, hợp đồng, dự án, asset, service history. | Sắp sự kiện theo thời gian, loại hợp đồng của khách khác. | Đọc hồ sơ được giao |
| UC-F02-04 | Quản lý xử lý trùng. Merge/đánh dấu trùng chỉ bởi quyền phù hợp, lưu audit, không xóa cứng dữ liệu đã phát sinh nghiệp vụ. | Gộp hai hồ sơ giữ liên kết và nhật ký, chặn xóa cứng khi có giao dịch. | Quyền gộp trong phạm vi quản lý |

## F03. Product catalog & Elevator Asset

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F03-01 | Quản lý danh mục chuẩn hóa mẫu thang. ProductModel: hãng, model, tải trọng, tốc độ, số tầng/điểm dừng, loại truyền động, thông số kỹ thuật, tài liệu. | Hai tài sản cùng mẫu đọc đúng thông số, chặn tải trọng âm. | Ghi danh mục được cấp |
| UC-F03-02 | Quản lý tài sản lập hồ sơ từng thang. ElevatorAsset: AssetCode, serial, model, Site, chủ sở hữu/đơn vị quản lý, đơn vị lắp đặt, ngày lắp/bàn giao, trạng thái, ảnh/tài liệu. | Lưu hai thang tại cùng địa điểm, chặn AssetCode trùng. | Ghi tài sản chi nhánh |
| UC-F03-03 | Điều phối viên tiếp nhận thang ngoài. Asset do công ty hoặc bên thứ ba lắp, tiếp nhận bảo trì ngoài. | Mở lệnh cho thang ngoài không cần dự án nội bộ, không đổi đơn vị lắp khi đổi đội bảo trì. | Tiếp nhận tại chi nhánh |
| UC-F03-04 | Quản lý tài sản truy lịch sử và cấp lại QR. Lịch sử di chuyển, đổi chủ, thay đổi trạng thái, thay thế linh kiện, QR rotate/revoke, in QR. | Mỗi thay đổi có mốc thời gian, mã mới in được, mã thu hồi không phân giải. | Sửa hồ sơ và quản trị QR được cấp |
| UC-F03-05 | CSKH tìm thang. Tìm theo mã, serial, khách hàng, Site, model, timeline vòng đời. | Cả năm bộ lọc dẫn đúng lịch sử, mã lạ trả danh sách rỗng. | Đọc tài sản được giao |

## F04. CRM & báo giá

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F04-01 | Kinh doanh ghi khách tiềm năng. Lead capture: nguồn, chiến dịch, người liên hệ, nhu cầu, ngân sách dự kiến, vùng/chi nhánh, owner. | Mở lại đúng nguồn và người phụ trách, từ chối ngân sách âm. | Tạo tại chi nhánh |
| UC-F04-02 | Trưởng nhóm chuyển giao khách. Qualification, assign/reassign, follow-up task, lịch sử cuộc gọi/gặp/email ghi nhận, ghi chú. | Đổi phụ trách giữ lịch hẹn và ba loại tương tác, chặn giao ngoài phạm vi. | Phân công trong đội |
| UC-F04-03 | Kinh doanh theo dõi cơ hội. Opportunity pipeline cấu hình được, stage, probability, expected close date, estimated value, lost reason, competitor. | Đổi giai đoạn giữ giá trị và lịch sử, chặn xác suất ngoài 0–100%. | Sửa cơ hội được giao, cấu hình theo quyền |
| UC-F04-04 | Nhân viên khảo sát lập hồ sơ hiện trường. Khảo sát: lịch, người khảo sát, checklist, kết quả, ảnh/tài liệu, cấu hình thang/điều kiện hiện trường. | Mở lại đúng ảnh và checklist theo lịch, từ chối tệp sai loại. | Ghi khảo sát được giao |
| UC-F04-05 | Kinh doanh lập báo giá. Quotation: nhiều dòng hàng/dịch vụ, số lượng, đơn giá, chiết khấu, thuế suất, tổng tiền, hiệu lực, điều khoản, version, trạng thái Draft/Submitted/Approved/Rejected/Sent/Accepted/Expired/Cancelled. | Hai dòng giá 100 và 200 cùng số lượng 1, thuế và giảm giá 0 cho tổng 300, chặn chuyển trạng thái trái phép. | Ghi báo giá được giao |
| UC-F04-06 | Người duyệt xét bản sửa để chuyển hợp đồng. So sánh phiên bản, phê duyệt theo hạn mức, xuất/in báo giá, từ báo giá accepted tạo hợp đồng không nhập lại dữ liệu. | Hiện chênh lệch hai bản, in và chuyển đúng bản khách nhận, chặn duyệt vượt hạn mức. | Duyệt theo hạn mức, xuất và chuyển theo quyền |

## F05. Contract & Service Agreement

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F05-01 | Kinh doanh soạn hợp đồng. Soạn hợp đồng từ báo giá hoặc tạo trực tiếp, số hợp đồng, loại, giá trị, điều khoản, ngày ký/hiệu lực/hết hạn, người phụ trách. | Tạo được theo cả hai nguồn, chặn hết hạn trước hiệu lực. | Tạo hợp đồng chi nhánh |
| UC-F05-02 | Quản lý xét vòng đời hợp đồng. Trạng thái Draft → Review → Approved → Signed/Active → Suspended/Expired/Terminated, lưu lý do và lịch sử. | Mỗi bước hợp lệ lưu người, thời điểm và lý do theo quy tắc, chặn nhảy từ nháp sang hiệu lực. | Quyền chuyển theo bước |
| UC-F05-03 | Kinh doanh cập nhật phụ lục. Contract items, phụ lục, gia hạn, điều chỉnh giá/phạm vi, đính kèm tài liệu. | Gia hạn và đổi giá giữ bản cũ, chặn phụ lục thiếu hợp đồng gốc. | Sửa hợp đồng được giao |
| UC-F05-04 | Điều phối viên xác định quyền lợi. Chọn chính xác từng ElevatorAsset được bao phủ, phạm vi, tần suất, SLA, loại dịch vụ, mức miễn phí/ngoài phạm vi, thời gian hiệu lực. | Chọn A/B tại nơi có A/B/C, chỉ A/B được hưởng đúng SLA trong kỳ, C bị loại. | Thiết lập phạm vi theo hợp đồng |
| UC-F05-05 | Điều phối viên theo dõi hết hạn. Cảnh báo sắp hết hạn, hết hạn, không tạo bảo trì theo hợp đồng hết hiệu lực trừ khi được override có lý do. | Cảnh báo cả hai mốc, chặn tạo bảo trì hết hiệu lực trừ ngoại lệ có quyền và lý do đã ghi. | Đọc hợp đồng, quyền ngoại lệ riêng |

## F06. Project & Installation

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F06-01 | Quản lý dự án lập kế hoạch. Tạo project từ hợp đồng, WBS/tasks, milestone, baseline/due date, người phụ trách, tiến độ, dependency, risk/issue. | Hai việc có phụ thuộc truy về hợp đồng và mốc gốc, từ chối phụ thuộc chính nó. | Lập kế hoạch dự án được giao |
| UC-F06-02 | Đội trưởng theo dõi thi công. Kế hoạch lắp đặt theo Site/Asset, checklist công việc, nhật ký thi công, nhân lực, vật tư dự kiến/đã sử dụng. | Đối chiếu dự kiến 3 và dùng 2 theo từng thang, chặn ghi nhầm địa điểm. | Ghi thi công được giao |
| UC-F06-03 | Giám sát kiểm tra nghiệm thu. Kiểm tra chất lượng, punch list, lỗi tồn tại, kiểm định/biên bản theo tài liệu demo, nghiệm thu nội bộ/khách hàng. | Lưu hai cấp nghiệm thu và biên bản, lỗi chặn còn mở ngăn bàn giao trừ ngoại lệ được duyệt. | Kiểm tra dự án, ngoại lệ riêng |
| UC-F06-04 | Quản lý lập hồ sơ bàn giao. Handover: hồ sơ, tài liệu hướng dẫn, thông số, biên bản, chữ ký xác nhận mô phỏng, ngày bàn giao. | Tra đủ ngày, người ký mô phỏng và tài liệu, không công nhận bản thiếu xác nhận bắt buộc. | Bàn giao dự án được giao |
| UC-F06-05 | Quản lý kích hoạt thang. Chỉ tạo/activate Asset chính thức theo rule bàn giao, truy vết Contract → Project → Installation → Asset → Warranty. | Truy đủ năm mắt xích sau bàn giao, chặn kích hoạt chính thức sớm theo ELMS-004. | Kích hoạt tài sản dự án |

## F07. Warranty

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F07-01 | Quản lý xác lập chính sách bảo hành. Chính sách bảo hành theo model/hợp đồng/Asset, thời hạn và điều kiện. | Tra đúng điều kiện của từng nguồn, từ chối thời hạn âm. | Cấu hình bảo hành được cấp |
| UC-F07-02 | Nhân viên đăng ký bảo hành. Đăng ký bảo hành khi bàn giao, ngày bắt đầu/kết thúc, phạm vi và ngoại lệ. | Bàn giao tạo kỳ đúng phạm vi, chặn ngày kết thúc trước ngày đầu. | Đăng ký cho thang được giao |
| UC-F07-03 | CSKH xử lý yêu cầu bảo hành. Warranty claim: tiếp nhận, phân loại, xác minh hiệu lực, xác định lỗi thuộc/không thuộc bảo hành, duyệt/từ chối có lý do, thực hiện, kết quả, chi phí ngoài phạm vi. | Ca đủ điều kiện truy đến kết quả và chi phí, ca bị loại có lý do và không tự miễn phí. | Tiếp nhận theo chi nhánh, duyệt riêng |
| UC-F07-04 | CSKH tra chứng cứ. Tra cứu lịch sử claim và ảnh/tài liệu. | Hai yêu cầu cùng thang hiển thị đúng ảnh từng lần, chặn đọc tệp ngoài quyền. | Đọc bảo hành được giao |

## F08. Maintenance Planning

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F08-01 | Điều phối viên đặt chu kỳ. MaintenancePlan theo Asset/ServiceAgreement, chu kỳ, checklist template/version, thời gian dự kiến, kỹ năng cần có, SLA. | Lưu đúng phiên bản checklist và kỹ năng, chặn liên kết thang ngoài thỏa thuận. | Lập lịch tại chi nhánh |
| UC-F08-02 | Điều phối viên sinh và dời kỳ. Sinh occurrence theo khoảng thời gian, idempotent, dời/hủy có lý do, lịch calendar và danh sách đến hạn/quá hạn. | Sinh hai lần cùng khoảng cho cùng bộ kỳ, lịch khớp danh sách, chặn dời hoặc hủy thiếu lý do. | Sửa kỳ được giao |
| UC-F08-03 | Điều phối viên phát lệnh. Tự sinh hoặc cho phép điều phối tạo ServiceOrder, ngăn tạo trùng, ghi nhận missed visit và reschedule. | Sinh tự động rồi tạo tay cùng kỳ chỉ có một lệnh, lỡ hẹn giữ lịch cũ khi xếp lại. | Phát lệnh chi nhánh |

## F09. Service Desk, Repair & FSM

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F09-01 | CSKH tiếp nhận sự cố. Tiếp nhận từ portal, CSKH, nội bộ, request type, nguồn, asset, mức độ, an toàn, mô tả, ảnh/video/tệp. | Cả ba kênh lưu đúng nguồn và nguy cơ, chặn thang không hợp lệ. | Tạo yêu cầu cho thang có quyền |
| UC-F09-02 | Điều phối viên phân loại. Triage, duplicate detection, severity/priority, SLA response/restore/resolve, escalation, thông báo quá hạn. | Ca khẩn vượt hạn phát cảnh báo và chuyển cấp theo ba mốc, yêu cầu trùng được đánh dấu. | Phân loại tại chi nhánh |
| UC-F09-03 | Điều phối viên mở lệnh. Tạo Work Order/ServiceOrder, loại PM/CM/Repair/Inspection/Installation/Warranty, trạng thái và transition có guard. | Thử đủ sáu loại, chuyển hợp lệ ghi lịch sử, chặn ép trạng thái. | Tạo và chuyển lệnh theo quyền |
| UC-F09-04 | Điều phối viên bố trí nhân lực. Dispatch board: lịch, năng lực/kỹ năng, vùng/chi nhánh, tải công việc, assign team/technician, reassign, leave/absence. | Hiển thị ca, vùng, tải và kỹ năng, cảnh báo người vắng và lưu lịch sử giao lại. | Điều phối đội trong vùng |
| UC-F09-05 | Kỹ thuật viên thực hiện lệnh. Technician accept/reject có lý do, start/pause/resume/complete, waiting customer/parts/approval, nhiều lần execution. | Hai lần thực hiện tách biệt cùng lệnh, giữ các lần chờ, chặn từ chối thiếu lý do. | Lệnh được giao |
| UC-F09-06 | Kỹ thuật viên ghi kết quả. Chẩn đoán, nguyên nhân gốc, phương án, kết quả sửa, kiểm thử an toàn/vận hành, khuyến nghị, follow-up. | Tra lại chẩn đoán, hai kết quả kiểm thử và việc tiếp theo, không ghi đạt khi thiếu thử nghiệm. | Ghi lần thực hiện được giao |
| UC-F09-07 | Giám sát xét đóng lệnh. Supervisor review, khách hàng xác nhận hoặc ghi nhận từ chối/không có mặt, close/cancel/reopen theo quyền. | Phân biệt xác nhận, từ chối và vắng mặt, ngăn mở lại hoặc hủy trái quyền. | Duyệt, đóng, hủy và mở lại theo quyền |

## F10. Warehouse & Spare Parts

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F10-01 | Thủ kho quản lý phụ tùng. Item catalog, SKU, nhóm, đơn vị tính, barcode, tương thích model/asset, min/max/reorder level, active/inactive. | Tra đúng mã vạch và mẫu tương thích, chặn SKU trùng. | Ghi danh mục được cấp |
| UC-F10-02 | Thủ kho định vị vật tư. Warehouse và bin/location, tồn theo kho/vị trí/lô/serial nếu mặt hàng yêu cầu. | Tra đúng kho và ô, từ chối trùng serial với hàng quản lý serial. | Quản lý kho được giao |
| UC-F10-03 | Thủ kho hạch toán chứng từ. Nhập kho từ phiếu nhập/điều chỉnh/hoàn trả, xuất kho theo phiếu xuất/ServiceOrder/Project, chuyển kho, kiểm kê, điều chỉnh có lý do và phê duyệt. | Chuyển 2 sinh cặp xuất nhập giữ nguyên tổng, chặn điều chỉnh thiếu lý do hoặc duyệt. | Ghi kho liên quan, duyệt riêng |
| UC-F10-04 | Thủ kho giao và thu hồi vật tư. Reservation/allocate cho Work Order, issue cho technician, return unused/defective, scrap theo phê duyệt. | Giữ 4, giao 3, dùng 2, trả 1 đối soát đủ, chặn hủy phế chưa duyệt hoặc đóng khi còn nợ trừ ngoại lệ hợp lệ. | Kho, người nhận, giám sát theo bước |
| UC-F10-05 | Thủ kho đối soát sổ. Stock ledger append-only, không sửa trực tiếp số tồn. On-hand, reserved, available, in-transit tính từ giao dịch hoặc snapshot có đối soát. | Nhập 10 giữ 4 còn khả dụng 6, theo dõi hàng chuyển, hủy bằng bút toán đảo, cấm sửa trực tiếp. | Đọc sổ và đảo theo quyền kho |
| UC-F10-06 | Quản lý kiểm soát thiếu hàng. Chặn xuất âm trừ khi role được cấp và có override audit, cảnh báo tồn thấp. | Dưới ngưỡng có cảnh báo, chặn tồn hoặc khả dụng âm trừ quyền ngoại lệ có nhật ký. | Quản lý kho, ngoại lệ riêng |

## F11. Cost Management

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F11-01 | Quản lý thiết lập định mức. Bảng định mức labor rate, travel rate, material cost và expense category theo thời gian hiệu lực. | Hai kỳ khác giá trả đúng mức từng ngày, báo thiếu nếu không có mức hiệu lực. | Cấu hình theo phạm vi giao |
| UC-F11-02 | Quản lý tính chi phí. Ước tính chi phí/quotation, budget dự án, actual cost từ vật tư xuất dùng, giờ công, đi lại và chi phí khác. | Hai giờ công duyệt giá 100 cộng 200 vào thực tế, tách dự toán và ngân sách, loại giữ chỗ. | Ghi chi phí dự án hoặc lệnh |
| UC-F11-03 | Nhân viên truy nguyên dòng phí. Gắn cost line với Project, ServiceOrder, ServiceExecution, Asset, Customer, Branch. | Lọc qua từng chiều áp dụng vẫn tính dòng một lần, chặn liên kết sai thang. | Đọc và ghi nguồn được giao |
| UC-F11-04 | Người duyệt phân loại chi phí. Workflow submit/review/approve/reject, lưu chứng từ/tệp, phân biệt billable/non-billable, warranty/contract/out-of-contract. | Lưu chứng từ, phân loại và quyết định, cấm tự duyệt khi bật tách quyền. | Duyệt theo hạn mức |
| UC-F11-05 | Quản lý đối chiếu hiệu quả. Tổng hợp estimated vs actual, cost per service, cost per asset, gross margin tham khảo. Không thay thế kế toán tổng hợp. | Tổng thực tế bằng các dòng duyệt, tách theo thang và dịch vụ, loại nháp và từ chối khỏi biên tham khảo. | Đọc chi phí chi nhánh |

## F12. Technician PWA & offline

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F12-01 | Kỹ thuật viên ghi việc hiện trường. My work, lịch, chi tiết asset/site, checklist, file hướng dẫn, QR scan/manual code, GPS check-in/out, ảnh, notes, parts used, labor time, expenses, customer confirmation. | Lưu đủ bằng chứng, vật tư, công và xác nhận, QR hỏng nhập tay, GPS bị từ chối ghi ngoại lệ. | Lệnh được giao |
| UC-F12-02 | Kỹ thuật viên chuẩn bị ngoại tuyến. Offline bootstrap chỉ dữ liệu được cấp, lưu operation và attachment trong IndexedDB, hiển thị pending/synced/conflict/rejected. | Lưu thao tác và ảnh trong IndexedDB, hiển thị đủ bốn trạng thái, không tải lệnh người khác. | Đồng bộ dữ liệu được giao |
| UC-F12-03 | Kỹ thuật viên gửi lại sau mất mạng. Retry idempotent, xử lý conflict, không mất dữ liệu khi refresh/reopen, cảnh báo logout khi pending. | Mở lại còn dữ liệu, gửi hai lần chỉ ghi một lần, báo xung đột và cảnh báo đăng xuất khi còn chờ. | Đồng bộ tài khoản hiện tại |

## F13. Customer Portal

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F13-01 | Quản trị viên cấp tài khoản cổng. Tài khoản khách hàng, mời/kích hoạt/khóa, liên kết đúng Customer/Site/Asset grants. | Lời mời kích hoạt đúng tập thang, khóa chặn truy cập. | Quản lý cấp quyền khách hàng |
| UC-F13-02 | Khách hàng xem hồ sơ. Tra cứu Asset, phạm vi hợp đồng, lịch bảo trì, trạng thái yêu cầu, lịch sử service, tài liệu được cấp. | Tra đủ sáu nhóm thông tin, ẩn tài liệu chưa cấp. | Đọc theo quyền khách, địa điểm và thang |
| UC-F13-03 | Khách hàng báo hỏng. Tạo service request, upload ảnh, theo dõi SLA/status, xác nhận kết quả hoặc phản hồi. | Theo dõi yêu cầu có ảnh đến xác nhận hoặc phản hồi có nhật ký, chặn ảnh sai loại. | Tạo và xác nhận trong phạm vi cấp |
| UC-F13-04 | Khách hàng truy cập liên kết. Không cho truy cập dữ liệu khách hàng khác dù biết ID/URL. | Liên kết đúng mở hồ sơ, thay ID sang khách khác trả 403 hoặc 404. | Chỉ tài nguyên được cấp |

## F14. Notification, document & audit

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F14-01 | Người nhận theo dõi thông báo. Notification center, template, event trigger, read/unread, retry/failure. | Sự kiện đúng mẫu đổi được trạng thái đọc, lỗi có lịch sử thử lại. | Hộp thư cá nhân, vận hành thử lại riêng |
| UC-F14-02 | Vận hành kiểm tra gửi mô phỏng. Email/SMS mock adapter ghi message vào outbox/log, không gửi thật nếu chưa cấu hình provider và có approval. | Email và SMS ghi hàng đợi, số lần gửi thật bằng 0 khi thiếu cấu hình hoặc duyệt. | Đọc hàng đợi theo quyền |
| UC-F14-03 | Nhân viên lưu chứng từ. Attachments: upload/download, metadata, version, access control, checksum, file type/size validation. | Tải lại đúng phiên bản và mã kiểm tra, chặn sai loại hoặc quá cỡ. | Quyền tệp theo hồ sơ nguồn |
| UC-F14-04 | Kiểm soát viên truy vết. Audit log cho login/admin, quyền, hợp đồng, chi phí, kho, trạng thái lệnh, dữ liệu nhạy cảm, lọc PII. | Mỗi nhóm sự kiện có dấu thời gian và tác nhân, thông tin cá nhân nhạy cảm bị lọc. | Đọc nhật ký được cấp |

## F15. Dashboard, KPI & reports

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F15-01 | Quản lý xem chỉ số. Dashboard theo vai trò và data scope, drill-down từ KPI đến danh sách nguồn. | Tổng khớp chi tiết nguồn, người chỉ có quyền chi nhánh không thấy toàn công ty. | Đọc chỉ số theo vai trò |
| UC-F15-02 | Trưởng nhóm dự báo bán hàng. Sales funnel, conversion, forecast, quotation win/loss. | Hai thắng một thua cho tỷ lệ 2/3, dự báo tính trọng số, loại cơ hội mở khỏi mẫu số. | Báo cáo kinh doanh theo đội |
| UC-F15-03 | Quản lý theo dõi dự án. Project progress, on-time handover, installation defect. | Hoàn thành trọng số 3 trên 4 đạt 75%, bàn giao trễ không tính đúng hạn, đếm lỗi mở. | Đọc dự án được giao |
| UC-F15-04 | Quản lý theo dõi đội thang. Asset base/status/age, warranty expiry. | Đếm theo tuổi và trạng thái, cảnh báo mốc 30/60/90 ngày, loại thang hết hạn khỏi nhóm sắp hết. | Đọc tài sản chi nhánh |
| UC-F15-05 | Điều phối viên đo tuân thủ. Maintenance due/overdue, compliance, PM completion. | Ba kỳ đúng hạn trên bốn kỳ đến hạn đạt 75%, kỳ lỡ không tính đạt. | Đọc lịch chi nhánh |
| UC-F15-06 | Giám sát đo dịch vụ. Service volume, SLA response/resolve, first-time-fix, reopen, backlog, emergency. | Đối chiếu từng chỉ số với lệnh nguồn, lệnh mở lại bị loại khỏi tử số sửa lần đầu. | Đọc dịch vụ chi nhánh |
| UC-F15-07 | Thủ kho theo dõi biến động. Warehouse on-hand/reserved/available, stock movement, low stock, consumption by service/project. | Tồn 10 giữ 4 còn khả dụng 6, đối chiếu tiêu hao theo nguồn, loại phiếu nháp. | Báo cáo kho được giao |
| UC-F15-08 | Quản lý xem chênh lệch phí. Cost estimate vs actual, cost by asset/service/branch, warranty vs billable. | Dự toán 100 thực duyệt 120 vượt 20, truy theo từng chiều, không cộng trùng phí bảo hành. | Báo cáo chi phí theo quyền |
| UC-F15-09 | Trưởng đội đánh giá kỹ thuật viên. Technician workload, utilization, on-time completion, first-time-fix, rework, travel/labor hours, định nghĩa công thức minh bạch. | Hiện công thức và đối soát giờ công, di chuyển, làm lại, loại thời gian chờ được duyệt theo quy tắc. | Báo cáo nhân lực đội |
| UC-F15-10 | Quản lý xuất báo cáo. Filter date range, branch, service type, customer, asset, technician, export CSV nếu có quyền. | CSV khớp mọi trang sau sáu bộ lọc, chặn xuất khi chỉ có quyền xem. | Xuất riêng theo phạm vi đọc |

## F16. System configuration & data operations

| Mã UC | Vai trò, mục tiêu và phạm vi | AC và ngoại lệ | Quyền và phạm vi dữ liệu |
|---|---|---|---|
| UC-F16-01 | Quản trị viên thiết lập quy tắc. Numbering rules, status/reason catalogs, checklist templates/versioning, SLA rules, approval limits, notification templates, business calendar/holiday. | Mẫu mới giữ phiên bản cũ, lịch phản ánh ngày nghỉ, chặn mã trùng. | Cấu hình theo phạm vi được cấp |
| UC-F16-02 | Quản trị dữ liệu nhập và xuất. Import/export master and transaction data with preview/validation/error report, no silent partial import. | Tệp có một dòng lỗi nêu đúng dòng khi xem trước, không nhập một phần âm thầm. | Nhập và xuất riêng theo phạm vi |
| UC-F16-03 | Quản trị demo tạo lại dữ liệu. Demo data reset chỉ ở Development/Demo, có cảnh báo và không khả dụng Production. | Cảnh báo và xác nhận hai bước chỉ xóa dữ liệu demo, chạy seed hai lần không trùng, Production không có điểm gọi reset. | Chỉ quản trị Development/Demo |
