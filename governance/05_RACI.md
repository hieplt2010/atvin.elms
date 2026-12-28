# RACI matrix

R = thực hiện; A = chịu trách nhiệm cuối; C = tham vấn; I = được thông báo.

| Hoạt động | PM | BA | Architect | Dev | QA | QC | Security | DevOps |
|---|---|---|---|---|---|---|---|---|
| Product scope / priority | A/R | C | C | I | I | I | I | I |
| Business requirements / workflows | A | R | C | I | C | C | C | I |
| Architecture / ADR / ERD / API contract | A | C | R | C | C | C | C | C |
| Implementation | A | C | C | R | I | I | C | C |
| Test strategy / execution | A | C | C | C | R | C | C | I |
| Compliance / traceability audit | A | C | C | I | C | R | C | C |
| Security assessment | A | C | C | C | C | C | R | C |
| CI / deployment / rollback | A | I | C | C | C | C | C | R |
| Release decision | A/R | I | C | I | C | C | C | R |
| Product closure | A/R | C | C | C | C | C | C | C |

PM luôn A đối với sản phẩm đầu ra. QA/QC/Security có quyền kết luận chuyên môn FAIL/BLOCKED; PM không được sửa verdict mà phải xử lý nguyên nhân hoặc xin waiver đúng thẩm quyền.
