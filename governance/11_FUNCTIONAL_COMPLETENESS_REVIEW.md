# 11. FUNCTIONAL COMPLETENESS REVIEW

## Purpose
Prevent the project from being treated as complete when only screens/CRUD or a subset of the lifecycle exists.

## Required review before each module starts
1. BA maps module to F01–F16 and identifies all use cases.
2. BA writes main/alternate/exception flows, fields, validation, states and AC.
3. Architect maps entities, API, permissions, audit, notification and report impacts.
4. PM checks traceability and approves Ready.
5. Dev implements UI + API + SQLite persistence + tests + seed scenario.
6. QA validates positive/negative/state/offline/E2E behavior.
7. QC verifies every requirement has evidence and no placeholder/static/mock-only behavior.

## Definition of complete
A use case is complete only when all applicable items exist: UI, API, domain rule, persistence/migration, authorization/data scope, validation, audit/history, error/empty/loading states, automated test, seed/demo, report/notification impacts, documentation.

## Mock policy
Allowed: simulated GPS/QR device, notification outbox, simulated customer confirmation, generated import file, sample asset/service data. Not allowed: fake success without persisted transaction, static dashboard numbers, mock-only stock balance, hardcoded costs, in-memory-only workflows.

## PM sign-off checklist
- [ ] All F-catalog use cases mapped to backlog.
- [ ] No use case silently omitted.
- [ ] Every state transition and exception has acceptance criteria.
- [ ] Warehouse and costs reconcile to source ledger.
- [ ] KPI formulas and drill-down tested.
- [ ] Seed data deterministic and idempotent.
- [ ] E2E scenarios pass.
- [ ] QA PASS and QC PASS with independent evidence.
- [ ] Remaining exclusions/waivers approved by user and recorded.
