using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authentication.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnterpriseAuthorization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountType",
                schema: "authentication",
                table: "users",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                schema: "authentication",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "authentication",
                table: "roles",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "authentication",
                table: "permissions",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "approval_delegations",
                schema: "authentication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromMembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToMembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    PermissionCode = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    EffectiveFromUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveToUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_delegations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_approval_delegations_tenant_memberships_FromMembershipId",
                        column: x => x.FromMembershipId,
                        principalSchema: "authentication",
                        principalTable: "tenant_memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_approval_delegations_tenant_memberships_ToMembershipId",
                        column: x => x.ToMembershipId,
                        principalSchema: "authentication",
                        principalTable: "tenant_memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_approval_delegations_tenants_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "authentication",
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "organizations",
                schema: "authentication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organizations_organizations_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "authentication",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_organizations_tenants_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "authentication",
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "permission_overrides",
                schema: "authentication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Effect = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EffectiveFromUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveToUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    GrantedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permission_overrides", x => x.Id);
                    table.ForeignKey(
                        name: "FK_permission_overrides_permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "authentication",
                        principalTable: "permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_permission_overrides_tenant_memberships_MembershipId",
                        column: x => x.MembershipId,
                        principalSchema: "authentication",
                        principalTable: "tenant_memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_data_scopes",
                schema: "authentication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScopeType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ScopeValueId = table.Column<Guid>(type: "uuid", nullable: true),
                    ScopeValueCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Label = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EffectiveFromUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveToUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    GrantedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_data_scopes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_data_scopes_tenant_memberships_MembershipId",
                        column: x => x.MembershipId,
                        principalSchema: "authentication",
                        principalTable: "tenant_memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_groups",
                schema: "authentication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NormalizedName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_groups_tenants_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "authentication",
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_group_members",
                schema: "authentication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    MembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AddedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_group_members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_group_members_tenant_memberships_MembershipId",
                        column: x => x.MembershipId,
                        principalSchema: "authentication",
                        principalTable: "tenant_memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_group_members_user_groups_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "authentication",
                        principalTable: "user_groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_AccountType",
                schema: "authentication",
                table: "users",
                column: "AccountType");

            migrationBuilder.CreateIndex(
                name: "IX_roles_IsActive",
                schema: "authentication",
                table: "roles",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_permissions_IsActive",
                schema: "authentication",
                table: "permissions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_approval_delegations_FromMembershipId",
                schema: "authentication",
                table: "approval_delegations",
                column: "FromMembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_approval_delegations_IsActive",
                schema: "authentication",
                table: "approval_delegations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_approval_delegations_TenantId",
                schema: "authentication",
                table: "approval_delegations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_approval_delegations_ToMembershipId",
                schema: "authentication",
                table: "approval_delegations",
                column: "ToMembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_organizations_ParentId",
                schema: "authentication",
                table: "organizations",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_organizations_TenantId",
                schema: "authentication",
                table: "organizations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_organizations_TenantId_Code",
                schema: "authentication",
                table: "organizations",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permission_overrides_MembershipId",
                schema: "authentication",
                table: "permission_overrides",
                column: "MembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_permission_overrides_MembershipId_PermissionId_IsActive",
                schema: "authentication",
                table: "permission_overrides",
                columns: new[] { "MembershipId", "PermissionId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_permission_overrides_PermissionId",
                schema: "authentication",
                table: "permission_overrides",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_user_data_scopes_IsActive",
                schema: "authentication",
                table: "user_data_scopes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_user_data_scopes_MembershipId",
                schema: "authentication",
                table: "user_data_scopes",
                column: "MembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_user_data_scopes_MembershipId_ScopeType_ScopeValueId",
                schema: "authentication",
                table: "user_data_scopes",
                columns: new[] { "MembershipId", "ScopeType", "ScopeValueId" });

            migrationBuilder.CreateIndex(
                name: "IX_user_group_members_GroupId_MembershipId",
                schema: "authentication",
                table: "user_group_members",
                columns: new[] { "GroupId", "MembershipId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_group_members_MembershipId",
                schema: "authentication",
                table: "user_group_members",
                column: "MembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_user_groups_TenantId",
                schema: "authentication",
                table: "user_groups",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_user_groups_TenantId_NormalizedName",
                schema: "authentication",
                table: "user_groups",
                columns: new[] { "TenantId", "NormalizedName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_delegations",
                schema: "authentication");

            migrationBuilder.DropTable(
                name: "organizations",
                schema: "authentication");

            migrationBuilder.DropTable(
                name: "permission_overrides",
                schema: "authentication");

            migrationBuilder.DropTable(
                name: "user_data_scopes",
                schema: "authentication");

            migrationBuilder.DropTable(
                name: "user_group_members",
                schema: "authentication");

            migrationBuilder.DropTable(
                name: "user_groups",
                schema: "authentication");

            migrationBuilder.DropIndex(
                name: "IX_users_AccountType",
                schema: "authentication",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_roles_IsActive",
                schema: "authentication",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "IX_permissions_IsActive",
                schema: "authentication",
                table: "permissions");

            migrationBuilder.DropColumn(
                name: "AccountType",
                schema: "authentication",
                table: "users");

            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                schema: "authentication",
                table: "users");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "authentication",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "authentication",
                table: "permissions");
        }
    }
}
