#requires -Version 5.1
<#
.SYNOPSIS
    Chạy ELMS trên máy phát triển Windows. Dừng bằng Enter hoặc Ctrl+C.
.EXAMPLE
    powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1
.EXAMPLE
    powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Admin
.EXAMPLE
    powershell.exe -NoProfile -File .\scripts\Start-Demo.ps1 -Test
.DESCRIPTION
    Nhập mật khẩu thử riêng hoặc đặt ELMS_DEMO_PASSWORD cho phiên hiện tại.
    Identity yêu cầu ít nhất 6 ký tự, gồm A-Z, a-z, 0-9 và ký tự ngoài ba nhóm.
    Khuyến nghị dùng từ 12 ký tự. API đăng nhập nhận tối đa 1024 ký tự.
    Mỗi lượt giữ lại một DB riêng trong LocalAppData. Không dùng dữ liệu thật.
    -Test tự sinh mật khẩu, chạy Playwright, dừng cả hai dịch vụ khi kết thúc.
    -Admin tạo thêm hai tài khoản quản trị thử demo.admin (toàn hệ thống) và demo.admin.a (chi nhánh DEMO-A),
    dùng chung mật khẩu demo. -Test luôn bật sẵn hai tài khoản này.
    -Restore cài lại đúng gói web từ tệp khóa nếu cần sửa node_modules.
#>
[CmdletBinding()]
param([switch]$Test, [switch]$Restore, [switch]$Admin)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$web = Join-Path $root 'src\web'
$nodeDir = Join-Path $env:APPDATA 'nvm\v22.13.0'
$uiPort = 45271
$uiUrl = "http://127.0.0.1:$uiPort"
$oldPath = $env:Path
$originalPassword = $env:ELMS_DEMO_PASSWORD
$originalKey = $env:ELMS_JWT_KEY
$api = $ui = $e2e = $null

function Assert-DemoPassword([string]$Value) {
    # Giữ đồng bộ với PasswordOptions mặc định và giới hạn đầu vào của Credentials.
    if ($Value.Length -gt 1024) { throw 'API đăng nhập nhận tối đa 1024 ký tự cho mật khẩu.' }
    if ($Value.Length -lt 6 -or ![regex]::IsMatch($Value, '[A-Z]') -or
        ![regex]::IsMatch($Value, '[a-z]') -or ![regex]::IsMatch($Value, '[0-9]') -or
        ![regex]::IsMatch($Value, '[^a-zA-Z0-9]')) {
        throw 'Mật khẩu demo cần ít nhất 6 ký tự, gồm chữ hoa A-Z, chữ thường a-z, số 0-9 và một ký tự ngoài ba nhóm. Khuyến nghị dùng từ 12 ký tự.'
    }
}

function New-DemoRandomValue {
    $bytes = New-Object byte[] 48
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $rng.GetBytes($bytes)
        return [Convert]::ToBase64String($bytes)
    } finally {
        $rng.Dispose()
        [Array]::Clear($bytes, 0, $bytes.Length)
    }
}

function Start-DemoChild($Directory, $Executable, $Arguments, $Settings) {
    $info = New-Object System.Diagnostics.ProcessStartInfo
    $info.WorkingDirectory = $Directory
    $info.FileName = $Executable
    $info.Arguments = $Arguments
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.WindowStyle = 'Hidden'
    foreach ($name in $Settings.Keys) {
        $info.EnvironmentVariables[$name] = $Settings[$name]
    }
    $child = [System.Diagnostics.Process]::Start($info)
    foreach ($name in $Settings.Keys) { $info.EnvironmentVariables.Remove($name) }
    return $child
}

function Stop-DemoChild($Child) {
    if ($null -eq $Child) { return }
    # Giữ đối tượng tiến trình gốc. Tuyệt đối không dừng theo tên hoặc cổng.
    if (!$Child.HasExited) {
        & "$env:SystemRoot\System32\taskkill.exe" /PID $Child.Id /T /F | Out-Null
        if (!$Child.WaitForExit(5000)) {
            Write-Warning "Chưa dừng được tiến trình demo PID $($Child.Id)."
        }
    }
    $Child.Dispose()
}

function Assert-DemoPortFree([int]$Port) {
    $probe = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $Port)
    try {
        $probe.ExclusiveAddressUse = $true
        $probe.Start()
    } catch [Net.Sockets.SocketException] {
        throw "Không thể mở 127.0.0.1:$Port. Cổng bận hoặc bị hệ điều hành chặn."
    } finally {
        $probe.Stop()
    }
}

function Wait-DemoHttp($Child, $Url, $ExpectedStatus, [switch]$CheckHome) {
    $deadline = [DateTime]::UtcNow.AddMinutes(2)
    do {
        if ($Child.HasExited) { throw "Dịch vụ $Url đã dừng (mã $($Child.ExitCode))." }
        $request = [Net.HttpWebRequest]::Create($Url)
        $request.Proxy = $null
        $request.AllowAutoRedirect = $false
        $request.Timeout = 2000
        $request.ReadWriteTimeout = 5000
        $request.AutomaticDecompression = [Net.DecompressionMethods]'GZip, Deflate'
        $response = $null
        try { $response = $request.GetResponse() }
        catch [Net.WebException] { $response = $_.Exception.Response }
        try {
            if ($response -and [int]$response.StatusCode -eq $ExpectedStatus) {
                if ($CheckHome) {
                    $reader = [IO.StreamReader]::new($response.GetResponseStream())
                    try { $html = $reader.ReadToEnd() } finally { $reader.Dispose() }
                    if ($html -notmatch '<title>\s*ELMS\b[^<]*</title>' -or $html -notmatch '<elms-root\b') {
                        throw "Trang chủ $Url không đúng ứng dụng ELMS. Dừng trước khi đăng nhập."
                    }
                }
                return
            }
        } finally {
            if ($response) { $response.Close() }
        }
        Start-Sleep -Milliseconds 500
    } while ([DateTime]::UtcNow -lt $deadline)
    throw "Quá thời gian chờ $Url (cần HTTP $ExpectedStatus)."
}

