using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriTrade.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Milestone41DocumentVersionEvidence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_verification_evidence_ApplicationId_Status",
                schema: "verification",
                table: "verification_evidence");

            migrationBuilder.DropIndex(
                name: "IX_document_scan_results_DocumentId_ScannedAtUtc",
                schema: "documents",
                table: "document_scan_results");

            migrationBuilder.AddColumn<Guid>(
                name: "DocumentVersionId",
                schema: "verification",
                table: "verification_evidence",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DocumentVersionId",
                schema: "documents",
                table: "document_scan_results",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_verification_evidence_ApplicationId_DocumentVersionId_Status",
                schema: "verification",
                table: "verification_evidence",
                columns: new[] { "ApplicationId", "DocumentVersionId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_document_scan_results_DocumentId_DocumentVersionId_ScannedA~",
                schema: "documents",
                table: "document_scan_results",
                columns: new[] { "DocumentId", "DocumentVersionId", "ScannedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_verification_evidence_ApplicationId_DocumentVersionId_Status",
                schema: "verification",
                table: "verification_evidence");

            migrationBuilder.DropIndex(
                name: "IX_document_scan_results_DocumentId_DocumentVersionId_ScannedA~",
                schema: "documents",
                table: "document_scan_results");

            migrationBuilder.DropColumn(
                name: "DocumentVersionId",
                schema: "verification",
                table: "verification_evidence");

            migrationBuilder.DropColumn(
                name: "DocumentVersionId",
                schema: "documents",
                table: "document_scan_results");

            migrationBuilder.CreateIndex(
                name: "IX_verification_evidence_ApplicationId_Status",
                schema: "verification",
                table: "verification_evidence",
                columns: new[] { "ApplicationId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_document_scan_results_DocumentId_ScannedAtUtc",
                schema: "documents",
                table: "document_scan_results",
                columns: new[] { "DocumentId", "ScannedAtUtc" });
        }
    }
}
