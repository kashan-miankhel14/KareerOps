using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1861 // EF Core generated migration uses array arguments for composite indexes.

namespace KareerOps.CoreApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CandidateProfileVersionSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "candidate_profile_versions",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Headline = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_candidate_profile_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_candidate_profile_versions_candidate_profiles_ProfileId",
                        column: x => x.ProfileId,
                        principalSchema: "profile",
                        principalTable: "candidate_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_candidate_profile_versions_ProfileId_VersionNumber",
                schema: "profile",
                table: "candidate_profile_versions",
                columns: new[] { "ProfileId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_candidate_profile_versions_TenantId_ProfileId_CreatedAt",
                schema: "profile",
                table: "candidate_profile_versions",
                columns: new[] { "TenantId", "ProfileId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "candidate_profile_versions",
                schema: "profile");
        }
    }
}
#pragma warning restore CA1861
