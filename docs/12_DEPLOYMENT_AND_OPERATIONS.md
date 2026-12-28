# 12. DEPLOYMENT & OPERATIONS

## 1. Environments
- Development: local developer machine.
- Test: môi trường kiểm thử.
- Production: máy chủ doanh nghiệp.

## 2. Configuration
Dùng `appsettings.json` cho cấu hình không nhạy cảm; environment variables/secret store cho secret.
Ví dụ:
```text
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__Default=Data Source=/var/lib/elms/elms.db;Cache=Shared
Storage__RootPath=/var/lib/elms/files
Jwt__Issuer=...
Jwt__Audience=...
Jwt__SigningKey=...
```
Không commit signing key hoặc password.

## 3. SQLite deployment
- Một API instance ghi vào một DB file trên local persistent disk.
- Không dùng SMB/NFS/network share cho SQLite production multi-writer.
- File DB và attachments phải được backup cùng lịch.
- Quyền filesystem chỉ cấp cho service account.
- Có dung lượng trống dự phòng.
- Nếu cần HA active-active hoặc nhiều API instances ghi đồng thời: chuyển sang PostgreSQL/SQL Server.

## 4. Windows/IIS
- Cài .NET 10 Hosting Bundle tương ứng.
- Publish:
```bash
dotnet publish backend/src/ELMS.Api -c Release -o ./publish
```
- Cấu hình IIS App Pool phù hợp, quyền ghi thư mục DB/storage cho identity của App Pool.
- Đặt DB/storage ngoài thư mục publish/wwwroot.
- HTTPS binding và backup theo lịch.
- Bật stdout logging tạm thời khi troubleshooting, tắt sau khi xử lý.

## 5. Docker (optional)
Container hóa API; mount persistent volume cho DB và files. Không đặt SQLite trong ephemeral container layer.
Không scale replicas cùng ghi một file SQLite.

## 6. Backup / restore
- Backup định kỳ theo RPO/RTO được doanh nghiệp phê duyệt.
- Kiểm thử restore định kỳ.
- Lưu bản backup tách biệt máy chủ.
- Backup DB và file đính kèm phải có tính nhất quán.
- Ghi nhận thời điểm backup, checksum, người/tiến trình thực hiện.

## 7. Observability
- Structured logs.
- Correlation ID/Trace ID.
- Health endpoints: liveness/readiness.
- Theo dõi DB busy/locked, lỗi sync, dung lượng, API latency, job failures.
- Không log token, mật khẩu, dữ liệu định danh nhạy cảm.
