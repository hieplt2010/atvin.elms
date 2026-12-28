# QA độc lập · ELMS-002A, ELMS-006A và ELMS-010A

**Lượt 1 đạt (PASS) trong phạm vi phần đầu M1.** QA trả kết quả để PM xét G5. Kiểm tra từ 15:18:14 đến 15:22:35 ngày 28/12/2026, UTC+07. [Phạm vi M1](../../project-control/M1.md), [yêu cầu](../../docs/21_M1_REQUIREMENTS.md), [thiết kế](../../docs/22_M1_DESIGN.md). Không đóng toàn bộ F01, F14, M1 hay E2E-10.

Chạy tuần tự từ gốc dự án, Windows NT 10.0.26300, PowerShell 5.1.26100.9818, SDK 10.0.401, .NET 10.0.16, Node 22.13.0, npm 11.4.1, Vitest 4.1.12, Playwright với Edge, Python 3.12.14, SQLite 3.53.1 trong phép kiểm tra khởi động lại. Dùng dữ liệu demo riêng, không in bí mật. Tệp bổ sung matrix.spec.ts của Dev không thuộc bộ kiểm thử gốc lượt 1.

| Lệnh | Giờ | Mã thoát | Kết quả |
|---|---|---|---|
| 1 | 15:18:59–15:19:32 | 0 | Build hoàn tất 15:19:05, 0 cảnh báo, 0 lỗi. xUnit 12/12, 23,409 giây. |
| 2 | 15:19:38–15:19:49 | 0 | Một tệp, 4/4 ca đạt, 3,88 giây. |
| 3 | 15:19:57–15:20:45 | 0 | Build Debug 0 cảnh báo và 0 lỗi, npm.cmd run e2e mã 0 trên bộ gốc branches.spec.ts gồm 8 ca. BUG-001 kiểm tra lại đạt. Script đã yêu cầu đúng trang ELMS tại 127.0.0.1:45271, HTTP 401 trực tiếp và qua proxy trước khi chạy Playwright. |
| 4 | 15:22:01 | 0 | Tệp kết quả lúc 15:20:42 báo status passed và failedTests rỗng. |
| 5 | 15:20:53–15:20:59 | 1 dự kiến | Đổi số dòng kỳ vọng từ 2 sang 3 trong bản kiểm tra chỉ ở bộ nhớ. Phát hiện RuntimeError: branch count or code trên cổng 65447. Không sửa mã nguồn. |
| 6 | 15:21:05–15:21:15 | 0 | Cổng 49293 rồi 49308. Đăng nhập 200 hai lần, hai chi nhánh, thoát 204, ba dòng nhật ký. Mở lại còn đủ ba dòng, phiên cũ 401, phiên còn hiệu lực 200, đăng nhập mới 200, ID giữ nguyên, thêm AccessDenied 401 và Login 200. |
| 7 | 15:21:46–15:22:11 | 0 | Kiểm tra giao diện và phản hồi HTTP theo từng quyền trong bảng dưới, dùng tiến trình riêng. |
| 8 | 15:22:19 | 1 | Hệ điều hành còn liệt kê cổng sau khi dừng. Kiểm tra lại bằng mở cổng độc quyền ở lệnh 9. |
| 9 | 15:22:35 | 0 | Free 5080, Free 45271. |

Bản Debug dùng cho lệnh 5 và 6 có cùng SHA256 `b26b793a9a944fb68cbe679ffbcd44e18b2af902f805368a4334abc1a20dbcf1`.

## Đối chiếu TC-M1 với AC-M1 cùng số

| TC-M1 | Lệnh và bằng chứng |
|---|---|
| 03, 09 | 1, 3, 7. UnionRequiresBothRoleAndPermission, ScopeMatrixAndQueries và ma trận dưới. Bộ thử xác minh tổng đã lọc, tìm B khi chỉ có A cho 0, 404 khi truy vấn ID ngoài quyền hoặc sai, thu hồi quyền có hiệu lực trên phiên đang mở. |
| 06 | 1, 3, 6. RestartAndRevokedSessions, ProductionDoesNotSeed, LiveAccountAndContract kiểm tra migration và khởi động lại, hai chi nhánh, tám tài khoản, không tạo tài khoản thử ở Production, WAL và khóa ngoại. |
| 07 | 1–3. DenialsLockoutAndRateLimit kiểm tra trống 400, sai, khóa, nghỉ việc, chưa tồn tại 401, năm lần sai khóa tạm 5 phút, vượt hạn mức 429. RestartAndRevokedSessions xác minh hết phiên. Giao diện từ chối trường trống và hai tài khoản bị hạn chế. |
| 08 | 1–3. CheckPage và ScopeMatrixAndQueries thử tham số biên, tìm tên tiếng Việt và lọc mã. Angular kiểm tra dọn kết quả cũ, lỗi mạng và nút thử lại. Trình duyệt thử đổi thứ tự, phân trang, lọc và chi tiết. |
| 10 | 1, 3, 6. Sau đăng xuất, quay lại không có chi tiết, gửi lại phiên cũ 401, phiên khác vẫn hợp lệ. |
| 11 | 1, 6. Kiểm tra Login 200 và 401, Logout 204, từ chối truy cập, TraceId, thời gian và người dùng khi xác định được. Kiểm tra nhật ký không chứa mật khẩu, token thử hoặc tên nhập sai. |
| 12 | 1–7. Đơn vị, tích hợp SQLite, trình duyệt, đối chứng sai và lần chạy lại đúng đều cho kết quả dự kiến. |

