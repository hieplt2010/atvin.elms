# QC độc lập · G6 lượt 2 · ELMS-010C.1

- **Verdict: PASS**
- Thời gian: 30/12/2026, 09:14 đến 09:23 (+07)
- Đối tượng: thay đổi chưa commit trên nền `26957bf`, theo `D:\CLAUDE\elms-verify\pm\010C1-R3.sha256`
- Mã băm: đầu lượt và cuối lượt (09:23:30) đều 78/78 khớp, `sha256sum -c` mã thoát 0. HEAD không đổi.

## 1. Kết luận

Ba phát hiện bắt buộc của lượt 1 (QC-C1-01, 02, 03) đã được xử lý. Cả 12 nhóm đột biến không tương đương từng sống sót nay đều bị ca của dự án bắt, đúng điều kiện cần giữ. Không có phát hiện mới mức Trung bình trở lên.

**Mã sản phẩm không đổi.** So R2 với R3 theo tập dòng:
- Chỉ khác `AdminTests.cs`, `AdminRuleTests.cs` (mới), `src/server/EVIDENCE.md` và `src/web/EVIDENCE.md`. Các dòng khác chỉ đổi thứ tự.
- Danh sách băm phủ mọi tệp trong `src` và `scripts`, không sót tệp nào.

QC không dùng verdict của QA, Security, số liệu của Dev hay log `_g*.txt` của phiên bị dừng.

## 2. Trạng thái phát hiện

| Mã | Trạng thái | Căn cứ |
|---|---|---|
| QC-C1-01 | Đóng | `docs/07` ghi "Đã triển khai ở 010C.1". 14 thao tác trong bảng khớp `AdminEndpoints.cs`, và `GET /users/me` ghi thêm trường `access`. |
| QC-C1-02 | Đóng | M1 có bảng UC và AC → giao diện → API → dữ liệu → quyền → ca → bằng chứng cho đủ 6 AC. Các tên ca .NET đều có thật. |
| QC-C1-03 | Đóng | Đột biến 01–06 đều đỏ, xem mục 4. |
| QC-C1-04 | Đóng | Đột biến 07–12 đều đỏ, gồm cả hai chỗ của `editBlockedBy` và từng lệnh trong sáu lệnh ghi. |
| QC-C1-05 | Mở, Thấp | Chưa sửa, theo dõi ở ISSUE-023. Không chặn G6. |
| QC-C1-06 | Đóng | `docs/23` AC-010D-01, `docs/24` TC-010D và BACKLOG dòng 010D đều nhận hai vế liên kết, có dẫn DEC-010C-01. |
| QC-C1-07 | Đóng phần đã sửa | STATUS, BACKLOG, HANDOFF, AGENT_CHECKLIST đã đồng bộ. PM còn phải cập nhật phần "chờ QC", xem mục 6. |
| QC-C1-08 | Đóng | `src/web/EVIDENCE.md` đã bổ sung E2E. README gốc có `-Admin`. M1 ghi khoảng giờ G4 15:30:51–15:33:48 cho cả chuỗi lệnh, chưa ghi riêng từng lệnh, chấp nhận được. |
| QC-C1-09 | Mở, Thông tin | Chưa sửa, theo dõi ở ISSUE-023. |
| BUG-010 | Đủ điều kiện đóng | Theo QC-C1-03 và QC-C1-04. |

## 3. Đọc các ca mới

- 12 ca trong `AdminRuleTests.cs` khẳng định đúng điều kiện tương ứng ở `docs/24` mục 3A.2.
- Mọi lệnh ghi bị từ chối trong các ca này đi qua `AdminLab.Deny`. Hàm này so toàn bộ bảng trước và sau (trừ nhật ký), đòi đúng mã lỗi và đúng một dòng nhật ký từ chối.
- Ba ca chỉ đọc (`hiddenGrants` và hai ca `editBlockedBy`) kiểm nội dung trả về nên không cần so DB. Ca `hiddenGrants` còn kiểm ID chi nhánh B không lộ.
- `WritesShareOneRateLimitPerAccount` dùng hết 30 lượt bằng POST roles trên hai phiên, rồi đòi 429 ở cả sáu lệnh. Ca vẫn chứng minh giới hạn dùng chung giữa các lệnh và tách theo tài khoản, không bị nới so với R2.

## 4. Đột biến

- Chạy 09:18:32–09:23:12 trên ba bản sao đồng thời, 21 mục, neo lỗi 0, không lỗi build.
- Script mới của QC nằm trong `r3`, không chứa `QcProbe.cs`.
- Bộ lọc: `FullyQualifiedName~AdminRuleTests|FullyQualifiedName~WritesShareOneRateLimit`.
- Đối chứng không đột biến: 13/13, mã thoát 0.
- Mỗi đột biến bị bắt có mã thoát 1 và đỏ đúng một ca.

