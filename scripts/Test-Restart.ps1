#requires -Version 5.1
# Kiểm tra độ bền SQLite trên bản Debug. Mỗi lần chạy tạo thư mục tạm riêng.
param([string] $Python)
$ErrorActionPreference = 'Stop'
if (!$Python) {
    $marker = "$HOME/.cache/codex-runtimes/codex-primary-runtime/selected-framework"
    if (Test-Path $marker) {
        $Python = Join-Path (Get-Content $marker -First 1) 'dependencies/python/python.exe'
    } else {
        $Python = (Get-Command python.exe).Source
    }
}
$build = Join-Path $PSScriptRoot '../src/server/ELMS.Api/bin/Debug/net10.0'
if (!(Test-Path "$build/ELMS.Api.dll")) { throw 'Cần build ELMS.Api Debug trước khi thử.' }
# Dùng thư viện chuẩn Python 3 để truy vấn SQLite chỉ đọc, không cần cài thêm gói.
@'
from contextlib import closing, contextmanager
from pathlib import Path
from http.client import HTTPConnection
import base64, hashlib, json, os, secrets, shutil, socket, sqlite3, subprocess, sys, tempfile, time

def check(condition, label):
    if not condition:
        raise RuntimeError(label)

@contextmanager
def server():
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        port = sock.getsockname()[1]
    check(port not in (4200, 5080), "port")
    child = subprocess.Popen(
        ["dotnet", "ELMS.Api.dll", "--urls", f"http://127.0.0.1:{port}"],
        cwd=app, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL,
        stderr=subprocess.DEVNULL, creationflags=subprocess.CREATE_NO_WINDOW)
    try:
        deadline = time.monotonic() + 60
        while time.monotonic() < deadline:
            check(child.poll() is None, "API exited before readiness")
            try:
                with socket.create_connection(("127.0.0.1", port), timeout=1):
                    break
            except OSError:
                time.sleep(.2)
        else:
            raise RuntimeError("API timeout")
        print("Loopback", port)
        yield port
    finally:
        if child.poll() is None:
            child.terminate()
        child.wait(timeout=15)

def request(route, status, token=None):
    headers = {"Content-Type": "application/json"}
    if token:
        headers["Authorization"] = "Bearer " + token
    body = None
    if route == "auth/login":
        body = json.dumps({"userName": "demo.global", "password": env["ELMS_DEMO_PASSWORD"]})
    with closing(HTTPConnection("127.0.0.1", port, timeout=15)) as conn:
        conn.request("GET" if route == "branches" else "POST", "/api/v1/" + route, body, headers)
        response = conn.getresponse()
        check(response.status == status, f"{route} unexpected HTTP {response.status}")
        return json.loads(response.read()) if status == 200 else None

def branches(token):
    page = request("branches", 200, token)
    items = page["items"]
    ids = {row["code"]:row["id"] for row in items}
    check(page["totalCount"] == len(items) == 2 and set(ids) == {"DEMO-A","DEMO-B"}
          and all(ids.values()) and len(set(ids.values())) == 2, "branch count or code")
    return ids

def audit():
    with closing(sqlite3.connect(db.as_uri()+"?mode=ro", uri=True)) as con:
        check(con.execute("SELECT COUNT(*) FROM Branches").fetchone()[0] == 2, "DB branch count")
        return con.execute("SELECT Id,Action,Status,TraceId,OccurredAtUtc,UserId FROM AuditLogs ORDER BY Id").fetchall()

with tempfile.TemporaryDirectory(prefix="elms-restart-") as folder:
    app = Path(folder) / "app"
    shutil.copytree(sys.argv[1], app)
    db = Path(folder) / "test.db"
    env = dict(os.environ, DOTNET_ENVIRONMENT="Development", ASPNETCORE_ENVIRONMENT="Development",
               ELMS_DB_PATH=str(db), ELMS_SEED_DEMO="true",
               ELMS_JWT_KEY=base64.b64encode(secrets.token_bytes(48)).decode(),
               ELMS_DEMO_PASSWORD=secrets.token_urlsafe(32)+"Aa1!")
    print("Python", sys.version.split()[0], "SQLite", sqlite3.sqlite_version)
    print("ELMS.Api.dll SHA256", hashlib.sha256((app/"ELMS.Api.dll").read_bytes()).hexdigest())
    with server() as port:
        old = request("auth/login", 200)["accessToken"]
        before = branches(old)
        active = request("auth/login", 200)["accessToken"]
        check(old and active and old != active, "distinct sessions")
        request("auth/logout", 204, old)
        initial = audit()
        check([r[1:3] for r in initial] == [("Login",200), ("Login",200), ("Logout",204)]
              and all(all(r[3:]) for r in initial), "initial audit")
        print("First run: Login 200 x2, branches 200 (2), Logout 204, audit 3")
    with server() as port:
        check(audit() == initial, "audit changed on restart")
        request("branches", 401, old)
        check(branches(active) == before, "active session or branch IDs")
        fresh = request("auth/login", 200)["accessToken"]
        check(branches(fresh) == before, "branch IDs after login")
        print("Restart: revoked 401, active 200, fresh login 200, DEMO-A/B IDs unchanged")
    final = audit()
    check(final[:3] == initial and [r[1:3] for r in final[3:]] == [("AccessDenied",401), ("Login",200)], "final audit")
    print("PASS: persisted 3 audit rows, added AccessDenied 401 and Login 200, DB branches 2")
'@ | & $Python -I -B - $build
if ($LASTEXITCODE) { throw "Kiểm tra khởi động lại thất bại (mã $LASTEXITCODE)." }