Push-Location $root
try {
    $env:ELMS_DEMO_PASSWORD = $null
    $env:ELMS_JWT_KEY = $null
    if ($Test) {
        $password = (New-DemoRandomValue) + 'aA1!'
    } elseif ($null -ne $originalPassword) {
        $password = $originalPassword
    } else {
        $secret = Read-Host 'Mật khẩu demo (tối thiểu 6 ký tự, gồm A-Z, a-z, 0-9 và ký tự ngoài ba nhóm. Khuyến nghị từ 12 ký tự)' -AsSecureString
        try { $password = [Net.NetworkCredential]::new('', $secret).Password }
        finally { $secret.Dispose() }
    }
    Assert-DemoPassword $password
    $env:Path = "$nodeDir;$oldPath"
    if (!(Test-Path "$nodeDir\node.exe") -or !(Test-Path "$nodeDir\npm.cmd") -or
        (& "$nodeDir\node.exe" --version) -ne 'v22.13.0') {
        throw "Cần Node 22.13.0 và npm tại $nodeDir."
    }
    Assert-DemoPortFree 5080
    Assert-DemoPortFree $uiPort
    $solution = 'src/server/ELMS.slnx'
    & dotnet restore $solution --locked-mode
    if ($LASTEXITCODE) { throw "Không khôi phục được gói .NET (mã $LASTEXITCODE)." }
    & dotnet build $solution --no-restore
    if ($LASTEXITCODE) { throw "Build .NET thất bại (mã $LASTEXITCODE)." }
    Push-Location $web
    try {
        $lock = Get-Item 'package-lock.json'
        $installed = Get-Item 'node_modules/.package-lock.json' -ErrorAction SilentlyContinue
        if ($Restore -or !$installed -or $lock.LastWriteTimeUtc -gt $installed.LastWriteTimeUtc -or
            !(Test-Path 'node_modules/.bin/ng.cmd') -or !(Test-Path 'node_modules/.bin/playwright.cmd')) {
            & "$nodeDir\npm.cmd" --prefix $web ci --no-audit --no-fund
            if ($LASTEXITCODE) { throw "npm ci thất bại (mã $LASTEXITCODE)." }
        }
    } finally { Pop-Location }

    $data = Join-Path $env:LOCALAPPDATA ('ELMS\Demo\' + [guid]::NewGuid().ToString('N'))
    [void][IO.Directory]::CreateDirectory($data)
    Write-Host "Thư mục dữ liệu thử riêng: $data"
    Assert-DemoPortFree 5080
    $api = Start-DemoChild $root (Get-Command dotnet.exe).Source 'run --project src/server/ELMS.Api --no-build --no-launch-profile --urls http://127.0.0.1:5080' @{
        DOTNET_ENVIRONMENT = 'Development'
        ASPNETCORE_ENVIRONMENT = 'Development'
        ELMS_SEED_DEMO = 'true'
        ELMS_SEED_ADMIN_DEMO = $(if ($Admin -or $Test) { 'true' } else { 'false' })
        ELMS_DB_PATH = (Join-Path $data 'demo.db')
        ELMS_JWT_KEY = (New-DemoRandomValue)
        ELMS_DEMO_PASSWORD = $password
    }
    Wait-DemoHttp $api 'http://127.0.0.1:5080/api/v1/branches' 401
    Assert-DemoPortFree $uiPort
    $cli = (Get-Item "$web\node_modules\@angular\cli\bin\ng.js").FullName
    $ui = Start-DemoChild $web "$nodeDir\node.exe" ('"{0}" serve elms --host 127.0.0.1 --port {1}' -f $cli, $uiPort) @{}
    Wait-DemoHttp $ui "$uiUrl/" 200 -CheckHome
    Wait-DemoHttp $ui "$uiUrl/api/v1/branches" 401
    if ($Test) {
        Write-Host 'Đang chạy npm.cmd run e2e...'
        $e2e = Start-DemoChild $web $env:ComSpec ('/d /s /c ""{0}\npm.cmd" --prefix "{1}" run e2e"' -f $nodeDir, $web) @{
            ELMS_DEMO_PASSWORD = $password
            ELMS_BASE_URL = $uiUrl
        }
        while (!$e2e.WaitForExit(500)) {
            if ($api.HasExited -or $ui.HasExited) { throw 'Dịch vụ dừng khi đang kiểm thử.' }
        }
        if ($e2e.ExitCode) { throw "npm.cmd run e2e thất bại (mã $($e2e.ExitCode))." }
        Write-Host 'npm.cmd run e2e hoàn tất (mã 0).'
    } else {
        $password = $null
        Write-Host "Mở $uiUrl/ và đăng nhập bằng demo.global hoặc demo.a."
        if ($Admin) { Write-Host 'Tài khoản quản trị thử: demo.admin (toàn hệ thống), demo.admin.a (chi nhánh DEMO-A).' }
        [void](Read-Host 'Nhấn Enter để dừng API và giao diện')
    }
} finally {
    $password = $null
    try {
        Stop-DemoChild $e2e
        Stop-DemoChild $ui
        Stop-DemoChild $api
    } finally {
        $env:ELMS_DEMO_PASSWORD = $originalPassword
        $env:ELMS_JWT_KEY = $originalKey
        $env:Path = $oldPath
        Pop-Location
    }
}
