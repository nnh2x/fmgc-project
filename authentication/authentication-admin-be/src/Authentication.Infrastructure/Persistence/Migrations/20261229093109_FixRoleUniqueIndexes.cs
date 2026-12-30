using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authentication.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixRoleUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_roles_TenantId_NormalizedName",
                schema: "authentication",
                table: "roles");

            migrationBuilder.CreateIndex(
                name: "IX_roles_NormalizedName",
                schema: "authentication",
                table: "roles",
                column: "NormalizedName",
                unique: true,
                filter: "\"TenantId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_roles_TenantId_NormalizedName",
                schema: "authentication",
                table: "roles",
                columns: new[] { "TenantId", "NormalizedName" },
                unique: true,
                filter: "\"TenantId\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_roles_NormalizedName",
                schema: "authentication",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "IX_roles_TenantId_NormalizedName",
                schema: "authentication",
                table: "roles");

            migrationBuilder.CreateIndex(
                name: "IX_roles_TenantId_NormalizedName",
                schema: "authentication",
                table: "roles",
                columns: new[] { "TenantId", "NormalizedName" },
                unique: true);
        }
    }
}