| Tình huống | Danh sách | A | B |
|---|---|---|---|
| Chưa xác thực | Chuyển đăng nhập | Chuyển đăng nhập | Chuyển đăng nhập |
| global | 2 | 200 | 200 |
| a | 1 | 200 | 404 |
| ab | 2 | 200 | 200 |
| empty | 0 | 404 | 404 |
| assigned | 403 | 403 | 403 |
| customer | 403 | 403 | 403 |

Trong lệnh 7, giá trị -1 biểu diễn danh sách bị từ chối 403. Ở tình huống chưa xác thực, kiểm tra chuyển trang trên UI kết hợp phản hồi 401 của API trong lệnh 1. Kết quả 403 và 404 không hiển thị dữ liệu chi tiết.

AC-M1-01, 02 thuộc rà soát hồ sơ. AC-M1-04, 05 mới có thiết kế cho các đợt sau. Chưa thử nâng cấp dữ liệu từ bản phát hành trước, tải lớn hoặc toàn bộ luồng E2E-10.

## Lệnh tái hiện

### 1. Máy chủ Release

```powershell
Get-Date -Format o; Set-Location src/server; dotnet build ELMS.slnx -c Release --no-restore -m:1; if($LASTEXITCODE){exit $LASTEXITCODE}; Get-Date -Format o; dotnet test ELMS.slnx -c Release --no-build --logger "console;verbosity=normal"; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

### 2. Kiểm thử đơn vị Angular

```powershell
Get-Date -Format o; $env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"; $env:NG_CLI_ANALYTICS='false'; Set-Location src/web; npm.cmd test; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

### 3. Luồng giao diện gốc

```powershell
Get-Date -Format o; $env:NG_CLI_ANALYTICS='false'; powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

### 4. Đối chiếu tệp kết quả

```powershell
Get-Date -Format o; Get-Item src/web/test-results/.last-run.json | Select-Object LastWriteTime; Get-Content src/web/test-results/.last-run.json; Get-ChildItem src/web/e2e | Select-Object Name,LastWriteTime
```

### 5. Đối chứng sai trong bộ nhớ

```powershell
Get-Date -Format o; $r=Get-Content "$HOME/.cache/codex-runtimes/codex-primary-runtime/selected-framework"; $source=Get-Content scripts/Test-Restart.ps1 -Raw -Encoding UTF8; $trial=$source.Split("@'")[0]; $trial=[regex]::Match($source,"(?s)from contextlib.*?(?=\r?\n'@)").Value.Replace('len(items) == 2','len(items) == 3'); if(!$trial.Contains('len(items) == 3')){throw 'Missing control'}; $trial | & "$r/dependencies/python/python.exe" -I -B - src/server/ELMS.Api/bin/Debug/net10.0; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

### 6. Chạy lại với kỳ vọng gốc

```powershell
Get-Date -Format o; powershell.exe -NoProfile -File .\scripts\Test-Restart.ps1; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```

### 7. Kiểm tra độc lập từng ô quyền bằng Edge

