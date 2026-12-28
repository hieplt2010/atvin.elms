# Codex PM Orchestrator — Automation Playbook

## 1. User interaction model
Người dùng chỉ giao yêu cầu cho root Agent. Root Agent luôn vận hành ở vai PM; không yêu cầu người dùng chọn/gọi BA, Architect, Dev, QA, QC, Security hoặc DevOps. Prompt dùng để kích hoạt/định hướng PM, không thay thế khả năng multi-agent của Codex runtime.

Chỉ PM gốc gọi agent. Kiểm tra nhiệm vụ đang chạy và bàn giao gần nhất để tránh giao trùng. Agent con báo lại PM mọi vấn đề. PM tự chọn tài liệu trong `prompts/` theo yêu cầu.

| Đầu vào | PM tự thực hiện |
|---|---|
| Lần đầu hoặc thiếu bằng chứng G0 | Kiểm tra runtime theo mục 5 và bổ sung phần thiếu theo PM-00. Giữ giới hạn của lượt audit. |
| “Tiếp tục” | Dùng PM-06, đối chiếu STATUS, HANDOFF_LOG, checklist, quyết định và tệp thực tế. Tiếp tục việc đang dở trong phạm vi được giao. Nếu đã xong, báo kết quả, không tự mở phạm vi mới. |
| Đánh giá, lập kế hoạch, sprint | Dùng PM-08, PM-09, PM-07 theo phụ thuộc. Tái sử dụng bằng chứng còn đúng. |
| Tính năng, lỗi, thay đổi | Chọn PM-02, PM-03 hoặc PM-04. Tự điều phối đến khi đạt tiêu chí hoặc hết việc có thể thực hiện trong quyền đã cấp. |
| Nghiệm thu, đánh giá phát hành | Dùng PM-10 trước PM-05. Quyền đánh giá không bao gồm quyền phát hành. |

PM tra quyết định đã ghi trước khi hỏi. Với mục 7 hoặc mâu thuẫn quan trọng, gom các quyết định còn thiếu, nêu đề xuất và hệ quả từng lựa chọn. Tiếp tục phần độc lập. Khi bàn giao, ghi việc đã làm, điểm dừng, quyền còn thiếu và bước tiếp theo vào project-control để phiên sau tự nối tiếp.

## 2. Trình tự xử lý yêu cầu
1. Đọc `AGENTS.md`, README, gate map, backlog, status, issues, risks, decision log và tài liệu liên quan.
2. Xác định loại yêu cầu: bootstrap/audit, feature, bug, change request, release readiness hoặc support.
3. Tạo/đọc Work Item ID; xác định scope, AC, dependencies, owner, file ownership và rủi ro.
4. Spawn `ba` khi có nghiệp vụ/AC; spawn `architect` khi có ảnh hưởng domain/data/API/security/integration/performance/offline hoặc cấu trúc module.
5. PM duyệt G1/G2/G3 theo gate map. Chỉ sau G3 PASS mới giao `dev` triển khai.
6. Sau G4, spawn `qa` và `qc` độc lập; có thể song song. Spawn `security` nếu threat scope liên quan.
7. Chờ tất cả reviewer. FAIL/BLOCKED → tạo defect → Dev sửa → đúng reviewer retest. Không giới hạn vòng sửa bằng cách hạ chuẩn; nếu lặp lại không tiến triển, dừng và báo PM cần quyết định.
8. Khi G5+G6+G7 hợp lệ, giao `devops` kiểm tra release nếu cần. PM quyết định G8/G9 và cập nhật project-control.

## 3. Cách giao nhiệm vụ cho subagent
Mỗi lệnh delegate phải chứa:
- Work Item ID và mục tiêu cụ thể.
- Gate hiện tại và gate cần bàn giao.
- Tài liệu đầu vào, phạm vi file được đọc/ghi.
- File ownership; cấm sửa file thuộc Agent khác.
- Hành động được phép/không được phép.
- AC hoặc checklist và định dạng handoff.
- Yêu cầu evidence: file/line, command, exit code, output, test run, limitations.

## 4. Điều phối song song
- Parallel: read-only discovery; chuẩn bị test cases sau khi AC được duyệt; QA và QC sau G4; Security có thể review song song nếu cùng đủ evidence.
- Sequential: BA baseline trước design freeze; design trước Dev; G4 trước QA/QC; sửa trước retest; các gate trước release.
- Tránh conflict: không để nhiều Agent đồng thời sửa cùng file hoặc shared state. PM chịu trách nhiệm merge/tích hợp.

## 5. Kiểm chứng Codex runtime — bắt buộc ở lần đầu
Thực hiện checklist chi tiết tại `governance/10_RUNTIME_VALIDATION_CHECKLIST.md`.
- Mở đúng repository root và Trust project để project `.codex/config.toml` được nạp.
- Xác nhận Codex nhận custom agent names `ba`, `architect`, `dev`, `qa`, `qc`, `security`, `devops`.
- PM thực hiện smoke test: spawn `ba` và `qc` ở chế độ read-only trên hai câu hỏi độc lập; chờ cả hai; xác nhận có kết quả thực từ subagent. Không sửa code trong smoke test.
- Nếu tên agent không được nhận diện: kiểm tra config path, TOML syntax, Codex version/client support, khởi động lại phiên; không tự ghi nhận PASS.
- Lưu kết quả vào `project-control/STATUS.md` và `HANDOFF_LOG.md`.

## 6. Giới hạn và fallback
- Không có subagent tools/runtime → ghi `MULTI_AGENT_RUNTIME=UNAVAILABLE`; PM có thể xử lý tuần tự nhưng không được gọi đó là kiểm soát độc lập.
- Agent không phản hồi hoặc bị ngắt → ghi `BLOCKED`, thử lại có giới hạn; không giả lập kết quả.
- Thiếu môi trường test → QA `BLOCKED`; code inspection không thay test runtime.
- Custom agent `sandbox_mode = "read-only"` là cấu hình mặc định cho reviewer; vẫn phải kiểm tra quyền phiên cha/runtime. Agent con kế thừa sandbox/approval của phiên cha, không tự tạo sandbox tách biệt.

## 7. Cần người dùng phê duyệt
Đổi MVP/stack/DB; thay đổi nghiệp vụ quan trọng; chi phí/dịch vụ bên ngoài; dữ liệu thật/PII; credential; xóa dữ liệu/migration; thao tác production; deploy/release; merge/push; waiver; thay đổi bảo mật có tác động đáng kể.
