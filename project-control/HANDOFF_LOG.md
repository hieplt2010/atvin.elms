# Agent Handoff Log

| Date | Work Item | From → To | Status | Evidence link / files | Gate |
|---|---|---|---|---|---|

## runtime-2812

ELMS-000 · 28/12/2026 · Windows PowerShell · UTC+07. Kiểm tra điều phối tách riêng khỏi xét G0 và kiểm thử ứng dụng.
 
**Điều phối PASS trong phiên.** PM dùng `collaboration.spawn_agent` cho BA và QC trước, sau đó Architect, Dev, Security, DevOps và QA. Cả 7 trả kết quả riêng. PM gọi `send_message`, sau đó dùng `followup_task` và `wait_agent` nhận BA28, timed_out=false. Mã được xác nhận ở lượt giao tiếp theo, chưa tách riêng hiệu lực của tin nhắn đầu. PM đối chiếu `list_agents` và bàn giao cuối. Xem [giờ từng lượt](AGENT_CHECKLIST.md).

- AC-01 đã quan sát trực tiếp. BA dẫn BR-006, BR-010 và mục 7 của tài liệu phạm vi. Architect xác nhận 7 đăng ký. PM giữ vai trò gốc.
- AC-02 và AC-03 được QA rà soát qua 4 tình huống trên tài liệu. QC kiểm tra lại README, G0 và quyền tự điều phối. Security kiểm tra lại trường hợp thiếu quyền phát hành. Cả ba PASS trong phạm vi tài liệu. Chưa chạy vòng sửa lỗi ứng dụng hoặc thử khôi phục phiên mới.
- Phiên cha có quyền ghi đầy đủ, approval never. Chỉ đọc là phạm vi giao việc. Chưa xác minh riêng trạng thái Trust trong giao diện hay cách ly quyền agent. Không thay cấu hình quyền.
- Thư mục không có Git. Dev kiểm kê 55 Markdown, 9 TOML và MANIFEST.json. Chưa có ứng dụng để build. G0 PENDING. Lượt kiểm tra điều phối đã kết thúc. Khi có yêu cầu lập kế hoạch, PM dùng PM-09 và gom quyết định nền tảng còn thiếu trước triển khai.

### Lệnh kiểm chứng

Dev 14:36:13, exit 0. QA 14:38:26, exit 0, tìm thấy các quy tắc AC-01–03.

```powershell
Get-Date -Format o; Get-ChildItem -Force -Recurse -File | Group-Object Extension; Get-Content project-control/STATUS.md -Encoding UTF8 -First 13; Get-Date -Format o
Get-Date -Format o; Select-String -Path AGENTS.md,governance/06*,project-control/BACKLOG.md -Pattern 'Chỉ PM|Gom các|Tiếp tục|FAIL|AC-01|tự quyết|tự chọn|phê duyệt' -Encoding UTF8; Get-Date -Format o
```

DevOps 14:36:24–14:36:47, exit 0, `9 TOML OK 7 config_file OK`.

```powershell
$r=Get-Content "$HOME/.cache/codex-runtimes/codex-primary-runtime/selected-framework"
@'
import pathlib,tomllib
p=pathlib.Path('.codex')
d={f.resolve():tomllib.loads(f.read_text('utf-8-sig')) for f in p.rglob('*.toml')}
a=d[(p/'config.toml').resolve()]['agents']
roles={k:v for k,v in a.items() if isinstance(v,dict)}
assert set(roles)==set('ba architect dev qa qc security devops'.split())
assert all(d[(p/v['config_file']).resolve()]['name']==k for k,v in roles.items())
print(len(d),'TOML OK',len(roles),'config_file OK')
'@ | & "$r/dependencies/python/python.exe" -B -
Get-Date -Format o
exit $LASTEXITCODE
```

## PM-09 · ELMS-000 · 28/12/2026

[PM bàn giao kế hoạch](COMPLETION_PLAN.md) và [chỉ mục](PLAN_INDEX.md). [Checklist](AGENT_CHECKLIST.md) ghi giờ địa phương UTC+07. PM gọi lại 7 vai trò trong phiên bằng followup_task và nhận đủ bàn giao. Dev xác nhận 78 nhóm cùng 5 yêu cầu chung. BA, Architect và QA lập các bảng riêng. DevOps ghi lệnh và kết quả tại [kế hoạch vận hành](PLAN_OPERATIONS.md). Security rà phạm vi G7. QC PASS kế hoạch đề xuất sau khi đối chiếu lại chi phí bảo hành ở M5 và phụ thuộc 002, 100. Không xét G5–G7 phần mềm.

**Điểm dừng** — Đã trình gói DEC-001–003, chưa có xác nhận. G0 PENDING. Sau phản hồi, PM ghi phần được duyệt, kiểm tra lại G0 và chọn đợt đầu theo PM-07. Nếu chỉ duyệt nền tảng, giữ các phần phụ thuộc nghiệp vụ ở trạng thái chờ. Chưa cài công cụ, tạo ứng dụng, chạy E2E hoặc phát hành.

**Kiểm tra tài liệu** — Windows PowerShell tại thư mục gốc, 14:56:41 +07, exit 0. BUSINESS, DESIGN, TESTS, INDEX mỗi bảng 78 mã đúng thứ tự, Flows 11. Đây là kiểm tra cấu trúc.

