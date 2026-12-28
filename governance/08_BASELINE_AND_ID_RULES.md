# Baseline, trạng thái dự án và quy tắc ID

## Baseline hiện tại
Bộ tài liệu này là starter/đề xuất quy trình. Nó không chứng minh ELMS source code đã được tạo, build, test hoặc triển khai. `project-control/STATUS.md` mặc định NOT STARTED cho tới khi PM audit workspace thật.

## ID thống nhất
- `ELMS-000`: chỉ dành cho repository audit, bootstrap, runtime smoke test và xác lập baseline ban đầu.
- `ELMS-001` trở đi: feature/epic/delivery work items. Không tái sử dụng `ELMS-000`.
- `BUG-001` trở đi: defects; luôn liên kết Work Item gốc.
- `DEC-001` trở đi: quyết định; `ADR-XXX` dành cho quyết định kiến trúc.
- `R-001` trở đi: risks; `ISS-001` trở đi: issue/blocker.

## Trạng thái được phép
`Proposed`, `Ready`, `In Progress`, `Blocked`, `In Review`, `Done`, `Cancelled`. Gate state độc lập với Work Item status; không suy ra Done từ việc gate hiện tại là G4.

## Baseline thay đổi
Mọi thay đổi về scope, business rules, data model, API, architecture, security, deployment hoặc release phải được ghi decision/ADR và cập nhật requirement/backlog. Không sửa baseline lịch sử mà không lưu dấu vết.
