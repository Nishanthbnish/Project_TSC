using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriTrade.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Milestone6SupplierListingsInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_products_LifecycleStatus_CreatedAtUtc_Id",
                schema: "catalog",
                table: "products");

            migrationBuilder.EnsureSchema(
                name: "listings");

            migrationBuilder.EnsureSchema(
                name: "inventory");

            migrationBuilder.CreateTable(
                name: "currencies",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NumericCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    MinorUnitDigits = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_currencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "supplier_listings",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierSku = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    OriginCountry = table.Column<string>(type: "text", nullable: false),
                    OriginRegion = table.Column<string>(type: "text", nullable: true),
                    Grade = table.Column<string>(type: "text", nullable: true),
                    MinimumOrderQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    MaximumOrderQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    UnitOfMeasureId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplyCapacity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    CapacityPeriod = table.Column<string>(type: "text", nullable: false),
                    DispatchLeadTimeDays = table.Column<int>(type: "integer", nullable: false),
                    ListingVisibility = table.Column<string>(type: "text", nullable: false),
                    ListingMode = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PublishedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supplier_listings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_supplier_listings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supplier_listings_product_variants_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalSchema: "catalog",
                        principalTable: "product_variants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supplier_listings_units_of_measure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "warehouses",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    WarehouseType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    StateOrProvince = table.Column<string>(type: "text", nullable: true),
                    DistrictOrCity = table.Column<string>(type: "text", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    PostalCode = table.Column<string>(type: "text", nullable: true),
                    StorageCapabilities = table.Column<string>(type: "text", nullable: true),
                    ContactInformation = table.Column<string>(type: "text", nullable: true),
                    OperationalStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_warehouses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_warehouses_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "listing_markets",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    MarketCode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    DomesticAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    InternationalAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    SupportedCurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_listing_markets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_listing_markets_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "listing_price_tiers",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    PricingModel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    MinimumQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    MaximumQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    ApplicableMarket = table.Column<string>(type: "text", nullable: false),
                    TaxIncluded = table.Column<bool>(type: "boolean", nullable: false),
                    PriceVisibility = table.Column<string>(type: "text", nullable: false),
                    CommercialTerms = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_listing_price_tiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_listing_price_tiers_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "listing_specifications",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_listing_specifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_listing_specifications_attribute_definitions_AttributeDefin~",
                        column: x => x.AttributeDefinitionId,
                        principalSchema: "catalog",
                        principalTable: "attribute_definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_listing_specifications_attribute_options_OptionId",
                        column: x => x.OptionId,
                        principalSchema: "catalog",
                        principalTable: "attribute_options",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_listing_specifications_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "listing_status_history",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreviousStatus = table.Column<string>(type: "text", nullable: true),
                    NewStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    CorrelationId = table.Column<string>(type: "text", nullable: true),
                    OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_listing_status_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_listing_status_history_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "inventory_lots",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SupplierBatchNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uuid", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uuid", nullable: false),
                    LotType = table.Column<string>(type: "text", nullable: false),
                    OriginCountry = table.Column<string>(type: "text", nullable: false),
                    OriginRegion = table.Column<string>(type: "text", nullable: true),
                    HarvestDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ReceiptDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    StockUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    PhysicalQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    ReservedQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    QuarantinedQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    DamagedQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    AvailableQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    QualityStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    InventoryStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventory_lots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inventory_lots_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_lots_product_variants_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalSchema: "catalog",
                        principalTable: "product_variants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_lots_units_of_measure_StockUnitId",
                        column: x => x.StockUnitId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_lots_warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "inventory",
                        principalTable: "warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inventory_movements",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    InventoryLotId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductVariantId = table.Column<Guid>(type: "uuid", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uuid", nullable: false),
                    MovementType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    UnitOfMeasureId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreviousPhysicalQuantity = table.Column<decimal>(type: "numeric", nullable: true),
                    ResultingPhysicalQuantity = table.Column<decimal>(type: "numeric", nullable: true),
                    PreviousAvailableQuantity = table.Column<decimal>(type: "numeric", nullable: true),
                    ResultingAvailableQuantity = table.Column<decimal>(type: "numeric", nullable: true),
                    BusinessReason = table.Column<string>(type: "text", nullable: true),
                    RelatedOperationReference = table.Column<string>(type: "text", nullable: true),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    CorrelationId = table.Column<string>(type: "text", nullable: true),
                    OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventory_movements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inventory_movements_inventory_lots_InventoryLotId",
                        column: x => x.InventoryLotId,
                        principalSchema: "inventory",
                        principalTable: "inventory_lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_movements_units_of_measure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalSchema: "catalog",
                        principalTable: "units_of_measure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inventory_reservations",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    InventoryLotId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReservedQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    ReservationPurpose = table.Column<string>(type: "text", nullable: false),
                    RelatedOperationReference = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ResponsibleActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    CorrelationId = table.Column<string>(type: "text", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReleasedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventory_reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inventory_reservations_inventory_lots_InventoryLotId",
                        column: x => x.InventoryLotId,
                        principalSchema: "inventory",
                        principalTable: "inventory_lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "listing_lot_allocations",
                schema: "listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    InventoryLotId = table.Column<Guid>(type: "uuid", nullable: false),
                    AllocatedQuantity = table.Column<decimal>(type: "numeric(24,6)", precision: 24, scale: 6, nullable: false),
                    UnitOfMeasureId = table.Column<Guid>(type: "uuid", nullable: false),
                    AllocationPolicy = table.Column<string>(type: "text", nullable: false),
                    AllocationReason = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_listing_lot_allocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_listing_lot_allocations_inventory_lots_InventoryLotId",
                        column: x => x.InventoryLotId,
                        principalSchema: "inventory",
                        principalTable: "inventory_lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_listing_lot_allocations_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_currencies_Code",
                schema: "listings",
                table: "currencies",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_ExpiryDate_InventoryStatus",
                schema: "inventory",
                table: "inventory_lots",
                columns: new[] { "ExpiryDate", "InventoryStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_OrganizationId_SupplierBatchNumber",
                schema: "inventory",
                table: "inventory_lots",
                columns: new[] { "OrganizationId", "SupplierBatchNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_OrganizationId_WarehouseId_ProductVariantId_~",
                schema: "inventory",
                table: "inventory_lots",
                columns: new[] { "OrganizationId", "WarehouseId", "ProductVariantId", "InventoryStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_ProductVariantId",
                schema: "inventory",
                table: "inventory_lots",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_Reference",
                schema: "inventory",
                table: "inventory_lots",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_StockUnitId",
                schema: "inventory",
                table: "inventory_lots",
                column: "StockUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_lots_WarehouseId",
                schema: "inventory",
                table: "inventory_lots",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_movements_InventoryLotId_OccurredAtUtc_Id",
                schema: "inventory",
                table: "inventory_movements",
                columns: new[] { "InventoryLotId", "OccurredAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_movements_OrganizationId_IdempotencyKey",
                schema: "inventory",
                table: "inventory_movements",
                columns: new[] { "OrganizationId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_movements_UnitOfMeasureId",
                schema: "inventory",
                table: "inventory_movements",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reservations_InventoryLotId",
                schema: "inventory",
                table: "inventory_reservations",
                column: "InventoryLotId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reservations_OrganizationId_IdempotencyKey",
                schema: "inventory",
                table: "inventory_reservations",
                columns: new[] { "OrganizationId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reservations_OrganizationId_InventoryLotId_Status~",
                schema: "inventory",
                table: "inventory_reservations",
                columns: new[] { "OrganizationId", "InventoryLotId", "Status", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_listing_lot_allocations_InventoryLotId",
                schema: "listings",
                table: "listing_lot_allocations",
                column: "InventoryLotId");

            migrationBuilder.CreateIndex(
                name: "IX_listing_lot_allocations_ListingId_InventoryLotId",
                schema: "listings",
                table: "listing_lot_allocations",
                columns: new[] { "ListingId", "InventoryLotId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_listing_markets_ListingId_MarketCode",
                schema: "listings",
                table: "listing_markets",
                columns: new[] { "ListingId", "MarketCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_listing_price_tiers_ListingId_EffectiveFrom_EffectiveTo_Cur~",
                schema: "listings",
                table: "listing_price_tiers",
                columns: new[] { "ListingId", "EffectiveFrom", "EffectiveTo", "CurrencyCode" });

            migrationBuilder.CreateIndex(
                name: "IX_listing_specifications_AttributeDefinitionId",
                schema: "listings",
                table: "listing_specifications",
                column: "AttributeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_listing_specifications_ListingId_AttributeDefinitionId",
                schema: "listings",
                table: "listing_specifications",
                columns: new[] { "ListingId", "AttributeDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_listing_specifications_OptionId",
                schema: "listings",
                table: "listing_specifications",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_listing_status_history_ListingId_OccurredAtUtc_Id",
                schema: "listings",
                table: "listing_status_history",
                columns: new[] { "ListingId", "OccurredAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_OrganizationId_Status_CreatedAtUtc_Id",
                schema: "listings",
                table: "supplier_listings",
                columns: new[] { "OrganizationId", "Status", "CreatedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_OrganizationId_SupplierSku",
                schema: "listings",
                table: "supplier_listings",
                columns: new[] { "OrganizationId", "SupplierSku" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_ProductVariantId_Status_PublishedAtUtc_Id",
                schema: "listings",
                table: "supplier_listings",
                columns: new[] { "ProductVariantId", "Status", "PublishedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_Reference",
                schema: "listings",
                table: "supplier_listings",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_UnitOfMeasureId",
                schema: "listings",
                table: "supplier_listings",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_warehouses_OrganizationId_OperationalStatus_Name",
                schema: "inventory",
                table: "warehouses",
                columns: new[] { "OrganizationId", "OperationalStatus", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_warehouses_Reference",
                schema: "inventory",
                table: "warehouses",
                column: "Reference",
                unique: true);

            migrationBuilder.Sql(@"
CREATE SEQUENCE IF NOT EXISTS listings.listing_reference_seq AS bigint START WITH 1 INCREMENT BY 1 NO CYCLE;
CREATE SEQUENCE IF NOT EXISTS inventory.warehouse_reference_seq AS bigint START WITH 1 INCREMENT BY 1 NO CYCLE;
CREATE SEQUENCE IF NOT EXISTS inventory.lot_reference_seq AS bigint START WITH 1 INCREMENT BY 1 NO CYCLE;

INSERT INTO listings.currencies (""Id"", ""Code"", ""Name"", ""NumericCode"", ""MinorUnitDigits"", ""IsActive"") VALUES
('30000000-0000-4000-8000-000000000001','INR','Indian Rupee','356',2,true),
('30000000-0000-4000-8000-000000000002','USD','United States Dollar','840',2,true),
('30000000-0000-4000-8000-000000000003','EUR','Euro','978',2,true),
('30000000-0000-4000-8000-000000000004','AED','United Arab Emirates Dirham','784',2,true),
('30000000-0000-4000-8000-000000000005','GBP','Pound Sterling','826',2,true)
ON CONFLICT (""Code"") DO NOTHING;

ALTER TABLE listings.supplier_listings ADD CONSTRAINT CK_supplier_listings_min_quantity CHECK (""MinimumOrderQuantity"" >= 0);
ALTER TABLE listings.supplier_listings ADD CONSTRAINT CK_supplier_listings_max_quantity CHECK (""MaximumOrderQuantity"" IS NULL OR ""MaximumOrderQuantity"" >= ""MinimumOrderQuantity"");
ALTER TABLE listings.listing_price_tiers ADD CONSTRAINT CK_listing_price_tiers_quantity CHECK (""MinimumQuantity"" >= 0 AND (""MaximumQuantity"" IS NULL OR ""MaximumQuantity"" >= ""MinimumQuantity"") AND (""UnitPrice"" IS NULL OR ""UnitPrice"" >= 0));
ALTER TABLE inventory.inventory_lots ADD CONSTRAINT CK_inventory_lots_quantities CHECK (""PhysicalQuantity"" >= 0 AND ""ReservedQuantity"" >= 0 AND ""QuarantinedQuantity"" >= 0 AND ""DamagedQuantity"" >= 0 AND ""AvailableQuantity"" >= 0 AND ""PhysicalQuantity"" = ""ReservedQuantity"" + ""QuarantinedQuantity"" + ""DamagedQuantity"" + ""AvailableQuantity"");
ALTER TABLE inventory.inventory_reservations ADD CONSTRAINT CK_inventory_reservations_quantity CHECK (""ReservedQuantity"" > 0);
ALTER TABLE inventory.inventory_movements ADD CONSTRAINT CK_inventory_movements_quantity CHECK (""Quantity"" >= 0);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "currencies",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "inventory_movements",
                schema: "inventory");

            migrationBuilder.DropTable(
                name: "inventory_reservations",
                schema: "inventory");

            migrationBuilder.DropTable(
                name: "listing_lot_allocations",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "listing_markets",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "listing_price_tiers",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "listing_specifications",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "listing_status_history",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "inventory_lots",
                schema: "inventory");

            migrationBuilder.DropTable(
                name: "supplier_listings",
                schema: "listings");

            migrationBuilder.DropTable(
                name: "warehouses",
                schema: "inventory");

            migrationBuilder.CreateIndex(
                name: "IX_products_LifecycleStatus_CreatedAtUtc_Id",
                schema: "catalog",
                table: "products",
                columns: new[] { "LifecycleStatus", "CreatedAtUtc", "Id" });

            migrationBuilder.Sql("DROP SEQUENCE IF EXISTS listings.listing_reference_seq;\nDROP SEQUENCE IF EXISTS inventory.warehouse_reference_seq;\nDROP SEQUENCE IF EXISTS inventory.lot_reference_seq;");
        }
    }
}
