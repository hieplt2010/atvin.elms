using Elms.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Elms.Infrastructure;

public sealed class Account : IdentityUser
{
    public bool Working { get; set; }
}

public sealed class Role : IdentityRole
{
    public Scope Scope { get; set; }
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
    public DbSet<AuditEntry> AuditLogs => Set<AuditEntry>();

    private static readonly Type[] Tracked = [typeof(Branch), typeof(Session), typeof(Account), typeof(Role), typeof(Assignment)];

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditEntry && entry.State is EntityState.Deleted or EntityState.Modified)
                throw new InvalidOperationException("Nhật ký chỉ được ghi thêm.");
            if (!Tracked.Contains(entry.Metadata.ClrType) || entry.State is not (EntityState.Added or EntityState.Modified))
                continue;
            string actor = entry.Entity switch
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
        model.Entity<Session>().HasOne<Account>().WithMany().HasForeignKey(x => x.UserId);
        model.Entity<AuditEntry>().HasIndex(x => x.TraceId);
    }
}
