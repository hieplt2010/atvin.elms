# ELMS · Quản lý vòng đời thang máy

Dự án Elevator Lifecycle Management System được phát triển theo [kế hoạch F01–F16](project-control/COMPLETION_PLAN.md). PM là đầu mối điều phối và chịu trách nhiệm đầu ra; BA, Architect, Dev, QA, QC, Security và DevOps thực hiện các vai trò chuyên môn theo gate.

## Stack MVP
- Backend: ASP.NET Core Web API / .NET 10
- Frontend: Angular
- Database: SQLite + EF Core
- Technician: Angular PWA + IndexedDB offline sync
- Architecture: Modular Monolith, API-first

## Chạy thử phần đầu M1 trên Windows

Ở thư mục gốc, dùng PowerShell 5.1, .NET SDK 10 và Node 22.13.0 kèm npm tại `%APPDATA%\nvm\v22.13.0`. Lần chạy đầu cần kết nối NuGet và npm. Kiểm tra cổng 45271 và 5080 đang trống.

```powershell
powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1
```

Nhập mật khẩu **riêng cho dữ liệu thử** theo hướng dẫn trong cửa sổ PowerShell. Mở [ứng dụng cục bộ](http://127.0.0.1:45271/). Không dùng thông tin đăng nhập thật.

1. Đăng nhập bằng `demo.global`, tìm DEMO-B, mở chi tiết rồi đăng xuất.
2. Dùng `demo.a` với cùng mật khẩu thử. Danh sách chỉ có DEMO-A. Tìm DEMO-B phải trả về danh sách rỗng. Mọi tài khoản có thể tự đổi mật khẩu tại /account/change-password, sau đó phải đăng nhập lại.
3. Dùng `demo.empty` để kiểm tra phạm vi rỗng và `demo.assigned` để kiểm tra trường hợp thiếu quyền xem danh bạ.
4. Nhấn Enter trong cửa sổ chạy lệnh để dừng. Mỗi lượt dùng một thư mục dữ liệu mới trong `%LOCALAPPDATA%\ELMS\Demo`. Thư mục cũ được giữ lại, không tự tái sử dụng.

Để thử quản trị người dùng và phân quyền, thêm `-Admin`. Lệnh tạo hai tài khoản thử dùng chung mật khẩu: `demo.admin` quản trị toàn hệ thống, `demo.admin.a` quản trị chi nhánh DEMO-A.

```powershell
powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Admin
```

Để kiểm tra trình duyệt tự động, dùng Edge đã cài và chạy lệnh sau. Tùy chọn này tự tạo mật khẩu tạm và dừng dịch vụ sau khi kiểm tra.

```powershell
powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test
```

Xem [phạm vi và bằng chứng M1](project-control/M1.md) trước khi đánh giá kết quả. Các phần nghiệp vụ còn lại có trong [backlog](project-control/BACKLOG.md).

## Giao việc cho PM
Mở thư mục gốc trong Codex và xác nhận tin cậy nếu ứng dụng yêu cầu và bạn tin cậy dự án. Hội thoại chính là PM. Chỉ cần nói mục tiêu, ví dụ **“Lập kế hoạch hoàn thiện ELMS theo kết quả kiểm tra hiện có.”** Khi phiên bị ngắt, nói **“Tiếp tục”**.

PM tự đọc hồ sơ, kiểm tra khả năng gọi agent, chọn quy trình, phân công và kiểm tra kết quả. Bạn không cần chạy prompt hay gọi từng vai trò. PM gom các quyết định cần bạn duyệt và tiếp tục phần độc lập. Việc triển khai vẫn phải qua các mốc bắt buộc.

## Cấu trúc
- `AGENTS.md`: quy tắc chung Codex phải tuân theo.
- `.codex/config.toml`: bật multi-agent, giới hạn luồng và đăng ký custom agent roles bằng `config_file`.
- `.codex/agents/*.toml`: PM role specification và 7 custom subagents (BA, Architect, Dev, QA, QC, Security, DevOps); root conversation Agent là PM, không spawn PM con.
- `governance/`: operating model, RACI, stage gates, handoff và automation playbook.
- `docs/`: tài liệu sản phẩm/kỹ thuật nền tảng.
- `project-control/`: backlog, status, decisions, risks, issues, handoff log.
- `prompts/`: prompt PM bootstrap, feature delivery, bugfix, change request, release, recovery và sprint planning.

## Gate và baseline
- G0-G9 được định nghĩa duy nhất trong `governance/02_STAGE_GATES.md`. G3 là Ready for Development; G5 là QA; G6 là QC.
- QA và QC chạy độc lập song song sau G4; QC không lấy QA verdict làm điều kiện đầu vào. Release cần cả hai PASS.
- `ELMS-000` chỉ dành cho bootstrap/audit; backlog phát triển bắt đầu từ `ELMS-001`.
- Xem [trạng thái hiện tại](project-control/STATUS.md) và [bằng chứng điều phối](project-control/HANDOFF_LOG.md).

## Phân biệt QA và QC
- QA xác minh phần mềm có đáp ứng hành vi và acceptance criteria không thông qua test.
- QC kiểm tra sự phù hợp với yêu cầu, thiết kế, chuẩn, tài liệu và bằng chứng.
- Cả hai độc lập với Dev; PM không được tự thay đổi verdict của QA/QC.

## Tính tự động và giới hạn
Codex hỗ trợ custom subagents trong phiên làm việc. Custom roles phải được khai báo trong `[agents.<name>]` của `.codex/config.toml` và trỏ tới file TOML trong `.codex/agents/`; chỉ đặt TOML trong thư mục agent chưa đủ để chứng minh đã được nạp. Bộ này yêu cầu PM chủ động điều phối subagents khi người dùng giao một yêu cầu; người dùng không phải gọi từng Agent. PM phân công, chờ kết quả, kiểm soát chéo, tạo vòng sửa–retest và cập nhật trạng thái. Nó không tự tạo một hệ thống chạy nền liên tục, không tự khởi động khi repository thay đổi, và không thay thế phê duyệt của con người cho quyết định quan trọng. Agent con kế thừa quyền phiên cha; muốn hạn chế quyền thực tế cần cấu hình sandbox/approval ở phiên cha và chính sách môi trường, không chỉ dựa vào mô tả vai trò.

## Nguyên tắc domain không được vi phạm
- Customer, Site, Project, ProductModel, ElevatorAsset là các thực thể riêng.
- Hợp đồng/bảo hành/phạm vi dịch vụ gắn đến từng ElevatorAsset; không mặc định toàn bộ thang máy ở Site được bao phủ.
- Có thể tiếp nhận bảo trì thang máy do đơn vị khác lắp đặt.
- ServiceOrder khác ServiceExecution.
- QR chỉ chứa opaque random token; GPS là bằng chứng hỗ trợ, lưu accuracy và timestamp.
- SQLite MVP không dùng chung file DB cho nhiều instance cùng ghi.

## Tài liệu nền
Bắt đầu từ `docs/01_PRODUCT_SCOPE.md`, sau đó theo thứ tự `docs/02` đến `docs/14`. Quy tắc vận hành nằm trong `governance/`.


## Functional scope baseline (v2.3)
This package requires full functional implementation across F01–F16 in `docs/15_FUNCTIONAL_CATALOG.md`. MVP limits the technology stack (.NET 10, Angular, SQLite/EF Core, IndexedDB PWA and local file storage), not the completeness of business workflows. External data/device/provider inputs may be simulated, but business logic must run through real application use cases and persist to SQLite. Read docs 16–20 and `governance/11_FUNCTIONAL_COMPLETENESS_REVIEW.md` before implementation.

Additional PM prompts: `08_PM_FUNCTIONAL_GAP_AUDIT.md`, `09_PM_FULL_PRODUCT_COMPLETION_PLAN.md`, `10_PM_END_TO_END_ACCEPTANCE.md`.
