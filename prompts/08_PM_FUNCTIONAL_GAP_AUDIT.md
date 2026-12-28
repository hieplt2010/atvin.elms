# PROMPT PM-08 — Audit độ đầy đủ chức năng toàn bộ ELMS

PM, hãy điều phối BA, Architect, Dev (read-only), QA và QC để rà soát toàn bộ repository theo `docs/15_FUNCTIONAL_CATALOG.md` đến `docs/20_END_TO_END_ACCEPTANCE.md`. Không sửa code trong lượt audit này.

Yêu cầu:
1. Lập ma trận F01–F16 và từng use case: có/chưa có UI, API, DB, permission, validation, audit, tests, seed/demo, report.
2. Đối chiếu code thực tế, không suy luận từ tên file/menu hoặc tài liệu.
3. Phân loại `IMPLEMENTED & VERIFIED`, `IMPLEMENTED NOT VERIFIED`, `PARTIAL`, `MISSING`, `CONFLICT`.
4. Chỉ rõ đường dẫn file, endpoint, entity/table, test và bằng chứng thực tế.
5. Tạo backlog gap theo mức Blocker/Critical/High/Medium/Low, dependency và estimate tương đối.
6. Gọi QA đánh giá hành vi; QC đánh giá traceability và tài liệu độc lập.
7. Cập nhật `project-control/BACKLOG.md`, `ISSUES.md`, `RISKS.md`, `STATUS.md`; không tự đánh dấu PASS khi chưa có test.

Kết quả cuối: báo cáo coverage %, số use case theo trạng thái, các gap chặn release, đề xuất thứ tự hoàn thiện. Không thay đổi mã nguồn hoặc dữ liệu.
