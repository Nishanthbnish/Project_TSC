using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriTrade.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Milestone7Marketplace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "marketplace");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.CreateTable(
                name: "saved_listings",
                schema: "marketplace",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saved_listings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_saved_listings_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_saved_listings_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "saved_searches",
                schema: "marketplace",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CriteriaJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saved_searches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_saved_searches_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "saved_suppliers",
                schema: "marketplace",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saved_suppliers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_saved_suppliers_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "organizations",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_saved_suppliers_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "shortlists",
                schema: "marketplace",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shortlists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_shortlists_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "shortlist_items",
                schema: "marketplace",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortlistId = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shortlist_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_shortlist_items_shortlists_ShortlistId",
                        column: x => x.ShortlistId,
                        principalSchema: "marketplace",
                        principalTable: "shortlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_shortlist_items_supplier_listings_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "listings",
                        principalTable: "supplier_listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_Status_PublishedAtUtc_Id",
                schema: "listings",
                table: "supplier_listings",
                columns: new[] { "Status", "PublishedAtUtc", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_supplier_listings_title_trgm",
                schema: "listings",
                table: "supplier_listings",
                column: "Title")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_master_products_canonical_name_trgm",
                schema: "catalog",
                table: "products",
                column: "CanonicalName")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_product_aliases_alias_trgm",
                schema: "catalog",
                table: "product_aliases",
                column: "Alias")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_organizations_trading_name_trgm",
                schema: "organizations",
                table: "organizations",
                column: "TradingName")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_saved_listings_ListingId",
                schema: "marketplace",
                table: "saved_listings",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_saved_listings_UserId_ListingId",
                schema: "marketplace",
                table: "saved_listings",
                columns: new[] { "UserId", "ListingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_saved_searches_UserId_Name",
                schema: "marketplace",
                table: "saved_searches",
                columns: new[] { "UserId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_saved_suppliers_OrganizationId",
                schema: "marketplace",
                table: "saved_suppliers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_saved_suppliers_UserId_OrganizationId",
                schema: "marketplace",
                table: "saved_suppliers",
                columns: new[] { "UserId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_shortlist_items_ListingId",
                schema: "marketplace",
                table: "shortlist_items",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_shortlist_items_ShortlistId_ListingId",
                schema: "marketplace",
                table: "shortlist_items",
                columns: new[] { "ShortlistId", "ListingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_shortlists_UserId_Name",
                schema: "marketplace",
                table: "shortlists",
                columns: new[] { "UserId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "saved_listings",
                schema: "marketplace");

            migrationBuilder.DropTable(
                name: "saved_searches",
                schema: "marketplace");

            migrationBuilder.DropTable(
                name: "saved_suppliers",
                schema: "marketplace");

            migrationBuilder.DropTable(
                name: "shortlist_items",
                schema: "marketplace");

            migrationBuilder.DropTable(
                name: "shortlists",
                schema: "marketplace");

            migrationBuilder.DropIndex(
                name: "IX_supplier_listings_Status_PublishedAtUtc_Id",
                schema: "listings",
                table: "supplier_listings");

            migrationBuilder.DropIndex(
                name: "IX_supplier_listings_title_trgm",
                schema: "listings",
                table: "supplier_listings");

            migrationBuilder.DropIndex(
                name: "IX_master_products_canonical_name_trgm",
                schema: "catalog",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_product_aliases_alias_trgm",
                schema: "catalog",
                table: "product_aliases");

            migrationBuilder.DropIndex(
                name: "IX_organizations_trading_name_trgm",
                schema: "organizations",
                table: "organizations");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:pg_trgm", ",,");
        }
    }
}
