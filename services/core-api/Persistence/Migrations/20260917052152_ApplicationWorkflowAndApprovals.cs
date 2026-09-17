using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1861 // EF Core generated migration uses array arguments for composite indexes.

namespace KareerOps.CoreApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ApplicationWorkflowAndApprovals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "application");

            migrationBuilder.CreateTable(
                name: "applications",
                schema: "application",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OpportunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResumeVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    AppliedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_applications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_applications_opportunities_OpportunityId",
                        column: x => x.OpportunityId,
                        principalSchema: "opportunity",
                        principalTable: "opportunities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_applications_resume_versions_ResumeVersionId",
                        column: x => x.ResumeVersionId,
                        principalSchema: "resume",
                        principalTable: "resume_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "application_state_history",
                schema: "application",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovalRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_application_state_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_application_state_history_applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalSchema: "application",
                        principalTable: "applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "approval_requests",
                schema: "application",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TargetFingerprint = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RequestedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false),
                    DecidedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_approval_requests_applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalSchema: "application",
                        principalTable: "applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "approval_decisions",
                schema: "application",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovalRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    NewStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_decisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_approval_decisions_approval_requests_ApprovalRequestId",
                        column: x => x.ApprovalRequestId,
                        principalSchema: "application",
                        principalTable: "approval_requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_application_state_history_ApplicationId",
                schema: "application",
                table: "application_state_history",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_application_state_history_TenantId_ApplicationId_OccurredAt",
                schema: "application",
                table: "application_state_history",
                columns: new[] { "TenantId", "ApplicationId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_applications_OpportunityId",
                schema: "application",
                table: "applications",
                column: "OpportunityId");

            migrationBuilder.CreateIndex(
                name: "IX_applications_ResumeVersionId",
                schema: "application",
                table: "applications",
                column: "ResumeVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_applications_TenantId_OwnerUserId_OpportunityId_Status",
                schema: "application",
                table: "applications",
                columns: new[] { "TenantId", "OwnerUserId", "OpportunityId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_applications_TenantId_OwnerUserId_UpdatedAt",
                schema: "application",
                table: "applications",
                columns: new[] { "TenantId", "OwnerUserId", "UpdatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_approval_decisions_ApprovalRequestId_OccurredAt",
                schema: "application",
                table: "approval_decisions",
                columns: new[] { "ApprovalRequestId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_approval_requests_ApplicationId",
                schema: "application",
                table: "approval_requests",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_approval_requests_TenantId_OwnerUserId_Status_ExpiresAt",
                schema: "application",
                table: "approval_requests",
                columns: new[] { "TenantId", "OwnerUserId", "Status", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "application_state_history",
                schema: "application");

            migrationBuilder.DropTable(
                name: "approval_decisions",
                schema: "application");

            migrationBuilder.DropTable(
                name: "approval_requests",
                schema: "application");

            migrationBuilder.DropTable(
                name: "applications",
                schema: "application");
        }
    }
}
#pragma warning restore CA1861
