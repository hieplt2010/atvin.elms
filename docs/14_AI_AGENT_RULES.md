# 14. AI AGENT RULES – QUY TẮC BẮT BUỘC CHO CODEX

## Vai trò
Tài liệu này là chuẩn kỹ thuật cho Agent Dev và các Agent chuyên môn khi tham gia ELMS. Root Agent là PM điều phối; BA, Architect, Dev, QA, QC, Security và DevOps có ranh giới vai trò riêng theo `AGENTS.md` và `governance/`. Không Agent nào được tự nhận thay vai trò hoặc tự phê duyệt gate của mình.

## Source of truth
Đọc README và toàn bộ tài liệu `docs/` liên quan trước khi code. Khi có xung đột:
1. Yêu cầu mới nhất được người dùng xác nhận.
2. Business rules.
3. Domain model/database/API specs.
4. Kiến trúc.
5. Code hiện tại.

Nếu phát hiện mâu thuẫn, dừng và báo cáo phương án; không tự ý chọn thay đổi phá vỡ dữ liệu.

## Non-negotiable
- Backend .NET 10, frontend Angular, DB SQLite cho MVP.
- Modular Monolith; không tự tách microservices.
- EF Core migrations.
- Không truy cập DB từ Angular.
- Không trả EF entity trực tiếp.
- Không bỏ qua auth, permission, data scope.
- Không hard-code user/password/secret.
- Không dùng dữ liệu thật trong seed.
- Không lưu PII trong QR/log.
- Offline sync idempotent.
- Không tự ý thay đổi trạng thái nghiệp vụ.
- Không đánh dấu task done khi chưa build/test.

## Working protocol
Mỗi task của Dev:
1. Chỉ nhận Work Item đã đạt G3 Ready for Development.
2. Inspect repo và tài liệu đã duyệt; xác nhận phạm vi và file ownership.
3. Code theo lát cắt dọc nhỏ, không tự mở rộng yêu cầu.
4. Chạy formatter/build/unit/integration test phù hợp và lưu command, exit code, output.
5. Cập nhật docs nếu contract/schema thay đổi.
6. Bàn giao file thay đổi, migration/rollback, test evidence, rủi ro và việc còn lại cho PM.
7. Không tự tuyên bố QA/QC PASS; QA và QC được PM gọi độc lập sau G4.

## Code quality
- Nullable reference types bật.
- Async/cancellation token.
- Validation ở server.
- Dependency injection.
- Logging có cấu trúc.
- Error handling thống nhất.
- Unit/integration tests.
- Angular typed forms, lazy loading, accessible UI.
- Không tạo abstraction thừa hoặc generic framework không cần thiết.

## Definition of done
Một feature chỉ hoàn thành khi có:
- Domain/application logic.
- API + validation + authorization.
- Persistence + migration.
- UI states.
- Tests.
- Documentation.
