# QC độc lập · G6 · ELMS-010C.1

- **Verdict: FAIL**
- Thời gian: 29/12/2026, 22:18:45 đến 23:04:30 (+07)
- Đối tượng: thay đổi chưa commit trên nền `26957bf`, theo `D:\CLAUDE\elms-verify\pm\010C1-R2.sha256`
- Mã băm: đầu lượt (22:18:45) 77/77 khớp, cuối lượt (23:04:30) 77/77 khớp, `sha256sum -c` mã thoát 0, HEAD không đổi.

## 1. Kết luận

**Không tìm thấy sai lệch chức năng trong mã sản phẩm.** Build, lint, kiểm thử, migration, hợp đồng JSON và E2E đều đạt khi QC tự chạy lại.

G6 chưa đạt vì ba phát hiện mức Trung bình:

1. **QC-C1-01:** `docs/07` ghi "chưa có mã" cho phần đã có mã.
2. **QC-C1-02:** M1 thiếu bảng truy vết bắt buộc cho 010C.1.
3. **QC-C1-03:** bộ kiểm thử vẫn xanh khi bỏ một số điều kiện ủy nhiệm, gồm điều kiện khi gỡ quyền.

Ở 010B.1 lượt 1, hai loại thiếu sót hồ sơ đầu tiên cũng bị xếp Trung bình và làm G6 FAIL. QC áp dụng cùng chuẩn. Việc sửa chỉ gồm tài liệu và kiểm thử, dự kiến không cần đổi mã sản phẩm.

QC không dùng verdict của QA hay Security để kết luận.

## 2. Phát hiện

| Mã | Mức | Phát hiện | Cách sửa |
|---|---|---|---|
| QC-C1-01 | Trung bình, bắt buộc | `docs/07_API_SPEC.md` dòng 26 ghi "Đây là thiết kế, chưa có mã." 14 thao tác đã có trong `AdminEndpoints.cs`. | Sửa trạng thái theo thực tế. |
| QC-C1-02 | Trung bình, bắt buộc | Mục ELMS-010C.1 trong `project-control/M1.md` không có bảng UC → AC → UI → API → DB → quyền → TC → bằng chứng. Trái docs/19 mục 4 và docs/24 mục 7.4. Mục 010B.1 có bảng này. | Thêm bảng. Có thể dựa trên mục 3 dưới đây. |
| QC-C1-03 | Trung bình, bắt buộc hoặc cần waiver | Thiếu ca kiểm thử cho điều kiện ủy nhiệm và tự nâng quyền. Bỏ các điều kiện ở mục 5.2 mà 59 ca của dự án vẫn đạt. Ví dụ: bỏ kiểm ủy nhiệm khi gỡ thì quản trị chi nhánh gỡ được vai trò quản trị của người khác (204 thay vì 403). Mã R2 hiện chặn đúng. | Thêm ca cho các dòng ghi QC-C1-03 ở mục 5.2. Mẫu: `D:\CLAUDE\elms-verify\qc10c\r2\QcProbe.cs`. |
| QC-C1-04 | Thấp | Các đột biến sống sót còn lại ở mục 5.2, gồm thứ tự G5/G6 và P5/P6, `hiddenGrants`, `editBlockedBy`, giới hạn tần suất. Ca tần suất của dự án chỉ dùng POST roles, PUT roles/{id} và POST users. | Thêm ca tương ứng. |
| QC-C1-05 | Thấp | 8 đột biến giao diện không bị Vitest lẫn E2E bắt (mục 5.3). | Ưu tiên U01, U11, U13, U16, U24. |
| QC-C1-06 | Thấp | Hai vế liên kết nhân viên đã hoãn, nhưng AC-010D-01/TC-010D-01 và dòng 010D trong BACKLOG chưa nêu chúng là điều kiện nghiệm thu. | Thêm hai vế và dẫn DEC-010C-01 ở nơi nhận. |
| QC-C1-07 | Thấp | Chưa đồng bộ: STATUS (còn "Chưa có mã: 010C", số ca cũ), BACKLOG dòng 15 và 42, HANDOFF dòng 46, dòng Dev API trong AGENT_CHECKLIST chưa ghi 59/59. | PM cập nhật khi đóng gate. |
| QC-C1-08 | Thấp | `src/web/EVIDENCE.md` còn ghi E2E trên API thật "CHƯA CHẠY". M1 G4 không ghi giờ từng lệnh. README gốc không nhắc `-Admin`. | Bổ sung, giữ nguyên lịch sử. |
| QC-C1-09 | Thông tin | Khi `/users/me` lỗi mạng tạm thời, `profile` thành null. Tên người dùng, menu và liên kết quản trị ẩn tới lần chuyển trang kế. Kết luận từ đọc mã, chưa tái hiện. | Cân nhắc thử lại hoặc báo lỗi. |

