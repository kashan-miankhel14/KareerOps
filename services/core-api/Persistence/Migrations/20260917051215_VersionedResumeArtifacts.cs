using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1861 // EF Core generated migration uses array arguments for composite indexes.

namespace KareerOps.CoreApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class VersionedResumeArtifacts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "resume");

            migrationBuilder.CreateTable(
                name: "resume_variants",
                schema: "resume",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TargetRole = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TemplateId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resume_variants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "resume_versions",
                schema: "resume",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VariantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    TemplateId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ContentJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LatexSource = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AtsPlainText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneratedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resume_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_resume_versions_candidate_profile_versions_ProfileVersionId",
                        column: x => x.ProfileVersionId,
                        principalSchema: "profile",
                        principalTable: "candidate_profile_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_resume_versions_resume_variants_VariantId",
                        column: x => x.VariantId,
                        principalSchema: "resume",
                        principalTable: "resume_variants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "resume_claim_links",
                schema: "resume",
                columns: table => new
                {
                    ResumeVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Section = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RenderedText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    EvidenceIdsJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resume_claim_links", x => new { x.ResumeVersionId, x.ClaimId });
                    table.ForeignKey(
                        name: "FK_resume_claim_links_claims_ClaimId",
                        column: x => x.ClaimId,
                        principalSchema: "profile",
                        principalTable: "claims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_resume_claim_links_resume_versions_ResumeVersionId",
                        column: x => x.ResumeVersionId,
                        principalSchema: "resume",
                        principalTable: "resume_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_resume_claim_links_ClaimId",
                schema: "resume",
                table: "resume_claim_links",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_resume_variants_TenantId_OwnerUserId_UpdatedAt",
                schema: "resume",
                table: "resume_variants",
                columns: new[] { "TenantId", "OwnerUserId", "UpdatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_resume_versions_ProfileVersionId",
                schema: "resume",
                table: "resume_versions",
                column: "ProfileVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_resume_versions_TenantId_OwnerUserId_GeneratedAt",
                schema: "resume",
                table: "resume_versions",
                columns: new[] { "TenantId", "OwnerUserId", "GeneratedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_resume_versions_VariantId_VersionNumber",
                schema: "resume",
                table: "resume_versions",
                columns: new[] { "VariantId", "VersionNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "resume_claim_links",
                schema: "resume");

            migrationBuilder.DropTable(
                name: "resume_versions",
                schema: "resume");

            migrationBuilder.DropTable(
                name: "resume_variants",
                schema: "resume");
        }
    }
}
#pragma warning restore CA1861