```powershell
$ErrorActionPreference='Stop'
Get-Date -Format o
$ids=foreach($line in Get-Content docs/15* -Encoding UTF8){
 if($line -match '^## Cross'){break}
 if($line -match '^## (F\d+)'){$f=$Matches[1];$i=0}
 if($line -match '^- '){'UC-{0}-{1:D2}' -f $f,(++$i)}
}
foreach($part in 'BUSINESS','DESIGN','TESTS','INDEX'){
 $rows=Get-Content "project-control/PLAN_$part.md" -Encoding UTF8
 $keys=foreach($row in $rows){if($row -match '^\| .*?(UC-F\d\d-\d\d) \|'){$Matches[1]}}
 if($keys.Count -ne 78 -or ($ids -join ',') -ne ($keys -join ',')){throw $part}
 "$part $($keys.Count)"
}
$flows=Select-String -Path project-control/PLAN_TESTS.md -Pattern 'E2E-\d\d' -AllMatches | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique
if(($flows -join ',') -ne ((1..11 | ForEach-Object {'E2E-{0:D2}' -f $_}) -join ',')){throw 'E2E'}
"Flows $($flows.Count)"
Get-Date -Format o
```

QC kiểm tra độc lập 14:55:10–14:56:18 +07. Sau khi sửa tham số Select-String, hai lệnh dưới trả exit 0. Bốn tập mã trùng khớp, 11 luồng, 78 liên kết đúng tiền tố, đã đối chiếu lại các dòng phụ thuộc.

```powershell
$p='project-control/PLAN_';foreach($f in 'INDEX','BUSINESS','DESIGN','TESTS'){$s=Get-Content "$p$f.md" -Raw -Encoding UTF8;$a=[regex]::Matches($s,'UC-F\d\d-\d\d').Value|Sort-Object -Unique;$a.Count;if($f -eq 'INDEX'){$b=$a}else{Compare-Object $a $b}};([regex]::Matches($s,'E2E-\d\d').Value|Sort-Object -Unique).Count;Get-Date -Format o
(Select-String -Path project-control/PLAN_INDEX.md -Pattern 'ELMS-\d{3}-(F\d\d-\d\d) \| UC-\1 .* AC-\1 \| TC-\1').Count;Select-String -Path project-control/COMPLETION_PLAN.md,project-control/BACKLOG.md,project-control/PLAN_OPERATIONS.md -Pattern 'F07-03|ELMS-100 \||M4' -Encoding UTF8;Get-Date -Format o
```

## M1 · 28/12/2026 · 14:59 +07

ELMS-000 G0 PASS. PM đối chiếu kiểm kê trong FUNCTIONAL_GAP_AUDIT, bằng chứng runtime, 78 UC, phạm vi, backlog, rủi ro và phê duyệt DEC-001–003. Nền ban đầu chưa có mã. Mở phân tích đợt đầu theo COMPLETION_PLAN. Không có ngoại lệ kiểm thử hay phát hành.

### Bàn giao phần đầu M1

Ngày 28/12/2026 lúc 15:25:10 UTC+07, [hồ sơ PM](M1.md). ELMS-002A, 006A và 010A đạt G5, G6 sau sửa và G7 theo phạm vi. Xem [QA](../evidence/m1/QA.md), [QC](../evidence/m1/QC.md) và [Security](../evidence/m1/SECURITY.md). Đã giải quyết BUG-001 và BUG-002. Chưa xét G8/G9, chưa hoàn tất nhóm cha 002, 006, 010. PM mở 010B.1 và theo dõi ISSUE-009 về hướng dẫn mật khẩu. Không thay đổi chính sách đăng nhập.

## Bàn giao sang coding agent khác · 28/12/2026 · 17:05 +07

ELMS-010B.1 · PM → PM ở agent tiếp nhận · **READY** · [bản bàn giao](HANDOFF.md) · [kiểm thử](TEST_REPORT.md).

- Hiện trạng: mã 010B.1 đã xong trong phạm vi, G4 đã ghi tại [M1](M1.md). Chưa có bằng chứng G5, G6, G7. Không xét gate nào trong lượt này.
- Kiểm tra: không có Git nên không có status hay diff. 139 tệp nguồn và hồ sơ được băm trước và sau khi chạy thử, không tệp nào thay đổi. 7 DB demo nguyên vẹn, SHA-256 không đổi.
- Tệp cập nhật: STATUS, BACKLOG, DECISION_LOG, ISSUES, AGENT_CHECKLIST, HANDOFF_LOG. Tệp mới: HANDOFF, TEST_REPORT, evidence/handoff/SOURCE_SHA256.txt. Không sửa mã nguồn.
- Phiên này không gọi agent chuyên môn, nên không có kết luận QA, QC hoặc Security mới.
- Yêu cầu bên nhận: kiểm tra độc lập 010B.1 trước khi mở việc khác.

**Bổ sung sau bàn giao.** Theo yêu cầu của chủ dự án, đã khởi tạo Git và đẩy 141 tệp lên [GitHub](https://github.com/hieplt2010/atvin.elms), nhánh main, commit a79afb8. Không đưa lên DB, bin, obj, node_modules, dist và test-results. Rà mẫu bí mật phổ biến trước khi commit, không phát hiện. Không thay đổi gate.

## 29/12/2026 · PM tiếp nhận · ELMS-010B.1

- Dev sửa BUG-003, BUG-005, BUG-006. PM sửa tài liệu theo BUG-004. PM chạy lại .NET 21/21, Angular 9/9 trước khi giao kiểm tra.
- Kết luận lượt 2: QA, QC và Security đều PASS. Lượt QA 09:57 hỏng do ổ C: đầy, đã chạy lại trên ổ D:.
- PM ghi 010B.1 đạt G7. Còn mở BUG-007 và ISSUE-012 đến ISSUE-016.
- Bản thử, log và script để tại D:\CLAUDE\elms-verify, ngoài dự án.
- Cùng ngày, Dev sửa BUG-007 theo yêu cầu của chủ dự án. QA, QC và Security PASS, PM đóng lỗi. Mở BUG-008 và ISSUE-017.