## 3. Truy vết

Đã mở mã từng ca được ánh xạ. Khẳng định trong ca khớp nội dung hồ sơ mô tả, trừ các khoảng trống ở mục 2.

| AC | Thiết kế và API | Mã | Kiểm thử | Kết quả |
|---|---|---|---|---|
| AC-IAM-01 | 3A, `/users`, `/roles`, `/permissions`, `/users/me` | `AdminEndpoints.cs`, `Infrastructure/Administration.cs`, `BranchReader.cs`, `session.ts`, `data.ts` | Tc01c, Tc03bBranch, Tc03d, `ScopeMatrixAndQueries`, `admin.spec.ts`, E2E | Đạt |
| AC-IAM-02 | Version và giao dịch, R1–R8 | `Administration.cs`, `ElmsDb.cs`, `admin/shared.ts` | `InterleavedWrite` (R1, R2a/b, R3, R7a/b), `AuthorityIsCheckedAgain` (R4–R6), `R8FailedLogin`, Tc02a, Tc02b, Vitest 409 và mất mạng | Đạt |
| AC-010C-01 | POST/GET users | `admin/users.ts` | Tc01a01d, Tc01b (2 ca), Tc01c, E2E | Đạt phần 010C.1. Hai vế liên kết đã hoãn |
| AC-010C-02 | G1–G9, P1–P7, sửa tên chi nhánh | `admin/{grants,preview,roles,rename}.ts` | Tc02a, Tc02b, 5 ca `preview.spec.ts`, Tc03bDelegation | Hành vi đạt, thiếu ca (QC-C1-03) |
| AC-010C-03 | Phạm vi, ủy nhiệm, quản trị gốc | `RootLevel`, `MembershipScopes` | Tc03a04e, Tc03bBranch/Global/Delegation, Tc03c, Tc03d, Bug009 (2 ca) | Hành vi đạt, thiếu ca (QC-C1-03) |
| AC-010C-04 | Nhật ký và hoàn tác | `Audit.cs` | Tc04a04d, Tc04b, Tc04c, Tc03a04e | Đạt, kiểm ở API |

| Ca | Nơi kiểm |
|---|---|
| C01 | Tc02a |
| C02–C09, C11–C13, C15 | Tc03bBranch |
| C10, C13, C14, C17, C20, C21 | Tc03bGlobal. C17 chỉ kiểm mã 204 |
| C16, C18, C19 | Tc03bDelegation |
| BUG-009 | Hai ca Bug009, gồm C18/C19 và trường hợp có hai quản trị gốc |

**Việc hoãn hai vế liên kết nhân viên:** được ghi nhận và truy vết đủ ở phía chuyển đi (DEC-010C-01, docs/23, docs/24, docs/07, M1). Phía nhận còn thiếu, xem QC-C1-06. Việc hoãn không phải lý do FAIL.

## 4. Lệnh đã chạy

Tất cả chạy trên bản sao `D:\CLAUDE\elms-verify\qc10c\r2\full`, .NET SDK 10.0.401, Node 22.13.0.

