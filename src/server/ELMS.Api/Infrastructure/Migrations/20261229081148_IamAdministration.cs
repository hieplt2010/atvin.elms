using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELMS.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IamAdministration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                table: "AuditLogs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangesJson",
                table: "AuditLogs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResourceKey",
                table: "AuditLogs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "AuditLogs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GrantsVersion",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Thay AddColumn và AddForeignKey để EF không dựng lại AspNetUsers, vốn tách giao dịch và tạm tắt khóa ngoại.
            migrationBuilder.Sql("""
                ALTER TABLE AspNetUsers ADD COLUMN ManagementBranchId TEXT NULL
                  CONSTRAINT FK_AspNetUsers_Branches_ManagementBranchId REFERENCES Branches (Id) ON DELETE RESTRICT;
                """);

            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "AspNetRoles",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DelegablePermissions",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    PermissionKey = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    Version = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DelegablePermissions", x => new { x.RoleId, x.PermissionKey });
                    table.ForeignKey(
                        name: "FK_DelegablePermissions_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MembershipScopes",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    Scope = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    Version = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipScopes", x => new { x.UserId, x.RoleId });
                    table.CheckConstraint("CK_Scope", "Scope IN (1,2,3,4)");
                    table.ForeignKey(
                        name: "FK_MembershipScopes_AspNetUserRoles_UserId_RoleId",
                        columns: x => new { x.UserId, x.RoleId },
                        principalTable: "AspNetUserRoles",
                        principalColumns: new[] { "UserId", "RoleId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action_OccurredAtUtc",
                table: "AuditLogs",
                columns: new[] { "Action", "OccurredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_BranchId_OccurredAtUtc_Id",
                table: "AuditLogs",
                columns: new[] { "BranchId", "OccurredAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId_OccurredAtUtc",
                table: "AuditLogs",
                columns: new[] { "UserId", "OccurredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ManagementBranchId",
                table: "AspNetUsers",
                column: "ManagementBranchId");

            migrationBuilder.Sql("UPDATE AspNetRoles SET DisplayName = Name WHERE Name IS NOT NULL;");
            // Lần cấp thuộc vai trò không có phạm vi thì không chép, mặc định bị từ chối.
            migrationBuilder.Sql("""
                INSERT INTO MembershipScopes (UserId, RoleId, Scope, CreatedAtUtc, CreatedBy, UpdatedAtUtc, UpdatedBy, Version)
                SELECT ur.UserId, ur.RoleId, r.Scope, strftime('%Y-%m-%d %H:%M:%f','now'), 'migration',
                    strftime('%Y-%m-%d %H:%M:%f','now'), 'migration', '00000000-0000-0000-0000-000000000000'
                FROM AspNetUserRoles ur JOIN AspNetRoles r ON r.Id = ur.RoleId
                WHERE r.Scope IN (1,2,3,4);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Branches_ManagementBranchId",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "DelegablePermissions");

            migrationBuilder.DropTable(
                name: "MembershipScopes");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_Action_OccurredAtUtc",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_BranchId_OccurredAtUtc_Id",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserId_OccurredAtUtc",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ManagementBranchId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "ChangesJson",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "ResourceKey",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "GrantsVersion",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ManagementBranchId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "AspNetRoles");
        }
    }
}
