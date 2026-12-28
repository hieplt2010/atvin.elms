# Prompt đánh giá sẵn sàng phát hành

PM, điều phối đánh giá G8 cho release `[VERSION]`:
1. Xác định phạm vi commit/work item trong release.
2. Gọi `qa` xác minh test suite, regression, smoke test và các defect còn mở.
3. Gọi `qc` audit traceability, tài liệu, migration, cấu hình, checklist nghiệm thu.
4. Gọi `security` đánh giá các thay đổi bảo mật; nếu N/A phải giải trình.
5. Gọi `devops` kiểm tra build artifact, cấu hình môi trường, backup/restore, migration, rollback, health check và runbook.
6. PM kiểm tra toàn bộ verdict và bằng chứng; không suy diễn PASS.
7. Báo cáo RELEASE / NO-RELEASE, rủi ro còn lại, waiver cần xin, checklist sau triển khai.

Không thực hiện deploy production. Chỉ lập kế hoạch và kiểm tra sẵn sàng trừ khi người dùng cho phép rõ ràng.