| Đột biến | Ca đỏ | Cần → nhận |
|---|---|---|
| 01 G5 bỏ ủy nhiệm khi gỡ | G5RevokingNeedsDelegationOfEveryKey | 403 target_exceeds_authority → 204 |
| 02 G5 bỏ `grant.read` | G5RevokingNeedsFullViewThroughGrantRead | 403 target_exceeds_authority → 204 |
| 03 P4 chỉ xét Global | P4SelfRoleAppliesToBranchScope | 403 self_role → 204 |
| 04 P5 bỏ khóa ủy nhiệm của vai trò | P5CoversDelegableKeysOfTargetRole | 403 role_exceeds_authority → 204 |
| 05 P5 không đòi Global | P5NeedsGlobalDelegation | 403 role_exceeds_authority → 204 |
| 06 Quản trị gốc bỏ ủy nhiệm | RootNeedsDelegationNotOnlyExecution | 409 last_global_admin → 204 |
| 07 Đảo G5/G6 | G5AuthorityIsDecidedBeforeG6Version | 403 → 409 version_conflict |
| 08 Đảo P5/P6 | P5AuthorityIsDecidedBeforeP6Version | 403 → 409 version_conflict |
| 09 Global-only áp cho ủy nhiệm | DelegationIgnoresGlobalOnlyScopeKind | 204 → 403 grant_exceeds_authority |
| 10 `hiddenGrants` chỉ đếm dòng | HiddenGrantsCoversBranchesInsideOneGrant | true → false |
| 11a `editBlockedBy` khi đọc grants, bỏ cả điều kiện forbidden | GrantViewerWithoutUpdateIsBlockedAsForbidden | forbidden → giá trị khác |
| 11a2 Như trên, chỉ bỏ vế phạm vi | GrantViewerWithoutUpdateIsBlockedAsForbidden | forbidden → giá trị khác |
| 11b `editBlockedBy` khi đọc ma trận | MatrixViewerWithoutUpdateIsBlockedAsForbidden | forbidden → giá trị khác |
| 12a POST users bỏ giới hạn tần suất | WritesShareOneRateLimitPerAccount | 429 → 400 |
| 12b PUT users/{id}/roles | WritesShareOneRateLimitPerAccount | 429 → 400 |
| 12c POST roles | WritesShareOneRateLimitPerAccount | 429 → 400 |
| 12d PUT roles/{id} | WritesShareOneRateLimitPerAccount | 429 → 400 |
| 12e PUT roles/{id}/permissions | WritesShareOneRateLimitPerAccount | 429 → 400 |
| 12f POST branches/{id}/rename | WritesShareOneRateLimitPerAccount | 429 → 400 |

**Một đột biến sống sót, tương đương:** 11a1 do QC thêm, chỉ bỏ vế `!me.Allowed(grant.update)` khi đọc grants. `grant.update` không phải khóa chỉ dành cho Global, nên khi `Execute(grant.update)` phủ chi nhánh của người nhận thì `Allowed` luôn đúng. Vế này thừa về logic, không phải khoảng trống kiểm thử. Kết luận dựa trên đọc mã.

## 5. Lệnh đã chạy

Build và kiểm thử chạy trên bản sao gốc R3 `D:\CLAUDE\elms-verify\qc10c\r3\full`, .NET SDK 10.0.401. Các tệp `src/server` trong bản sao đã đối chiếu băm, khớp hết.

| Lệnh | Thời điểm +07 | Mã thoát | Kết quả |
|---|---|---|---|
| `dotnet restore src/server/ELMS.slnx --locked-mode` | 09:16:50–09:16:54 | 0 | Đạt |
| `dotnet build src/server/ELMS.slnx -c Release --no-restore -m:1 --no-incremental` | 09:16:54–09:17:08 | 0 | 0 cảnh báo, 0 lỗi |
| `dotnet test src/server/ELMS.slnx -c Release --no-build` | 09:17:08–09:18:20 | 0 | 71/71, 0 bỏ qua |
| `node mut.js 1`, `2`, `3` | 09:18:32–09:23:12 | 0 | Mục 4 |
| `node docs.cjs` trên thư mục dự án | trong khoảng 09:14–09:17 | 0 | 91 tệp md, 394 liên kết, 0 hỏng |

## 6. Việc PM cập nhật khi đóng gate

Không chặn PASS:

1. M1: thêm dòng G6 lượt 2 vào bảng gate.
2. ISSUES: đóng BUG-010, giữ ISSUE-023 mở.
3. STATUS dòng 21 và 77, BACKLOG dòng ELMS-010 và 010C, AGENT_CHECKLIST dòng PM và QC: bỏ "chờ QC" hoặc "G6 đang sửa".
4. STATUS: sửa giờ "Cập nhật lần cuối: 2026-12-29 23:15", vì nội dung đã nhắc việc hoàn tất sau mốc này.

## 7. Phần chưa kiểm

- Không chạy lại lint, Vitest, build web, E2E, nâng cấp migration và `Start-Demo.ps1`. Mã liên quan có cùng mã băm với R2, nên kết quả lượt 1 của QC vẫn áp dụng.
- Không chạy lại 67 đột biến API đã bị bắt ở lượt 1. Trong các ca từng bắt chúng, chỉ ca giới hạn tần suất đổi nội dung, và QC không chạy lại đột biến "giới hạn tần suất theo IP". Ca mới vẫn giữ bước kiểm tài khoản khác không bị 429.
- Tám đột biến giao diện sống sót (ISSUE-023) và các hạn chế ở ISSUE-018 đến ISSUE-022.
- Các phần chưa kiểm khác ở mục 7 của báo cáo lượt 1 giữ nguyên.

## 8. Tuân thủ

Không sửa tệp dự án, không commit, không push, không gọi agent khác, không đụng DB demo. Không còn tiến trình nào chạy từ thư mục `r3`. Báo cáo không chứa mật khẩu hay token.

- Nhật ký: `D:\CLAUDE\elms-verify\qc10c\TIEN_DO.md`
- Script: `D:\CLAUDE\elms-verify\qc10c\r3\mut.js`
- Log: `D:\CLAUDE\elms-verify\qc10c\r3\log\` (`_build.txt`, `_test.txt`, `_m1.txt` đến `_m3.txt`, và một tệp cho mỗi đột biến)

**Dòng đề xuất cho AGENT_CHECKLIST (PM ghi thay):** ELMS-010C.1 · QC · 30/12/2026 09:23 +07 · Lượt 2 PASS · QC-C1-01, 02, 03, 04, 06, 07, 08 đóng, QC-C1-05 và 09 theo dõi ở ISSUE-023 · Bước tiếp: PM cập nhật hồ sơ và xét đóng gate.
