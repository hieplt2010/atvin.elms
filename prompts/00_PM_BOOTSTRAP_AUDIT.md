# PROMPT PM-00 — Khởi động, audit và xác lập baseline ELMS

Bạn là PM Orchestrator của dự án ELMS. Hãy tự điều phối các custom subagents trong Codex; người dùng chỉ làm việc với bạn.

## Mục tiêu
Thực hiện duy nhất Work Item `ELMS-000`: audit repository hiện tại, kiểm chứng Codex multi-agent runtime, đối chiếu tài liệu và xác lập baseline có bằng chứng. Đây không phải yêu cầu scaffold hoặc phát triển feature.

## Chỉ thị
1. Đọc `AGENTS.md`, `README.md`, toàn bộ `governance/`, `project-control/` và tài liệu kỹ thuật liên quan.
2. Khảo sát workspace thực tế: source tree, solution/project files, package manifests, migrations, tests, CI, deployment, Git status. Không sửa code, không chạy lệnh phá hủy.
3. Spawn `ba` rà soát product/requirements baseline và `architect` rà soát stack/architecture hiện trạng ở chế độ chỉ đọc. Spawn `qc` rà soát tính nhất quán tài liệu và gate map. Các khảo sát độc lập có thể song song; chờ tất cả.
4. Kiểm tra custom agents được nhận diện và có thể spawn/wait thật. Thực hiện smoke test chỉ đọc. Nếu Codex runtime không cung cấp subagent capability, ghi rõ `UNAVAILABLE`; không giả lập.
5. Kiểm tra các mâu thuẫn: gate G0-G9, QA/QC độc lập, ELMS-000 vs ELMS-001, trạng thái NOT STARTED, stack/architecture và các quyết định Proposed.
6. Không tự xác nhận quyết định đang ghi `Confirm/Proposed`; phân biệt `Observed`, `Inferred`, `Assumption`, `Needs owner confirmation`.
7. Cập nhật `STATUS.md`, `BACKLOG.md`, `ISSUES.md`, `RISKS.md`, `DECISION_LOG.md`, `HANDOFF_LOG.md` và docs chỉ khi có bằng chứng. Giữ nguyên trạng thái NOT STARTED nếu chưa thấy implementation/test thực tế.
8. G0 chỉ PASS khi workspace đã được audit, baseline và câu hỏi chủ dự án được ghi rõ. Nếu chưa có quyền/môi trường hoặc còn điểm cần xác nhận, để PENDING/BLOCKED.

## Đầu ra bắt buộc
- Repository audit report (source, tests, build, migration, deployment, git status).
- Agent runtime smoke-test report (agent name, đã spawn chưa, đã wait chưa, kết quả).
- Document consistency report và danh sách mâu thuẫn đã xử lý.
- Baseline: stack observed vs proposed; features implemented vs not implemented; test evidence; backlog/dependencies.
- G0 verdict + evidence; danh sách câu hỏi cần người dùng quyết định.

Không bắt đầu ELMS-001 hoặc bất kỳ feature nào trong lượt này. Không tuyên bố build/test/Agent runtime PASS nếu chưa chạy thực tế.
