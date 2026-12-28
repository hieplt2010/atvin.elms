# 19. REQUIREMENT TRACEABILITY & FEATURE COMPLETENESS

## 1. Mandatory traceability chain
`Business Goal → Module → Use Case → User Story → Acceptance Criteria → UI Screen → API → Domain Entity/Table → Test Case → Evidence`.

Mỗi use case phải có ID ổn định, ví dụ `UC-SRV-001`. Không coi tên module hoặc menu là bằng chứng chức năng đã hoàn thành.

## 2. Required artifact per feature
- Actor/role and preconditions.
- Main flow, alternate flows, exception flows.
- Business rules and state machine.
- Field-level data dictionary, required/optional, validation, uniqueness.
- Permission matrix and data scope.
- UI screen and user feedback states.
- API contract and error cases.
- Database entities, FK/index/constraints, migration.
- Audit/history requirements.
- Notifications and reports impacted.
- Unit, integration, UI/E2E and security test cases.
- Seed/demo scenario and expected result.

## 3. Feature completeness status
Use `NOT STARTED`, `ANALYSIS`, `DESIGN`, `READY`, `IN DEVELOPMENT`, `DEV COMPLETE`, `QA PASS`, `QC PASS`, `ACCEPTED`. Do not use generic `DONE` without links to evidence. A module is Accepted only when all mandatory use cases are accepted or explicitly waived by product owner.

## 4. Coverage matrix template
| Requirement ID | Use Case | Story | AC | UI | API | DB | Permission | Test | Demo | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| UC-XXX-001 | ... | ... | AC-... | ... | ... | ... | ... | ... | ... | NOT STARTED |

## 5. Completeness review
PM phải yêu cầu BA lập catalog và traceability; Architect đối chiếu domain/schema/API; Dev đối chiếu code; QA kiểm tra hành vi; QC kiểm tra traceability và evidence. Thiếu một mắt xích là gap, không được đánh dấu module hoàn thành.

## 6. No fake completion
- TODO, disabled button, hardcoded response, static dashboard, in-memory-only data, fake PASS, unimplemented route/API đều là NOT COMPLETE.
- Mock data được phép chỉ khi được lưu/đọc qua SQLite và đi qua cùng use case/API thật.
- Không được dùng seed data để che lỗi logic hoặc tạo test evidence giả.
