using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriTrade.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Milestone71InventoryRelease : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "quality_reviews",
                schema: "inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    InventoryLotId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PreviousStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    NewStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    EvidenceReference = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    CorrelationId = table.Column<string>(type: "text", nullable: false),
                    ReviewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quality_reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_quality_reviews_inventory_lots_InventoryLotId",
                        column: x => x.InventoryLotId,
                        principalSchema: "inventory",
                        principalTable: "inventory_lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_quality_reviews_users_ReviewerUserId",
                        column: x => x.ReviewerUserId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_quality_reviews_InventoryLotId_ReviewedAtUtc_Id",
                schema: "inventory",
                table: "quality_reviews",
                columns: new[] { "InventoryLotId", "ReviewedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_quality_reviews_ReviewerUserId",
                schema: "inventory",
                table: "quality_reviews",
                column: "ReviewerUserId");

            migrationBuilder.Sql("""
                -- "Approved" had no review record behind it, so such lots go back to review.
                UPDATE inventory.inventory_lots SET "QualityStatus" = 'PendingReview' WHERE "QualityStatus" = 'Approved';
                ALTER TABLE inventory.inventory_lots ADD CONSTRAINT "CK_inventory_lots_quality_status"
                    CHECK ("QualityStatus" IN ('PendingReview', 'Released', 'Quarantined', 'Rejected', 'Expired'));
                ALTER TABLE listings.listing_lot_allocations ADD CONSTRAINT "CK_listing_lot_allocations_quantity"
                    CHECK ("AllocatedQuantity" > 0);

                CREATE FUNCTION listings.check_lot_allocation() RETURNS trigger LANGUAGE plpgsql AS $$
                DECLARE
                    lot_id uuid;
                    lot inventory.inventory_lots%ROWTYPE;
                BEGIN
                    IF TG_TABLE_NAME = 'inventory_lots' THEN lot_id := NEW."Id"; ELSE lot_id := NEW."InventoryLotId"; END IF;
                    SELECT * INTO lot FROM inventory.inventory_lots WHERE "Id" = lot_id FOR UPDATE;
                    IF (SELECT COALESCE(SUM("AllocatedQuantity"), 0) FROM listings.listing_lot_allocations
                        WHERE "InventoryLotId" = lot_id AND "IsActive") > lot."AvailableQuantity" THEN
                        RAISE EXCEPTION 'Listing allocations exceed the lot available quantity' USING ERRCODE = '23514';
                    END IF;
                    IF EXISTS (SELECT 1 FROM listings.listing_lot_allocations a
                        JOIN listings.supplier_listings s ON s."Id" = a."ListingId"
                        WHERE a."InventoryLotId" = lot_id AND a."IsActive"
                          AND (s."OrganizationId" <> lot."OrganizationId" OR s."ProductVariantId" <> lot."ProductVariantId"
                               OR s."UnitOfMeasureId" <> lot."StockUnitId" OR a."UnitOfMeasureId" <> lot."StockUnitId")) THEN
                        RAISE EXCEPTION 'Listing allocation does not match the lot organization, variant or unit' USING ERRCODE = '23514';
                    END IF;
                    RETURN NULL;
                END $$;

                CREATE CONSTRAINT TRIGGER "TR_listing_lot_allocations_check" AFTER INSERT OR UPDATE ON listings.listing_lot_allocations
                    DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION listings.check_lot_allocation();
                CREATE CONSTRAINT TRIGGER "TR_inventory_lots_allocation_check" AFTER UPDATE OF "AvailableQuantity" ON inventory.inventory_lots
                    DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION listings.check_lot_allocation();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER "TR_listing_lot_allocations_check" ON listings.listing_lot_allocations;
                DROP TRIGGER "TR_inventory_lots_allocation_check" ON inventory.inventory_lots;
                DROP FUNCTION listings.check_lot_allocation();
                ALTER TABLE listings.listing_lot_allocations DROP CONSTRAINT "CK_listing_lot_allocations_quantity";
                ALTER TABLE inventory.inventory_lots DROP CONSTRAINT "CK_inventory_lots_quality_status";
                """);

            migrationBuilder.DropTable(
                name: "quality_reviews",
                schema: "inventory");
        }
    }
}
