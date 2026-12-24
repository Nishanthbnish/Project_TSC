using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriTrade.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Milestone5EnterpriseProductCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "catalog");

            migrationBuilder.CreateTable(
                name: "product_categories",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ParentCategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_categories_product_categories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalSchema: "catalog",
                        principalTable: "product_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "units_of_measure",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Dimension = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DecimalPlaces = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_units_of_measure", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CanonicalName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NormalizedName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ScientificName = table.Column<string>(type: "text", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    LifecycleStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ProductType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_products_product_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "catalog",
                        principalTable: "product_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attribute_definitions",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    DataType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UnitOfMeasureId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsMandatory = table.Column<bool>(type: "boolean", nullable: false),
                    IsFilterable = table.Column<bool>(type: "boolean", nullable: false),
                    IsSearchable = table.Column<bool>(type: "boolean", nullable: false),
                    MinimumValue = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    MaximumValue = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    EffectiveFromUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EffectiveToUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attribute_definitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_attribute_definitions_product_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "catalog",
                        principalTable: "product_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attribute_definitions_units_of_measure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "unit_conversions",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FromUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    MultiplicationFactor = table.Column<decimal>(type: "numeric(24,12)", precision: 24, scale: 12, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_conversions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_unit_conversions_units_of_measure_FromUnitId",
                        column: x => x.FromUnitId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_unit_conversions_units_of_measure_ToUnitId",
                        column: x => x.ToUnitId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "product_aliases",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Alias = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NormalizedAlias = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_aliases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_aliases_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_classifications",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    SystemCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ClassificationCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Jurisdiction = table.Column<string>(type: "text", nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    OfficialSourceReference = table.Column<string>(type: "text", nullable: true),
                    ReviewStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_classifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_classifications_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_media",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    MimeType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    AlternativeText = table.Column<string>(type: "text", nullable: true),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    ModerationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    UploadedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_media", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_media_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_packaging_options",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    PackagingType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Material = table.Column<string>(type: "text", nullable: true),
                    Capacity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    CapacityUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    NetWeight = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    GrossWeight = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    WeightUnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsFoodContactSuitable = table.Column<bool>(type: "boolean", nullable: false),
                    FoodContactEvidenceReference = table.Column<string>(type: "text", nullable: true),
                    StorageConditions = table.Column<string>(type: "text", nullable: true),
                    RecyclabilityClass = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_packaging_options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_packaging_options_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_packaging_options_units_of_measure_CapacityUnitId",
                        column: x => x.CapacityUnitId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_product_packaging_options_units_of_measure_WeightUnitId",
                        column: x => x.WeightUnitId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "product_status_history",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreviousStatus = table.Column<string>(type: "text", nullable: true),
                    NewStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    CorrelationId = table.Column<string>(type: "text", nullable: true),
                    OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_status_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_status_history_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_variants",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_variants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_variants_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "attribute_options",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AttributeDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attribute_options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_attribute_options_attribute_definitions_AttributeDefinition~",
                        column: x => x.AttributeDefinitionId,
                        principalSchema: "catalog",
                        principalTable: "attribute_definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_attribute_values",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    VariantId = table.Column<Guid>(type: "uuid", nullable: true),
                    AttributeDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    TextValue = table.Column<string>(type: "text", nullable: true),
                    IntegerValue = table.Column<int>(type: "integer", nullable: true),
                    DecimalValue = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    BooleanValue = table.Column<bool>(type: "boolean", nullable: true),
                    DateValue = table.Column<DateOnly>(type: "date", nullable: true),
                    OptionId = table.Column<Guid>(type: "uuid", nullable: true),
                    MinimumNumericValue = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    MaximumNumericValue = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_attribute_values", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_attribute_values_attribute_definitions_AttributeDef~",
                        column: x => x.AttributeDefinitionId,
                        principalSchema: "catalog",
                        principalTable: "attribute_definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_product_attribute_values_attribute_options_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "catalog",
                        principalTable: "attribute_options",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_product_attribute_values_product_variants_VariantId",
                        column: x => x.VariantId,
                        principalSchema: "catalog",
                        principalTable: "product_variants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_attribute_values_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_attribute_definitions_CategoryId_Code",
                schema: "catalog",
                table: "attribute_definitions",
                columns: new[] { "CategoryId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_attribute_definitions_UnitOfMeasureId",
                schema: "catalog",
                table: "attribute_definitions",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_attribute_options_AttributeDefinitionId_Code",
                schema: "catalog",
                table: "attribute_options",
                columns: new[] { "AttributeDefinitionId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_aliases_NormalizedAlias",
                schema: "catalog",
                table: "product_aliases",
                column: "NormalizedAlias");

            migrationBuilder.CreateIndex(
                name: "IX_product_aliases_ProductId_NormalizedAlias",
                schema: "catalog",
                table: "product_aliases",
                columns: new[] { "ProductId", "NormalizedAlias" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_attribute_values_AttributeDefinitionId",
                schema: "catalog",
                table: "product_attribute_values",
                column: "AttributeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_product_attribute_values_OptionId",
                schema: "catalog",
                table: "product_attribute_values",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_product_attribute_values_ProductId_VariantId_AttributeDefin~",
                schema: "catalog",
                table: "product_attribute_values",
                columns: new[] { "ProductId", "VariantId", "AttributeDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_product_attribute_values_VariantId",
                schema: "catalog",
                table: "product_attribute_values",
                column: "VariantId");

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_Code",
                schema: "catalog",
                table: "product_categories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_ParentCategoryId_IsActive_DisplayOrder",
                schema: "catalog",
                table: "product_categories",
                columns: new[] { "ParentCategoryId", "IsActive", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_product_classifications_ProductId",
                schema: "catalog",
                table: "product_classifications",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_product_classifications_SystemCode_ClassificationCode_Juris~",
                schema: "catalog",
                table: "product_classifications",
                columns: new[] { "SystemCode", "ClassificationCode", "Jurisdiction", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_product_media_ProductId_DisplayOrder_Id",
                schema: "catalog",
                table: "product_media",
                columns: new[] { "ProductId", "DisplayOrder", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_product_packaging_options_CapacityUnitId",
                schema: "catalog",
                table: "product_packaging_options",
                column: "CapacityUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_product_packaging_options_ProductId_IsActive_PackagingType",
                schema: "catalog",
                table: "product_packaging_options",
                columns: new[] { "ProductId", "IsActive", "PackagingType" });

            migrationBuilder.CreateIndex(
                name: "IX_product_packaging_options_WeightUnitId",
                schema: "catalog",
                table: "product_packaging_options",
                column: "WeightUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_product_status_history_ProductId_OccurredAtUtc_Id",
                schema: "catalog",
                table: "product_status_history",
                columns: new[] { "ProductId", "OccurredAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_product_variants_ProductId_Status_Id",
                schema: "catalog",
                table: "product_variants",
                columns: new[] { "ProductId", "Status", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_product_variants_Reference",
                schema: "catalog",
                table: "product_variants",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_products_CategoryId_LifecycleStatus_CreatedAtUtc_Id",
                schema: "catalog",
                table: "products",
                columns: new[] { "CategoryId", "LifecycleStatus", "CreatedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_products_LifecycleStatus_CreatedAtUtc_Id",
                schema: "catalog",
                table: "products",
                columns: new[] { "LifecycleStatus", "CreatedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_products_NormalizedName",
                schema: "catalog",
                table: "products",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_products_Reference",
                schema: "catalog",
                table: "products",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_unit_conversions_FromUnitId_ToUnitId",
                schema: "catalog",
                table: "unit_conversions",
                columns: new[] { "FromUnitId", "ToUnitId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_unit_conversions_ToUnitId",
                schema: "catalog",
                table: "unit_conversions",
                column: "ToUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_units_of_measure_Code",
                schema: "catalog",
                table: "units_of_measure",
                column: "Code",
                unique: true);

            migrationBuilder.Sql("CREATE SEQUENCE IF NOT EXISTS catalog.product_reference_seq AS bigint START WITH 1 INCREMENT BY 1 NO CYCLE;");

            migrationBuilder.Sql(@"
INSERT INTO catalog.product_categories (""Id"", ""Code"", ""Name"", ""ParentCategoryId"", ""Description"", ""DisplayOrder"", ""IsActive"", ""CreatedAtUtc"", ""UpdatedAtUtc"", ""RowVersion"") VALUES
('10000000-0000-4000-8000-000000000001','SPICES','Spices',NULL,'Reference category for spices and spice preparations.',10,true,now(),now(),0),
('10000000-0000-4000-8000-000000000002','COFFEE_TEA','Coffee and tea',NULL,'Reference category for coffee and tea products.',20,true,now(),now(),0),
('10000000-0000-4000-8000-000000000003','CEREALS','Cereals',NULL,'Reference category for cereal grains.',30,true,now(),now(),0),
('10000000-0000-4000-8000-000000000004','MILLET','Millets',NULL,'Reference category for millet grains.',40,true,now(),now(),0),
('10000000-0000-4000-8000-000000000005','PULSES','Pulses',NULL,'Reference category for pulses and legumes.',50,true,now(),now(),0),
('10000000-0000-4000-8000-000000000006','OILSEEDS','Oilseeds',NULL,'Reference category for oilseed crops.',60,true,now(),now(),0),
('10000000-0000-4000-8000-000000000007','FRUIT','Fruits',NULL,'Reference category for fruits.',70,true,now(),now(),0),
('10000000-0000-4000-8000-000000000008','VEGETABLE','Vegetables',NULL,'Reference category for vegetables.',80,true,now(),now(),0),
('10000000-0000-4000-8000-000000000009','PROCESSED_FOOD','Processed foods',NULL,'Reference category for processed food products.',90,true,now(),now(),0),
('10000000-0000-4000-8000-000000000010','COCONUT','Coconut products',NULL,'Reference category for coconut products.',100,true,now(),now(),0),
('10000000-0000-4000-8000-000000000011','NUTS','Nuts',NULL,'Reference category for nuts.',110,true,now(),now(),0),
('10000000-0000-4000-8000-000000000012','EDIBLE_SEEDS','Edible seeds',NULL,'Reference category for edible seeds.',120,true,now(),now(),0),
('10000000-0000-4000-8000-000000000013','PLANTING_SEEDS','Planting seeds',NULL,'Reference category for seeds intended for planting.',130,true,now(),now(),0),
('10000000-0000-4000-8000-000000000014','PACKAGING','Packaging materials',NULL,'Reference category for standard packaging materials.',140,true,now(),now(),0),
('10000000-0000-4000-8000-000000000015','AGRICULTURAL_INPUT','Agricultural inputs',NULL,'Reference category for agricultural inputs.',150,true,now(),now(),0)
ON CONFLICT (""Code"") DO NOTHING;

INSERT INTO catalog.units_of_measure (""Id"", ""Code"", ""Name"", ""Dimension"", ""DecimalPlaces"", ""IsActive"") VALUES
('20000000-0000-4000-8000-000000000001','KG','Kilogram','Mass',3,true),
('20000000-0000-4000-8000-000000000002','G','Gram','Mass',3,true),
('20000000-0000-4000-8000-000000000003','MT','Metric tonne','Mass',3,true),
('20000000-0000-4000-8000-000000000004','L','Litre','Volume',3,true),
('20000000-0000-4000-8000-000000000005','ML','Millilitre','Volume',3,true),
('20000000-0000-4000-8000-000000000006','PIECE','Piece','Count',0,true),
('20000000-0000-4000-8000-000000000007','BAG','Bag','Count',0,true),
('20000000-0000-4000-8000-000000000008','CARTON','Carton','Count',0,true),
('20000000-0000-4000-8000-000000000009','PERCENT','Percentage','Dimensionless',2,true)
ON CONFLICT (""Code"") DO NOTHING;

INSERT INTO catalog.unit_conversions (""Id"", ""FromUnitId"", ""ToUnitId"", ""MultiplicationFactor"", ""IsActive"") VALUES
('21000000-0000-4000-8000-000000000001','20000000-0000-4000-8000-000000000001','20000000-0000-4000-8000-000000000002',1000,true),
('21000000-0000-4000-8000-000000000002','20000000-0000-4000-8000-000000000002','20000000-0000-4000-8000-000000000001',0.001,true),
('21000000-0000-4000-8000-000000000003','20000000-0000-4000-8000-000000000003','20000000-0000-4000-8000-000000000001',1000,true),
('21000000-0000-4000-8000-000000000004','20000000-0000-4000-8000-000000000001','20000000-0000-4000-8000-000000000003',0.001,true),
('21000000-0000-4000-8000-000000000005','20000000-0000-4000-8000-000000000004','20000000-0000-4000-8000-000000000005',1000,true),
('21000000-0000-4000-8000-000000000006','20000000-0000-4000-8000-000000000005','20000000-0000-4000-8000-000000000004',0.001,true)
ON CONFLICT (""FromUnitId"", ""ToUnitId"") DO NOTHING;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "product_aliases",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_attribute_values",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_classifications",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_media",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_packaging_options",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_status_history",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "unit_conversions",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "attribute_options",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_variants",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "attribute_definitions",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "products",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "units_of_measure",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_categories",
                schema: "catalog");

            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS catalog.product_reference_seq;");
        }
    }
}
