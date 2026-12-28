# Agent Catalog

| Agent name | File / registration | Vai trò và phạm vi | Kết quả bắt buộc |
|---|---|---|---|
| Root Agent / PM | `AGENTS.md`; PM reference: `.codex/agents/pm.toml` (không spawn PM con) | Root conversation agent; điều phối, ưu tiên, quyết định gate, quản lý trạng thái và chịu trách nhiệm sản phẩm | Work plan, delegation, gate decisions, release/closure, final report |
| `ba` | `.codex/agents/ba.toml`; đăng ký trong `.codex/config.toml` | Yêu cầu, nghiệp vụ, acceptance criteria | BA package, workflow, rules, questions |
| `architect` | `.codex/agents/architect.toml`; đăng ký trong `.codex/config.toml` | Kiến trúc, ERD, API, ADR, NFR | Design package, ADR, impact analysis |
| `dev` | `.codex/agents/dev.toml`; đăng ký trong `.codex/config.toml` | Code, migration, automated tests theo thiết kế duyệt | Implementation + evidence handoff |
| `qa` | `.codex/agents/qa.toml`; đăng ký trong `.codex/config.toml` | Test độc lập, defect, retest; mặc định read-only | Test report PASS/FAIL/BLOCKED |
| `qc` | `.codex/agents/qc.toml`; đăng ký trong `.codex/config.toml` | Audit độc lập, traceability, docs, evidence; mặc định read-only | QC report và non-conformities |
| `security` | `.codex/agents/security.toml`; đăng ký trong `.codex/config.toml` | Review bảo mật độc lập; mặc định read-only | Security findings/verdict |
| `devops` | `.codex/agents/devops.toml`; đăng ký trong `.codex/config.toml` | Build, CI, deploy docs, backup/rollback | Runbook và release readiness |

Root Agent đóng vai PM xuyên suốt; không spawn `pm` subagent vì sẽ tạo thêm một tầng điều phối không cần thiết. `.codex/agents/pm.toml` là role specification tham chiếu cho PM instructions.

Custom roles phải được đăng ký trong `.codex/config.toml` qua `[agents.<name>]` và `config_file`. TOML hợp lệ chưa chứng minh runtime đã nạp; phải thực hiện runtime smoke test theo `governance/10_RUNTIME_VALIDATION_CHECKLIST.md`.

Role instructions và `sandbox_mode` không tạo ranh giới bảo mật độc lập; subagents kế thừa quyền phiên cha. Cần kiểm tra effective sandbox/approval của Codex runtime.