```powershell
Get-Date -Format o
$env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"
$env:NG_CLI_ANALYTICS='false'
Set-Location src/web
@'
const { chromium,expect }=require('@playwright/test');
const {spawn}=require('node:child_process');
const pw=require('node:crypto').randomBytes(36).toString('base64')+'Aa1!';
const app=spawn('powershell.exe',['-NoProfile','-File','../../scripts/Start-Demo.ps1'],{windowsHide:true,env:{...process.env,ELMS_DEMO_PASSWORD:pw}});
let output='',browser,step='startup';
app.stdout.on('data',d=>output+=d);
app.stderr.on('data',()=>{});
(async()=>{
try{
 for(let i=0;i<180 && !output.includes('http://127.0.0.1:45271/');i++){
   if(app.exitCode!==null)throw Error();
   await new Promise(r=>setTimeout(r,1000));
 }
 if(!output.includes('http://127.0.0.1:45271/'))throw Error();
 browser=await chromium.launch({channel:'msedge'});
 let paths;
 for(const [role,n,a,b] of [['global',2,200,200],['a',1,200,404],['ab',2,200,200],['empty',0,404,404],['assigned',-1,403,403],['customer',-1,403,403],['anonymous',-2,401,401]]){
  const p=await browser.newPage({baseURL:'http://127.0.0.1:45271'});
  p.setDefaultTimeout(9000);
  step=role+' list';
  if(role==='anonymous'){
    for(const path of ['/branches',...paths]){await p.goto(path);await expect(p).toHaveURL(/\/login$/);await expect(p.locator('dd,tbody')).toHaveCount(0);}
    console.log('anonymous list A B redirected');await p.close();continue;
  }
  await p.goto('/login');
  await p.locator('#account').fill('demo.'+role);
  await p.locator('#password').fill(pw);
  const query=p.waitForResponse(r=>r.url().includes('/api/v1/branches?'));
  await p.getByRole('button',{name:/^.+$/}).last().click();
  const list=await query;
  expect(list.status()).toBe(n<0?403:200);
  if(n>=0)expect((await list.json()).totalCount).toBe(n);
  if(n<0)await expect(p.getByRole('alert')).toBeVisible();
  await expect(p.locator('tbody tr')).toHaveCount(Math.max(0,n));
  if(role==='global')paths=await p.locator('tbody a').evaluateAll(links=>links.map(link=>link.pathname));
  expect(paths.length).toBe(2);
  for(const i of [0,1]){
    step=role+' detail '+i;
    const res=p.waitForResponse(r=>r.url().endsWith('/api/v1'+paths[i]));
    await p.evaluate(path=>{history.pushState(null,'',path);window.dispatchEvent(new PopStateEvent('popstate'))},paths[i]);
    const status=[a,b][i];expect((await res).status()).toBe(status);
    if(status===200)await expect(p.locator('dd').first()).toHaveText(i?'DEMO-B':'DEMO-A');
    else{await expect(p.locator('.detail [role=alert]')).toBeVisible();await expect(p.locator('dd')).toHaveCount(0);}
  }
  console.log(role,n,a,b);await p.close();
 }
}catch{console.error('Failed',step);process.exitCode=1}
finally{if(browser)await browser.close();if(app.exitCode===null)app.stdin.end('\r\n');}
})();
'@ | node -
$result=$LASTEXITCODE
Get-Date -Format o
exit $result
```

### 8. Quan sát cổng sau khi dừng

```powershell
Get-Date -Format o; $ports=[Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners() | Where-Object {$_.Port -in 5080,45271}; if($ports){$ports;exit 1}; 'Ports free'
```

### 9. Xác minh có thể mở lại hai cổng

```powershell
Get-Date -Format o; foreach($port in 5080,45271){$p=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,$port); try{$p.ExclusiveAddressUse=$true; $p.Start(); "Free $port"}finally{$p.Stop()}}
```


## Lượt 2 · BUG-002 · ELMS-006A và ELMS-010A

**QA kiểm tra lại đạt (PASS)** ngày 28/12/2026, UTC+07, cùng môi trường lượt 1. Đọc [matrix.spec.ts](../../src/web/e2e/matrix.spec.ts) và hồ sơ M1 lúc 15:23:51. Sau G4 sửa lỗi, chỉ chạy lại phần giao diện có bổ sung ca kiểm thử.

- 15:23:55–15:24:38, exit 0. Build 0 cảnh báo, 0 lỗi. npm.cmd run e2e hoàn tất mã 0 trên 127.0.0.1:45271.
- 15:24:45–15:24:46, exit 0. Playwright báo status passed, failedTests rỗng và danh mục 16 ca trong 2 tệp. Bộ gồm 8 ca cũ và 8 ca mới.
- AC-M1-03, 09, 10. Đối chiếu trực tiếp danh sách và hai ID của A/B cho người chưa xác thực, global, a, ab, empty, assigned và customer. Kết quả khớp bảng lượt 1, kiểm tra cả phản hồi HTTP, nội dung trang khi từ chối và đăng xuất. AC-M1-07, 08. Thử sai mật khẩu, mất kết nối rồi thử lại thành công với đúng một chi nhánh A. Không thay đổi kết luận ban đầu của QC.

```powershell
Get-Date -Format o; $env:NG_CLI_ANALYTICS='false'; powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
Get-Date -Format o; $env:Path="$env:APPDATA\nvm\v22.13.0;$env:Path"; Set-Location src/web; Get-Content test-results/.last-run.json; .\node_modules\.bin\playwright.cmd test --list; $result=$LASTEXITCODE; Get-Date -Format o; exit $result
```
