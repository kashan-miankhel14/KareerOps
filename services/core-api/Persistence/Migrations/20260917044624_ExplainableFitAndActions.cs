using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1861 // EF Core generated migration uses array arguments for composite indexes.

namespace KareerOps.CoreApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExplainableFitAndActions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "workflow");

            migrationBuilder.EnsureSchema(
                name: "matching");

            migrationBuilder.CreateTable(
                name: "action_items",
                schema: "workflow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RelatedEntityType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    RelatedEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DueAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DeduplicationKey = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_action_items", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "fit_assessments",
                schema: "matching",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OpportunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EligibilityStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Confidence = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TechnicalFitScore = table.Column<int>(type: "int", nullable: false),
                    OverallFitScore = table.Column<int>(type: "int", nullable: false),
                    ScoringVersion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    InputSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fit_assessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_fit_assessments_opportunities_OpportunityId",
                        column: x => x.OpportunityId,
                        principalSchema: "opportunity",
                        principalTable: "opportunities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fit_explanations",
                schema: "matching",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Detail = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ClaimId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fit_explanations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_fit_explanations_fit_assessments_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "matching",
                        principalTable: "fit_assessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_action_items_TenantId_OwnerUserId_DeduplicationKey",
                schema: "workflow",
                table: "action_items",
                columns: new[] { "TenantId", "OwnerUserId", "DeduplicationKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_action_items_TenantId_OwnerUserId_Status_CreatedAt",
                schema: "workflow",
                table: "action_items",
                columns: new[] { "TenantId", "OwnerUserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_fit_assessments_OpportunityId",
                schema: "matching",
                table: "fit_assessments",
                column: "OpportunityId");

            migrationBuilder.CreateIndex(
                name: "IX_fit_assessments_TenantId_OwnerUserId_OpportunityId_CreatedAt",
                schema: "matching",
                table: "fit_assessments",
                columns: new[] { "TenantId", "OwnerUserId", "OpportunityId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_fit_explanations_AssessmentId",
                schema: "matching",
                table: "fit_explanations",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_fit_explanations_TenantId_AssessmentId_CreatedAt",
                schema: "matching",
                table: "fit_explanations",
                columns: new[] { "TenantId", "AssessmentId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "action_items",
                schema: "workflow");

            migrationBuilder.DropTable(
                name: "fit_explanations",
                schema: "matching");

            migrationBuilder.DropTable(
                name: "fit_assessments",
                schema: "matching");
        }
    }
}
#pragma warning restore CA1861
