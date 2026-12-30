using Elms.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Elms.Infrastructure;

public sealed class Account : IdentityUser
{
    public bool Working { get; set; }
    public Guid? ManagementBranchId { get; set; }
    public Guid GrantsVersion { get; set; } = Guid.NewGuid();
}

public sealed class Role : IdentityRole
{
    // Chỉ giữ để đối chiếu dữ liệu cũ. Phạm vi lấy từ MembershipScopes theo từng lần cấp.
    public Scope Scope { get; set; }
    public string DisplayName { get; set; } = "";
}

public sealed class MembershipScope
{
    public required string UserId { get; init; }
    public required string RoleId { get; init; }
    public Scope Scope { get; set; }
}

public sealed class DelegablePermission
{
    public required string RoleId { get; init; }
    public required string PermissionKey { get; init; }
}

public sealed class Assignment
{
    public required string UserId { get; init; }
    public required string RoleId { get; init; }
    public Guid BranchId { get; init; }
}

public sealed class ElmsDb(DbContextOptions<ElmsDb> options) : IdentityDbContext<Account, Role, string>(options)
{
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<MembershipScope> MembershipScopes => Set<MembershipScope>();
    public DbSet<DelegablePermission> DelegablePermissions => Set<DelegablePermission>();
    public DbSet<AuditEntry> AuditLogs => Set<AuditEntry>();

    // Người thao tác thật của lệnh quản trị.
    public string? Actor { get; set; }

    private static readonly Type[] Tracked = [typeof(Branch), typeof(Session), typeof(Account), typeof(Role), typeof(Assignment),
        typeof(MembershipScope), typeof(DelegablePermission)];

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditEntry && entry.State is EntityState.Deleted or EntityState.Modified)
                throw new InvalidOperationException("Nhật ký chỉ được ghi thêm.");
            if (!Tracked.Contains(entry.Metadata.ClrType) || entry.State is not (EntityState.Added or EntityState.Modified))
                continue;
            string actor = Actor ?? entry.Entity switch
            {
                Session session => session.UserId,
                Account when entry.State == EntityState.Modified => "identity",
                _ => "system"
            };
            if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedBy").CurrentValue = actor;
                entry.Property("CreatedAtUtc").CurrentValue = now;
            }
            entry.Property("UpdatedBy").CurrentValue = actor;
            entry.Property("UpdatedAtUtc").CurrentValue = now;
            entry.Property("Version").CurrentValue = Guid.NewGuid();
        }
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        foreach (var type in Tracked)
        {
            var entity = model.Entity(type);
            entity.Property<string>("CreatedBy").IsRequired();
            entity.Property<string>("UpdatedBy").IsRequired();
            entity.Property<DateTime>("CreatedAtUtc");
            entity.Property<DateTime>("UpdatedAtUtc");
            entity.Property<Guid>("Version").IsConcurrencyToken();
        }
        model.Entity<Branch>(b =>
        {
            b.HasIndex(x => x.Code).IsUnique();
            b.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Code", "length(Code)>0 AND Code=upper(trim(Code))");
                t.HasCheckConstraint("CK_Name", "length(trim(Name))>0");
            });
        });
        model.Entity<IdentityRoleClaim<string>>().HasIndex(x => new { x.RoleId, x.ClaimType, x.ClaimValue }).IsUnique();
        model.Entity<Assignment>(a =>
        {
            a.HasKey(x => new { x.UserId, x.RoleId, x.BranchId });
            a.HasOne<IdentityUserRole<string>>().WithMany().HasForeignKey(x => new { x.UserId, x.RoleId });
            a.HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId);
        });
        model.Entity<MembershipScope>(m =>
        {
            m.HasKey(x => new { x.UserId, x.RoleId });
            m.HasOne<IdentityUserRole<string>>().WithOne().HasForeignKey<MembershipScope>(x => new { x.UserId, x.RoleId });
            m.ToTable(t => t.HasCheckConstraint("CK_Scope", "Scope IN (1,2,3,4)"));
        });
        model.Entity<DelegablePermission>(d =>
        {
            d.HasKey(x => new { x.RoleId, x.PermissionKey });
            d.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId);
        });
        model.Entity<Account>(u =>
        {
            u.HasOne<Branch>().WithMany().HasForeignKey(x => x.ManagementBranchId).OnDelete(DeleteBehavior.Restrict);
            // UserStore.UpdateAsync ghi lại mọi cột. Không để lượt đăng nhập sai đang chạy khôi phục giá trị cũ.
            u.Property(x => x.GrantsVersion).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
        });
        model.Entity<Session>().HasOne<Account>().WithMany().HasForeignKey(x => x.UserId);
        model.Entity<AuditEntry>(e =>
        {
            e.HasIndex(x => x.TraceId);
            e.HasIndex(x => new { x.BranchId, x.OccurredAtUtc, x.Id });
            e.HasIndex(x => new { x.UserId, x.OccurredAtUtc });
            e.HasIndex(x => new { x.Action, x.OccurredAtUtc });
        });
    }
}
