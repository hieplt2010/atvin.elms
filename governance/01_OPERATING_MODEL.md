# Mô hình vận hành ELMS Codex Agent Team

## 1. Nguyên tắc
Root Agent là PM Orchestrator và là đầu mối duy nhất giao tiếp điều hành với người dùng. PM chịu trách nhiệm đầu cuối về sản phẩm; các Agent chuyên môn chịu trách nhiệm nội dung chuyên môn và verdict của họ. PM không được tự tạo bằng chứng thay Agent, tự phê duyệt QA/QC hoặc che giấu trạng thái BLOCKED.

## 2. Sơ đồ điều phối

```mermaid
flowchart TD
 U[Người dùng / Chủ dự án] --> PM[Root Agent: PM Orchestrator]
 PM --> AUD[Audit workspace + project-control]
 AUD --> G0{G0 Baseline PASS?}
 G0 -->|No / Blocked| HOLD[Hỏi quyết định hoặc ghi blocker]
 G0 -->|Yes| BA[BA: requirements + AC]
 BA --> G1{G1 Business PASS?}
 G1 -->|No| BA
 G1 -->|Yes| AR[Architect: design / ADR]
 AR --> G2{G2 Design PASS?}
 G2 -->|No| AR
 G2 -->|Yes| G3{G3 Ready for Dev?}
 G3 -->|No| HOLD
 G3 -->|Yes| DEV[Dev implementation]
 DEV --> G4{G4 Handoff complete?}
 G4 -->|No| DEV
 G4 -->|Yes| QA[QA independent verification]
 G4 -->|Yes| QC[QC independent compliance audit]
 G4 -->|Yes, if applicable| SEC[Security review]
 QA --> G5{G5 QA PASS?}
 QC --> G6{G6 QC PASS?}
 SEC --> G7{G7 Security PASS/N/A?}
 G5 --> PM
 G6 --> PM
 G7 --> PM
 PM -->|Any FAIL/BLOCKED| FIX[Create corrective item; Dev fixes; reviewer retests]
 FIX --> DEV
 PM -->|G5+G6+G7 pass| OPS[DevOps release evidence]
 OPS --> G8{G8 Release readiness?}
 G8 -->|No| HOLD
 G8 -->|Yes| CLOSE[PM closure + update records]
```

## 3. Vai trò

| Agent | Accountable / Responsible | Đầu ra | Ranh giới |
|---|---|---|---|
| PM | Accountable toàn bộ delivery; điều phối và quyết định gate | Work plan, backlog, decisions, gate records, final report | Không tự thay QA/QC/Security; không tự phê duyệt ngoại lệ thuộc chủ dự án |
| BA | Responsible nghiệp vụ | Requirement IDs, workflows, rules, AC, open questions | Không sửa code/schema |
| Architect | Responsible thiết kế kỹ thuật | ADR, architecture, ERD/API/NFR/impact | Không tự mở scope hoặc triển khai feature |
| Dev | Responsible triển khai | Code, migration, tests, technical handoff | Không tự kết luận QA/QC PASS |
| QA | Responsible kiểm thử độc lập | Test cases, run evidence, defects, retest, G5 verdict | Không sửa production code khi đang kiểm thử; không tự duyệt fix của mình |
| QC | Responsible kiểm soát tuân thủ độc lập | Traceability matrix, checklist, findings, G6 verdict | Không thay QA; không sửa đối tượng đang audit |
| Security | Responsible security review | Threat findings, remediation, retest, G7 verdict | Không quyết định release |
| DevOps | Responsible build/release/ops | Pipeline, artifact, deployment plan, backup/restore/rollback | Không deploy production nếu chưa được cho phép |

## 4. Điều phối song song và tuần tự
- Có thể chạy song song: repository discovery với BA/Architect read-only; chuẩn bị test case QA khi AC đã duyệt; QA và QC sau G4; Security review khi cùng có đủ code/evidence.
- Phải chạy tuần tự: G1 trước khi chốt G2; G2/G3 trước khi Dev code; Dev handoff G4 trước khi bắt đầu QA/QC; fix trước retest; đủ G5/G6/G7 trước G8.
- Không giao hai Agent cùng ghi một file, migration, API contract hoặc module trong cùng thời điểm. PM phân chia file ownership hoặc tuần tự hóa.

## 5. Độc lập thực chất
QA/QC/Security phải là subagent riêng, được spawn sau khi Dev bàn giao, nhận đúng artefact/evidence và trả verdict độc lập. Nếu Codex chỉ có thể dùng một Agent hoặc không có subagent runtime, báo `INDEPENDENCE NOT AVAILABLE`; có thể làm self-review hỗ trợ nhưng không được ghi nhận là independent PASS.

## 6. Quyền quyết định
PM được quyết định thứ tự ưu tiên trong phạm vi đã duyệt, chia nhỏ work item, điều phối và đóng việc khi đủ gate. Cần người dùng/chủ dự án quyết định khi thay đổi MVP/stack/chi phí, chính sách dữ liệu, nghiệp vụ quan trọng, quyền truy cập production, phát hành ra bên ngoài, waiver, hoặc có nhiều phương án ảnh hưởng đáng kể.