| Lệnh | Thời điểm +07 | Mã thoát | Kết quả |
|---|---|---|---|
| `dotnet restore ELMS.slnx --locked-mode` | 22:19:46–22:19:50 | 0 | Đạt |
| `dotnet build … -c Release --no-restore -m:1 --no-incremental` | 22:19:50–22:20:03 | 0 | 0 cảnh báo, 0 lỗi |
| Cùng lệnh, `-c Debug` | 22:20:03–22:20:10 | 0 | 0 cảnh báo, 0 lỗi |
| `dotnet test ELMS.slnx -c Release --no-build` | 22:20:10–22:21:22 | 0 | 59/59 |
| `npm.cmd run lint` | 22:23:30–22:23:42 | 0 | Đạt |
| `npm.cmd test` | 22:23:42–22:25:15 | 0 | 30/30, 4 tệp |
| `npm.cmd run build` | 22:25:15–22:25:47 | 0 | Initial 359,95 kB, khớp EVIDENCE |
| `node docs.cjs` | khoảng 22:30 | 0 | 90 tệp md, 372 liên kết, 0 hỏng |
| `dotnet ef migrations has-pending-model-changes` | khoảng 22:32 | 0 | Snapshot khớp |
| `dotnet ef migrations script TrackingFields IamAdministration` | khoảng 22:32 | 0 | Không dựng lại hay xóa bảng |
| `node upgrade.mjs` | 22:32:58–22:33:36 | 0 | Đạt, xem mục 6 |
| Đủ bộ API kèm 12 ca QcProbe, mã gốc | 22:37:57–22:39:20 | 0 | 71/71 (59 của dự án, 12 của QC) |
| `Start-Demo.ps1 -Test` | 22:54:21–22:55:42 | 0 | E2E 18/18 trên API thật và Edge |
| `Start-Demo.ps1 -Admin` | 23:04:11–23:04:27 | 0 | `demo.admin` và `demo.admin.a` đăng nhập được, dừng sạch |

`upgrade.mjs` lần đầu lỗi (mã 1, 22:32:36) do script QC nhập hàm `backup` mà Node 22.13 không có. Đã sửa script và chạy lại. Đây không phải lỗi dự án.

Khi chạy Start-Demo, LOCALAPPDATA trỏ sang ổ D và reporter Playwright trong bản sao đổi sang JSON. Bảy thư mục demo gốc không bị đụng.

## 5. Đột biến

### 5.1 API: 81 đột biến, 0 lỗi build

Lượt lọc 22:22:41–22:36:54: 67 bị bắt, 14 sống sót.

| Nhóm bị bắt | Đột biến | Ca bắt chính |
|---|---|---|
| G3–G4 | bỏ phạm vi đích, bỏ `self_grant`, đảo G4/G5 | Tc03d, Tc03bBranch, Tc03bGlobal |
| G6 | bỏ version cả hai lớp, bỏ so version đầu, bỏ `branch_required`, bỏ ngoại lệ dòng rỗng | R1, C20, Tc03c |
| G7 | lộ ID cho quản trị chi nhánh, bỏ `role_unknown`, bỏ `branch_unknown` | C09, C10 |
| G8–G9 | bỏ Controls, chỉ xét dòng mới thêm, bỏ G9 | C04, C08, C18, Bug009 |
| P3–P7 | 404 ma trận khác, bỏ `self_role`, bỏ khóa cũ, bỏ khóa mới, bỏ version, bỏ P7 | Tc03d, C14, C16, Tc02b, R2a/b, C19 |
| Quản trị gốc | bỏ Working, bỏ thực thi, chỉ xét `grant.update`, chỉ xét `permission.update`, bỏ mức khóa, không phân biệt khóa, Working bỏ qua dòng không Global | Bug009, C18, C19 |
| Phạm vi | bỏ khóa ủy nhiệm trong Reach, Covers tập rỗng, Covers mọi phạm vi, GlobalOnly trong Allowed, Allowed nhận Assigned, đọc lại `Role.Scope` cũ, Me sai phạm vi | Assignable, Tc03bBranch, Tc03c, Tc02a |
| MembershipScopes | thiếu dòng khi đọc quản trị, khi đọc chi nhánh, ở seeder, giữ Assignments khi rời Branch | Tc03c, Tc03a04e |
| 404 và danh sách | 404 khác nhau ở sửa tên, người dùng, edit-version, chi tiết, GET grants; danh sách và tạo người bỏ phạm vi; ẩn quyền không lọc chi nhánh | Tc03d, Tc01b, Tc01c, Tc03bBranch |
| Nhật ký | bỏ từng lệnh trong sáu lệnh ghi, sai BranchId, bỏ Actor, bỏ UpdatedBy, từ chối theo kết nối, bỏ code | Tc04a, Tc04b, Bug003 |
| Hoàn tác | commit khi từ chối, commit trước nhật ký | Tc03b, Bug009, Tc04c |
| Version và khác | tên vai trò, ma trận, tên chi nhánh, grants không đổi version; danh mục bỏ kiểm quyền; kiểm hình thức trước quyền; tần suất theo IP | Tc01a, Tc02a, Tc01c, R1, R3, R8 |
| Migration | không chép phạm vi, bỏ DisplayName | Tc03a04e |

