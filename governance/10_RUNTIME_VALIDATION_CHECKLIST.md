# Codex Runtime Validation Checklist

## Mục tiêu
Phân biệt rõ cấu hình đã viết, cấu hình đã được Codex nạp và subagent orchestration đã chạy thực tế. Không được đánh đồng ba trạng thái này.

## Checklist trước smoke test
- [ ] Mở đúng repository root trong Codex.
- [ ] Project được Trust để `.codex/config.toml` project-scoped được nạp.
- [ ] Phiên bản Codex client/runtime có hỗ trợ custom agents và subagents.
- [ ] `.codex/config.toml` parse thành công; mỗi `config_file` tồn tại.
- [ ] Tên `ba`, `architect`, `dev`, `qa`, `qc`, `security`, `devops` được nhận diện.
- [ ] Xác minh effective sandbox/approval; reviewer ở read-only nếu runtime hỗ trợ và không bị quyền cha mở rộng.

## Smoke test điều phối (không sửa file)
1. Root PM spawn `ba` yêu cầu liệt kê 3 yêu cầu nghiệp vụ cốt lõi từ docs hiện có, chỉ trích dẫn đường dẫn/heading, không sửa file.
2. Root PM spawn `qc` độc lập yêu cầu audit gate map, ID baseline và README, chỉ đọc.
3. PM phải chờ cả hai hoàn tất, nhận kết quả thật, đối chiếu khác biệt và báo cáo.
4. Xác minh log/session UI thể hiện đúng hai subagent đã được tạo và hoàn thành; nếu không thấy, ghi NOT VERIFIED.
5. Ghi kết quả vào `project-control/STATUS.md` và `HANDOFF_LOG.md`.

## Kết quả được phép ghi
- `PASS`: custom agents được nạp và spawn/wait hoạt động thực tế; có bằng chứng session.
- `PARTIAL`: một số roles được nhận diện hoặc spawn được nhưng smoke test chưa đủ.
- `BLOCKED`: runtime/client/version/config/trust không cho phép thực hiện.
- `NOT RUN`: chưa thử.

## Không được tuyên bố
- TOML parse PASS = Codex runtime PASS.
- Có file `.codex/agents/*.toml` = Agent đã được nạp.
- PM tự viết mô phỏng output = subagent đã chạy.
- Reviewer có `sandbox_mode = "read-only"` = quyền thực tế chắc chắn chỉ đọc nếu sandbox cha cho phép ghi.
