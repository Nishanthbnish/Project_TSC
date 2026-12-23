using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriTrade.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Milestone4BusinessVerificationDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "documents");

            migrationBuilder.EnsureSchema(
                name: "verification");

            migrationBuilder.CreateTable(
                name: "documents",
                schema: "documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssociatedEntityType = table.Column<string>(type: "text", nullable: false),
                    AssociatedEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Category = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    MimeType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Sha256Hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    IssuingAuthority = table.Column<string>(type: "text", nullable: true),
                    RegistrationNumber = table.Column<string>(type: "text", nullable: true),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ScanStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    VerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UploadedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "trading_eligibility_evaluations",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Capability = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Eligible = table.Column<bool>(type: "boolean", nullable: false),
                    ReasonsJson = table.Column<string>(type: "text", nullable: false),
                    VerificationApplicationId = table.Column<Guid>(type: "uuid", nullable: true),
                    EvaluatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trading_eligibility_evaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_trading_eligibility_evaluations_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "verification_applications",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedReviewerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ConcurrencyVersion = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    SubmittedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DecisionAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_applications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_applications_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_verification_applications_users_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "verification_requirements",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Classification = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PublicationStatus = table.Column<string>(type: "text", nullable: false),
                    Blocking = table.Column<bool>(type: "boolean", nullable: false),
                    EffectiveFromUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EffectiveToUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    OfficialSourceReference = table.Column<string>(type: "text", nullable: true),
                    IsDemonstration = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_requirements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "document_scan_results",
                schema: "documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScannerName = table.Column<string>(type: "text", nullable: false),
                    Result = table.Column<string>(type: "text", nullable: false),
                    Details = table.Column<string>(type: "text", nullable: true),
                    ProductionScanner = table.Column<bool>(type: "boolean", nullable: false),
                    ScannedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_scan_results", x => x.Id);
                    table.ForeignKey(
                        name: "FK_document_scan_results_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "documents",
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_versions",
                schema: "documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Sha256Hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    OriginalFileName = table.Column<string>(type: "text", nullable: false),
                    MimeType = table.Column<string>(type: "text", nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    ScanStatus = table.Column<string>(type: "text", nullable: false),
                    VerificationStatus = table.Column<string>(type: "text", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReplacementReason = table.Column<string>(type: "text", nullable: true),
                    UploadedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_document_versions_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "documents",
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "verification_decisions",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Decision = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    VerificationMethod = table.Column<string>(type: "text", nullable: true),
                    OfficialSourceReference = table.Column<string>(type: "text", nullable: true),
                    DecisionAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CorrelationId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_decisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_decisions_verification_applications_Applicatio~",
                        column: x => x.ApplicationId,
                        principalSchema: "verification",
                        principalTable: "verification_applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "verification_information_requests",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    RequestedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RespondedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_information_requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_information_requests_verification_applications~",
                        column: x => x.ApplicationId,
                        principalSchema: "verification",
                        principalTable: "verification_applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "verification_state_history",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreviousStatus = table.Column<string>(type: "text", nullable: true),
                    NewStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    CorrelationId = table.Column<string>(type: "text", nullable: true),
                    OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_state_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_state_history_verification_applications_Applic~",
                        column: x => x.ApplicationId,
                        principalSchema: "verification",
                        principalTable: "verification_applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "verification_requirement_versions",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequirementId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    ApplicableCountriesJson = table.Column<string>(type: "text", nullable: false),
                    ApplicableOrganizationTypesJson = table.Column<string>(type: "text", nullable: false),
                    ApplicableBusinessRolesJson = table.Column<string>(type: "text", nullable: false),
                    ApplicabilityConditionsJson = table.Column<string>(type: "text", nullable: false),
                    RequiredEvidenceType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ReviewStatus = table.Column<string>(type: "text", nullable: false),
                    EffectiveFromUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EffectiveToUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_requirement_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_requirement_versions_verification_requirements~",
                        column: x => x.RequirementId,
                        principalSchema: "verification",
                        principalTable: "verification_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "verification_application_requirements",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequirementVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Blocking = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_application_requirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_application_requirements_verification_applicat~",
                        column: x => x.ApplicationId,
                        principalSchema: "verification",
                        principalTable: "verification_applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_verification_application_requirements_verification_requirem~",
                        column: x => x.RequirementVersionId,
                        principalSchema: "verification",
                        principalTable: "verification_requirement_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "verification_evidence",
                schema: "verification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationRequirementId = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewReason = table.Column<string>(type: "text", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verification_evidence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verification_evidence_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "documents",
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_verification_evidence_verification_application_requirements~",
                        column: x => x.ApplicationRequirementId,
                        principalSchema: "verification",
                        principalTable: "verification_application_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_verification_evidence_verification_applications_Application~",
                        column: x => x.ApplicationId,
                        principalSchema: "verification",
                        principalTable: "verification_applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_document_scan_results_DocumentId_ScannedAtUtc",
                schema: "documents",
                table: "document_scan_results",
                columns: new[] { "DocumentId", "ScannedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_document_versions_DocumentId_VersionNumber",
                schema: "documents",
                table: "document_versions",
                columns: new[] { "DocumentId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_documents_OrganizationId_Category_ExpiryDate",
                schema: "documents",
                table: "documents",
                columns: new[] { "OrganizationId", "Category", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_documents_OrganizationId_UploadedAtUtc_Id",
                schema: "documents",
                table: "documents",
                columns: new[] { "OrganizationId", "UploadedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_trading_eligibility_evaluations_OrganizationId_Capability_E~",
                schema: "verification",
                table: "trading_eligibility_evaluations",
                columns: new[] { "OrganizationId", "Capability", "EvaluatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_verification_application_requirements_ApplicationId_Require~",
                schema: "verification",
                table: "verification_application_requirements",
                columns: new[] { "ApplicationId", "RequirementVersionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_verification_application_requirements_RequirementVersionId",
                schema: "verification",
                table: "verification_application_requirements",
                column: "RequirementVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_verification_applications_AssignedReviewerUserId_Status_Sub~",
                schema: "verification",
                table: "verification_applications",
                columns: new[] { "AssignedReviewerUserId", "Status", "SubmittedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_verification_applications_OrganizationId_Status_CreatedAtUt~",
                schema: "verification",
                table: "verification_applications",
                columns: new[] { "OrganizationId", "Status", "CreatedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_verification_applications_Reference",
                schema: "verification",
                table: "verification_applications",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_verification_applications_SubmittedByUserId",
                schema: "verification",
                table: "verification_applications",
                column: "SubmittedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_verification_decisions_ApplicationId_DecisionAtUtc_Id",
                schema: "verification",
                table: "verification_decisions",
                columns: new[] { "ApplicationId", "DecisionAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_verification_evidence_ApplicationId_Status",
                schema: "verification",
                table: "verification_evidence",
                columns: new[] { "ApplicationId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_verification_evidence_ApplicationRequirementId",
                schema: "verification",
                table: "verification_evidence",
                column: "ApplicationRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_verification_evidence_DocumentId",
                schema: "verification",
                table: "verification_evidence",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_verification_information_requests_ApplicationId_Status_Requ~",
                schema: "verification",
                table: "verification_information_requests",
                columns: new[] { "ApplicationId", "Status", "RequestedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_verification_requirement_versions_RequirementId_VersionNumb~",
                schema: "verification",
                table: "verification_requirement_versions",
                columns: new[] { "RequirementId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_verification_requirements_Code",
                schema: "verification",
                table: "verification_requirements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_verification_state_history_ApplicationId_OccurredAtUtc_Id",
                schema: "verification",
                table: "verification_state_history",
                columns: new[] { "ApplicationId", "OccurredAtUtc", "Id" });

            migrationBuilder.Sql("CREATE SEQUENCE verification.verification_reference_seq AS bigint START WITH 1 INCREMENT BY 1 NO CYCLE;");
            migrationBuilder.InsertData(
                table: "verification_requirements",
                schema: "verification",
                columns: new[] { "Id", "Code", "Name", "Description", "Category", "Classification", "PublicationStatus", "Blocking", "EffectiveFromUtc", "EffectiveToUtc", "OfficialSourceReference", "IsDemonstration", "CreatedAtUtc" },
                values: new object[] { Guid.Parse("10000000-0000-4000-8000-000000000001"), "DEMO-BUSINESS-REGISTRATION", "Demonstration business registration evidence", "A clearly labelled local demonstration requirement for initial platform review testing only. It is not a government or regulatory requirement.", "BusinessRegistration", "Mandatory", "Published", true, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), null, "Local demonstration requirement - no official government source", true, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) });
            migrationBuilder.InsertData(
                table: "verification_requirement_versions",
                schema: "verification",
                columns: new[] { "Id", "RequirementId", "VersionNumber", "ApplicableCountriesJson", "ApplicableOrganizationTypesJson", "ApplicableBusinessRolesJson", "ApplicabilityConditionsJson", "RequiredEvidenceType", "ReviewStatus", "EffectiveFromUtc", "EffectiveToUtc", "CreatedAtUtc" },
                values: new object[] { Guid.Parse("10000000-0000-4000-8000-000000000002"), Guid.Parse("10000000-0000-4000-8000-000000000001"), 1, "[]", "[]", "[]", "{}", "BusinessRegistration", "Published", new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), null, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "document_scan_results",
                schema: "documents");

            migrationBuilder.DropTable(
                name: "document_versions",
                schema: "documents");

            migrationBuilder.DropTable(
                name: "trading_eligibility_evaluations",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_decisions",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_evidence",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_information_requests",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_state_history",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "documents",
                schema: "documents");

            migrationBuilder.DropTable(
                name: "verification_application_requirements",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_applications",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_requirement_versions",
                schema: "verification");

            migrationBuilder.DropTable(
                name: "verification_requirements",
                schema: "verification");

            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS verification.verification_reference_seq;");
        }
    }
}