### 5.2 API: 14 đột biến sống sót, đã chạy lại đủ bộ (22:39–22:48)

Cả 14 vẫn sống sót trước đủ 59 ca của dự án. Ca QcProbe chứng minh 12 đột biến không tương đương.

| Đột biến | Hành vi sai quan sát được | Phân loại |
|---|---|---|
| G5 bỏ ủy nhiệm khi gỡ | 204 thay vì 403 `target_exceeds_authority` | QC-C1-03 |
| G5 bỏ điều kiện `grant.read` | 204 thay vì 403 | QC-C1-03 |
| P4 chỉ xét phạm vi Global | 204 thay vì 403 `self_role` | QC-C1-03 |
| P5 bỏ khóa ủy nhiệm của vai trò | 204 thay vì 403 `role_exceeds_authority` | QC-C1-03 |
| P5 không đòi Global | 204 thay vì 403 | QC-C1-03 |
| Quản trị gốc bỏ ủy nhiệm | 204 thay vì 409 `last_global_admin` | QC-C1-03 |
| Đảo G5/G6 | 409 thay vì 403 | QC-C1-04 |
| Đảo P5/P6 | 409 thay vì 403 | QC-C1-04 |
| Global-only áp cho ủy nhiệm | 403 `grant_exceeds_authority`, chặt hơn đặc tả | QC-C1-04 |
| `hiddenGrants` chỉ đếm dòng | Không báo chi nhánh bị ẩn trong một dòng | QC-C1-04 |
| `editBlockedBy` bỏ `forbidden` | Sai lý do khóa sửa | QC-C1-04 |
| Sửa tên chi nhánh bỏ giới hạn tần suất | 400 thay vì 429 | QC-C1-04 |
| G6 bỏ điều kiện trong ExecuteUpdate | Không có | Tương đương: version đã so trong cùng giao dịch giữ khóa ghi |
| GlobalOnly trong Execute | Không có | Tương đương ở API: Allowed đã đòi lần cấp Global |

Hai kết luận tương đương dựa trên đọc mã, đồng thời 71/71 ca vẫn đạt.

### 5.3 Giao diện: 36 đột biến (22:48:01–22:54:02)

Mỗi đột biến chạy đủ 30 ca Vitest: 26 bị bắt, 10 sống sót.

**Bị bắt:** U02–U10, U12, U15, U17–U23, U26, U27, U30–U33, U35, U36. Nhóm này gồm xem trước, 409, mất mạng, 403/404 xóa dữ liệu cũ, đổi phiên, xóa mật khẩu sau khi gửi và khóa ma trận.

Mười đột biến sống sót được chạy tiếp với E2E:

| Đột biến | E2E | Ghi chú |
|---|---|---|
| U14 phân trang không gửi số trang | Bị bắt | `branches.spec.ts` |
| U34 menu bỏ điều kiện quyền | Bị bắt | `admin.spec.ts` |
| U01 coi chi nhánh null là được phép | Sống sót | Người ngoài phạm vi có thể thấy liên kết thừa, API vẫn quyết định |
| U11 bỏ giới hạn 20 dòng và 300 chi nhánh | Sống sót | Mất kiểm tra trước khi gửi |
| U13 bỏ chặn rời trang khi đang lưu | Sống sót | Chưa có ca |
| U16 bỏ thông báo riêng cho 429 | Sống sót | Chưa có ca |
| U24 không xóa tên chi nhánh đã nhớ khi đổi quyền | Sống sót | Liên quan yêu cầu xóa dữ liệu cũ |
| U25 liên kết sửa gồm cả chi nhánh đã xem được | Sống sót | Liên kết trùng |
| U28 gửi `branchIds` với phạm vi khác Branch | Sống sót | Chưa có ca |
| U29 bỏ chặn gửi khi đang khóa | Sống sót | Gần tương đương ở màn cấp vai trò vì nút đã tắt. Chưa xét hết màn khác |

Tám đột biến cuối chạy E2E **trong một lượt gộp** (22:55:43–22:56:44, 18/18), không chạy riêng. QC chưa viết ca chứng minh tính không tương đương cho chúng, nên chỉ xếp Thấp.

## 6. Migration, hợp đồng và hồi quy

- **Migration:** migration cũ không bị sửa. DB tạo bằng mã `26957bf` nâng cấp đúng: số dòng và mọi cột cũ của AspNetUsers giữ nguyên, 9 dòng MembershipScopes khớp `Role.Scope` cũ, `foreign_key_check` rỗng. Phiên cũ còn dùng được, sáu dòng ma trận quyền giống trước.
- **Hợp đồng JSON:** JSON thật, interface TypeScript, docs/07 và 3A.4 khớp tên trường. 14 thao tác khớp bảng docs/07.
- **Thư viện:** không thêm gói, không đổi tệp khóa hay cấu hình build.
- **Kiểm thử cũ:** không bị xóa hay nới. `ApiTests` đổi 6 thành 15 đường dẫn theo 3A.11. `AbortTests` chỉ chuyển hàm hỗ trợ.
- **`branches.ts` và `session.ts`:** không thấy hồi quy qua đọc mã, Vitest và E2E. Điểm nhỏ duy nhất là QC-C1-09.
- **README hai phía và `Start-Demo.ps1`:** đúng với kết quả chạy. Số liệu 59/59 và 30/30 trong EVIDENCE và M1 khớp.
- **Tài liệu:** đọc thấy tiếng Việt có dấu. Lệnh quét tự động dòng thiếu dấu bị lỗi locale nên không dùng làm bằng chứng.

## 7. Phần chưa kiểm

- `Start-Demo.ps1 -Restore`, nhập mật khẩu tương tác, và chạy không có `-Admin` hay `-Test`.
- Trình duyệt ngoài Edge, trình đọc màn hình, hiệu năng và tải.
- Các hạn chế đã ghi ở ISSUE-018 đến ISSUE-022.
- Từng đột biến giao diện sống sót chạy riêng với E2E.

## 8. Điều kiện xét lại

1. Sửa QC-C1-01 và QC-C1-02.
2. Bổ sung ca cho QC-C1-03, hoặc có waiver bằng văn bản của chủ dự án.
3. Chạy lại đủ bộ API và cập nhật mã băm. QC sẽ chạy lại sáu đột biến thuộc QC-C1-03 và soát phần tài liệu đổi.

Các phát hiện Thấp không chặn G6, nên xử lý khi đóng hoặc ghi vào ISSUES.

## 9. Tuân thủ

Không sửa tệp dự án, không commit, không push, không gọi agent khác. Không còn tiến trình nào chạy từ thư mục QC, cổng 5080 và 45271 đã trống. Báo cáo không chứa mật khẩu hay token.

- Nhật ký: `D:\CLAUDE\elms-verify\qc10c\TIEN_DO.md`
- Script: `D:\CLAUDE\elms-verify\qc10c\r2\mut.js`, `mutui.js`, `QcProbe.cs`, `upgrade.mjs`, `docs.cjs`, `e2e.ps1`
- Log: `D:\CLAUDE\elms-verify\qc10c\r2\log\`

**Dòng đề xuất cho AGENT_CHECKLIST (PM ghi thay):** ELMS-010C.1 · QC · 29/12/2026 23:04 +07 · FAIL · QC-C1-01, 02, 03 mức Trung bình, còn lại Thấp hoặc Thông tin · Bước tiếp: sửa hồ sơ, thêm ca kiểm thử, gọi lại QC.
