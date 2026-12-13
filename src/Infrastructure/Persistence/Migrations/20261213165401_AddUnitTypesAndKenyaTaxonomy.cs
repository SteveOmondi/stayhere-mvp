using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StayHere.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitTypesAndKenyaTaxonomy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Not every environment has this index (some DBs were bootstrapped from scripts/init-database.sql).
            // Some DBs also carry a legacy lowercase, unfiltered ix_categories_slug that would block
            // re-using a soft-deleted slug.
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_categories_slug""; DROP INDEX IF EXISTS ix_categories_slug;");

            migrationBuilder.AddColumn<DateTime>(
                name: "deleted_at",
                table: "subcategories",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "category_id",
                table: "properties",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "subcategory_id",
                table: "properties",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "unit_type_id",
                table: "listings",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "deleted_at",
                table: "categories",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "unit_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    subcategory_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    icon_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_types", x => x.id);
                    table.ForeignKey(
                        name: "FK_unit_types_subcategories_subcategory_id",
                        column: x => x.subcategory_id,
                        principalTable: "subcategories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Retire every existing taxonomy row (seeded or admin-created) before the new tree goes in.
            migrationBuilder.Sql(@"
UPDATE categories SET is_active = false, deleted_at = COALESCE(deleted_at, now()), updated_at = now() WHERE deleted_at IS NULL;
UPDATE subcategories SET is_active = false, deleted_at = COALESCE(deleted_at, now()), updated_at = now() WHERE deleted_at IS NULL;
");

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000001"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000002"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000003"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000004"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000005"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "id", "created_at", "deleted_at", "description", "icon_url", "is_active", "name", "slug", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { new Guid("c2000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Houses, apartments, rooms and short-stay homes", null, true, "Residential Properties", "residential-properties", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000002"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Residential, commercial, agricultural and industrial land", null, true, "Land & Plots", "land-and-plots", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000003"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Shops, offices and business premises", null, true, "Commercial Properties & Business Spaces", "commercial-properties-and-business-spaces", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000004"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Warehouses, go-downs and storage facilities", null, true, "Storage & Warehousing", "storage-and-warehousing", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000005"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Factories, plants and workshops", null, true, "Industrial Properties", "industrial-properties", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000006"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Hotels, lodges, resorts and short stays", null, true, "Hospitality & Accommodation", "hospitality-and-accommodation", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000007"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Halls, gardens and conference venues", null, true, "Event & Function Spaces", "event-and-function-spaces", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000008"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Established, operational farms - agricultural land for sale belongs under Land & Plots", null, true, "Agricultural Properties & Farms", "agricultural-properties-and-farms", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000009"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Parking, garages and vehicle yards", null, true, "Parking & Vehicle Facilities", "parking-and-vehicle-facilities", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000010"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Schools, colleges and training facilities", null, true, "Educational & Institutional Properties", "educational-and-institutional-properties", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000011"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Hospitals, clinics and medical facilities", null, true, "Healthcare Properties", "healthcare-properties", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c2000000-0000-0000-0000-000000000012"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, "Sports, religious, recreational and other special-purpose properties", null, true, "Special-Purpose & Recreational Properties", "special-purpose-and-recreational-properties", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.UpdateData(
                table: "properties",
                keyColumn: "id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "category_id", "subcategory_id" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000101"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000102"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000103"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000104"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000105"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000106"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000107"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000108"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000109"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000201"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000202"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000203"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000204"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000301"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000302"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000303"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000304"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000401"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000402"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000403"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000404"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000405"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000501"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000502"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000503"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000504"),
                column: "deleted_at",
                value: new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.InsertData(
                table: "subcategories",
                columns: new[] { "id", "category_id", "city", "country", "created_at", "deleted_at", "description", "icon_url", "is_active", "name", "slug", "sort_order", "updated_at" },
                values: new object[,]
                {
                    { new Guid("d2000000-0000-0000-0000-000000000101"), new Guid("c2000000-0000-0000-0000-000000000001"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Apartments", "apartments", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000102"), new Guid("c2000000-0000-0000-0000-000000000001"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Houses", "houses", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000103"), new Guid("c2000000-0000-0000-0000-000000000001"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Rooms & Shared Accommodation", "rooms-and-shared-accommodation", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000104"), new Guid("c2000000-0000-0000-0000-000000000001"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Short-Stay Residential", "short-stay-residential", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000201"), new Guid("c2000000-0000-0000-0000-000000000002"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Residential plots", "residential-plots", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000202"), new Guid("c2000000-0000-0000-0000-000000000002"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Commercial land", "commercial-land", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000203"), new Guid("c2000000-0000-0000-0000-000000000002"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Agricultural land", "agricultural-land", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000204"), new Guid("c2000000-0000-0000-0000-000000000002"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Industrial land", "industrial-land", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000205"), new Guid("c2000000-0000-0000-0000-000000000002"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Beachfront and recreational land", "beachfront-and-recreational-land", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000206"), new Guid("c2000000-0000-0000-0000-000000000002"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Undeveloped / raw land", "undeveloped-raw-land", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000301"), new Guid("c2000000-0000-0000-0000-000000000003"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shops and Retail", "shops-and-retail", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000302"), new Guid("c2000000-0000-0000-0000-000000000003"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Office Spaces", "office-spaces", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000303"), new Guid("c2000000-0000-0000-0000-000000000003"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Business Premises", "business-premises", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000401"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Warehouses / Go-downs", "warehouses-go-downs", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000402"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "General storage units", "general-storage-units", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000403"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Self-storage units", "self-storage-units", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000404"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Cold storage facilities", "cold-storage-facilities", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000405"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Freezer storage facilities", "freezer-storage-facilities", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000406"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Refrigerated warehouses", "refrigerated-warehouses", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000407"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Grain storage facilities", "grain-storage-facilities", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000408"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Document and archive storage", "document-and-archive-storage", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000409"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Container storage yards", "container-storage-yards", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000410"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Building material storage yards", "building-material-storage-yards", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000411"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Agricultural produce storage", "agricultural-produce-storage", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000412"), new Guid("c2000000-0000-0000-0000-000000000004"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Distribution centres", "distribution-centres", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000501"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Factories", "factories", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000502"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Manufacturing plants", "manufacturing-plants", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000503"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Processing plants", "processing-plants", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000504"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Industrial workshops", "industrial-workshops", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000505"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Mechanical workshops", "mechanical-workshops", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000506"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Welding and fabrication workshops", "welding-and-fabrication-workshops", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000507"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Carpentry workshops", "carpentry-workshops", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000508"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Industrial sheds", "industrial-sheds", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000509"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Industrial parks", "industrial-parks", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000510"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Production facilities", "production-facilities", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000511"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Assembly plants", "assembly-plants", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000512"), new Guid("c2000000-0000-0000-0000-000000000005"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Industrial yards", "industrial-yards", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000601"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Hotels", "hotels", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000602"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Motels", "motels", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000603"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Guest houses", "guest-houses", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000604"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Lodges", "lodges", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000605"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Safari lodges", "safari-lodges", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000606"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Resorts", "resorts", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000607"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Beach resorts", "beach-resorts", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000608"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Holiday cottages", "holiday-cottages", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000609"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bed and breakfasts", "bed-and-breakfasts", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000610"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Backpacker hostels", "backpacker-hostels", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000611"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Serviced accommodation", "serviced-accommodation", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000612"), new Guid("c2000000-0000-0000-0000-000000000006"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Camping and glamping facilities", "camping-and-glamping-facilities", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000701"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Wedding venues", "wedding-venues", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000702"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Wedding gardens", "wedding-gardens", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000703"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Conference halls", "conference-halls", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000704"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Function halls", "function-halls", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000705"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Banquet halls", "banquet-halls", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000706"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Community halls", "community-halls", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000707"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Meeting rooms", "meeting-rooms", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000708"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Training halls", "training-halls", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000709"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Party venues", "party-venues", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000710"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Outdoor event grounds", "outdoor-event-grounds", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000711"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Rooftop event spaces", "rooftop-event-spaces", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000712"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Exhibition spaces", "exhibition-spaces", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000713"), new Guid("c2000000-0000-0000-0000-000000000007"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Concert and entertainment venues", "concert-and-entertainment-venues", 13, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000801"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Dairy farms", "dairy-farms", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000802"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Poultry farms", "poultry-farms", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000803"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Livestock farms", "livestock-farms", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000804"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Ranches", "ranches", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000805"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Crop farms", "crop-farms", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000806"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Horticultural farms", "horticultural-farms", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000807"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Greenhouses", "greenhouses", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000808"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Fish farms", "fish-farms", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000809"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Irrigated farms", "irrigated-farms", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000810"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Orchards", "orchards", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000811"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Farmhouses", "farmhouses", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000812"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Agricultural sheds", "agricultural-sheds", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000813"), new Guid("c2000000-0000-0000-0000-000000000008"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Farm storage facilities", "farm-storage-facilities", 13, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000901"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Residential parking bays", "residential-parking-bays", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000902"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Commercial parking bays", "commercial-parking-bays", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000903"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Basement parking", "basement-parking", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000904"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Open-air parking", "open-air-parking", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000905"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Covered parking", "covered-parking", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000906"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Garages", "garages", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000907"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Truck parking yards", "truck-parking-yards", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000908"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bus parking yards", "bus-parking-yards", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000909"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Container truck yards", "container-truck-yards", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000910"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Vehicle storage facilities", "vehicle-storage-facilities", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000911"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Car wash premises", "car-wash-premises", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000000912"), new Guid("c2000000-0000-0000-0000-000000000009"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Vehicle service centres", "vehicle-service-centres", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001001"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Nursery schools", "nursery-schools", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001002"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Daycare centres", "daycare-centres", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001003"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Primary schools", "primary-schools", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001004"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Secondary schools", "secondary-schools", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001005"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "International schools", "international-schools", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001006"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Colleges", "colleges", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001007"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Universities", "universities", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001008"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Technical training centres", "technical-training-centres", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001009"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Vocational institutions", "vocational-institutions", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001010"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Student hostels", "student-hostels", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001011"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Tuition centres", "tuition-centres", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001012"), new Guid("c2000000-0000-0000-0000-000000000010"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Training facilities", "training-facilities", 12, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001101"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Hospitals", "hospitals", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001102"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Medical centres", "medical-centres", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001103"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Clinics", "clinics", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001104"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Dental clinics", "dental-clinics", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001105"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Maternity facilities", "maternity-facilities", 5, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001106"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Diagnostic centres", "diagnostic-centres", 6, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001107"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Medical laboratories", "medical-laboratories", 7, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001108"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Pharmacies", "pharmacies", 8, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001109"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Rehabilitation centres", "rehabilitation-centres", 9, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001110"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Nursing homes", "nursing-homes", 10, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001111"), new Guid("c2000000-0000-0000-0000-000000000011"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Medical office suites", "medical-office-suites", 11, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001201"), new Guid("c2000000-0000-0000-0000-000000000012"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Sports facilities", "sports-facilities", 1, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001202"), new Guid("c2000000-0000-0000-0000-000000000012"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Religious properties", "religious-properties", 2, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001203"), new Guid("c2000000-0000-0000-0000-000000000012"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Recreational facilities", "recreational-facilities", 3, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d2000000-0000-0000-0000-000000001204"), new Guid("c2000000-0000-0000-0000-000000000012"), "", "", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Other special-purpose properties", "other-special-purpose-properties", 4, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "unit_types",
                columns: new[] { "id", "created_at", "deleted_at", "description", "icon_url", "is_active", "name", "slug", "sort_order", "subcategory_id", "updated_at" },
                values: new object[,]
                {
                    { new Guid("e2000000-0000-0000-0000-000000010101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bedsitters", "bedsitters", 1, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Studios", "studios", 2, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "1-bedroom apartments", "1-bedroom-apartments", 3, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "2-bedroom apartments", "2-bedroom-apartments", 4, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010105"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "3-bedroom apartments", "3-bedroom-apartments", 5, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010106"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "4+ bedroom apartments", "4-plus-bedroom-apartments", 6, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010107"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Penthouses", "penthouses", 7, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010108"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Duplex apartments", "duplex-apartments", 8, new Guid("d2000000-0000-0000-0000-000000000101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bungalows", "bungalows", 1, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Maisonettes", "maisonettes", 2, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Townhouses", "townhouses", 3, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Villas", "villas", 4, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010205"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Mansions", "mansions", 5, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010206"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Detached houses", "detached-houses", 6, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010207"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Semi-detached houses", "semi-detached-houses", 7, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010208"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Duplex houses", "duplex-houses", 8, new Guid("d2000000-0000-0000-0000-000000000102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Single rooms", "single-rooms", 1, new Guid("d2000000-0000-0000-0000-000000000103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bedsitters", "bedsitters", 2, new Guid("d2000000-0000-0000-0000-000000000103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shared rooms", "shared-rooms", 3, new Guid("d2000000-0000-0000-0000-000000000103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010304"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Hostels", "hostels", 4, new Guid("d2000000-0000-0000-0000-000000000103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010305"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Student accommodation", "student-accommodation", 5, new Guid("d2000000-0000-0000-0000-000000000103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010306"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Staff quarters / DSQs", "staff-quarters-dsqs", 6, new Guid("d2000000-0000-0000-0000-000000000103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010401"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Furnished apartments", "furnished-apartments", 1, new Guid("d2000000-0000-0000-0000-000000000104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010402"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Airbnb homes", "airbnb-homes", 2, new Guid("d2000000-0000-0000-0000-000000000104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010403"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Holiday homes", "holiday-homes", 3, new Guid("d2000000-0000-0000-0000-000000000104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010404"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Serviced apartments", "serviced-apartments", 4, new Guid("d2000000-0000-0000-0000-000000000104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000010405"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Guest houses", "guest-houses", 5, new Guid("d2000000-0000-0000-0000-000000000104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "50 × 100 plots", "50-x-100-plots", 1, new Guid("d2000000-0000-0000-0000-000000000201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "40 × 80 plots", "40-x-80-plots", 2, new Guid("d2000000-0000-0000-0000-000000000201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "1/8 acre plots", "1-8-acre-plots", 3, new Guid("d2000000-0000-0000-0000-000000000201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "1/4 acre plots", "1-4-acre-plots", 4, new Guid("d2000000-0000-0000-0000-000000000201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020105"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "1/2 acre plots", "1-2-acre-plots", 5, new Guid("d2000000-0000-0000-0000-000000000201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020106"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "1 acre plots", "1-acre-plots", 6, new Guid("d2000000-0000-0000-0000-000000000201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Retail development plots", "retail-development-plots", 1, new Guid("d2000000-0000-0000-0000-000000000202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Office development plots", "office-development-plots", 2, new Guid("d2000000-0000-0000-0000-000000000202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shopping centre plots", "shopping-centre-plots", 3, new Guid("d2000000-0000-0000-0000-000000000202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Mixed-use plots", "mixed-use-plots", 4, new Guid("d2000000-0000-0000-0000-000000000202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Farmland", "farmland", 1, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Ranches", "ranches", 2, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Dairy farming land", "dairy-farming-land", 3, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020304"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Livestock grazing land", "livestock-grazing-land", 4, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020305"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Horticultural farms", "horticultural-farms", 5, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020306"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Greenhouse farming land", "greenhouse-farming-land", 6, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020307"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Tea and coffee farms", "tea-and-coffee-farms", 7, new Guid("d2000000-0000-0000-0000-000000000203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020401"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Factory plots", "factory-plots", 1, new Guid("d2000000-0000-0000-0000-000000000204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020402"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Warehouse plots", "warehouse-plots", 2, new Guid("d2000000-0000-0000-0000-000000000204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000020403"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Industrial plots", "industrial-plots", 3, new Guid("d2000000-0000-0000-0000-000000000204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Retail shops", "retail-shops", 1, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Street-front shops", "street-front-shops", 2, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shopping stalls", "shopping-stalls", 3, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Kiosks", "kiosks", 4, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030105"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Showrooms", "showrooms", 5, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030106"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Supermarket spaces", "supermarket-spaces", 6, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030107"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shopping complexes", "shopping-complexes", 7, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030108"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shopping malls", "shopping-malls", 8, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030109"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Plazas", "plazas", 9, new Guid("d2000000-0000-0000-0000-000000000301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Private offices", "private-offices", 1, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Shared offices", "shared-offices", 2, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Co-working spaces", "co-working-spaces", 3, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Serviced offices", "serviced-offices", 4, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030205"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Executive offices", "executive-offices", 5, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030206"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Entire office floors", "entire-office-floors", 6, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030207"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Business centres", "business-centres", 7, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030208"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Meeting rooms", "meeting-rooms", 8, new Guid("d2000000-0000-0000-0000-000000000302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Restaurants", "restaurants", 1, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Cafes", "cafes", 2, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bars and lounges", "bars-and-lounges", 3, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030304"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Butcheries", "butcheries", 4, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030305"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Bakeries", "bakeries", 5, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030306"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Salons and barbershops", "salons-and-barbershops", 6, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030307"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Spas", "spas", 7, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030308"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Laundries", "laundries", 8, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030309"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Commercial kitchens", "commercial-kitchens", 9, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000030310"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Petrol stations", "petrol-stations", 10, new Guid("d2000000-0000-0000-0000-000000000303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120101"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Football pitches", "football-pitches", 1, new Guid("d2000000-0000-0000-0000-000000001201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120102"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Basketball courts", "basketball-courts", 2, new Guid("d2000000-0000-0000-0000-000000001201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120103"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Tennis courts", "tennis-courts", 3, new Guid("d2000000-0000-0000-0000-000000001201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120104"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Swimming pools", "swimming-pools", 4, new Guid("d2000000-0000-0000-0000-000000001201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120105"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Gyms", "gyms", 5, new Guid("d2000000-0000-0000-0000-000000001201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120106"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Sports complexes", "sports-complexes", 6, new Guid("d2000000-0000-0000-0000-000000001201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120201"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Churches", "churches", 1, new Guid("d2000000-0000-0000-0000-000000001202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Church halls", "church-halls", 2, new Guid("d2000000-0000-0000-0000-000000001202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Mosques", "mosques", 3, new Guid("d2000000-0000-0000-0000-000000001202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Religious centres", "religious-centres", 4, new Guid("d2000000-0000-0000-0000-000000001202"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120301"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Children's play centres", "childrens-play-centres", 1, new Guid("d2000000-0000-0000-0000-000000001203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120302"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Amusement parks", "amusement-parks", 2, new Guid("d2000000-0000-0000-0000-000000001203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120303"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Recreation grounds", "recreation-grounds", 3, new Guid("d2000000-0000-0000-0000-000000001203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120304"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Picnic sites", "picnic-sites", 4, new Guid("d2000000-0000-0000-0000-000000001203"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120401"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Data centres", "data-centres", 1, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120402"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Telecom tower sites", "telecom-tower-sites", 2, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120403"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Petrol and fuel depots", "petrol-and-fuel-depots", 3, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120404"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Solar farms", "solar-farms", 4, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120405"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Cemeteries", "cemeteries", 5, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120406"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Funeral homes", "funeral-homes", 6, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("e2000000-0000-0000-0000-000000120407"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, true, "Recycling facilities", "recycling-facilities", 7, new Guid("d2000000-0000-0000-0000-000000001204"), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_subcategories_deleted_at",
                table: "subcategories",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "IX_properties_category_id",
                table: "properties",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_properties_subcategory_id",
                table: "properties",
                column: "subcategory_id");

            migrationBuilder.CreateIndex(
                name: "IX_listings_category_id",
                table: "listings",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_listings_subcategory_id",
                table: "listings",
                column: "subcategory_id");

            migrationBuilder.CreateIndex(
                name: "IX_listings_unit_type_id",
                table: "listings",
                column: "unit_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_categories_deleted_at",
                table: "categories",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "IX_categories_slug",
                table: "categories",
                column: "slug",
                unique: true,
                filter: "slug IS NOT NULL AND deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_unit_types_deleted_at",
                table: "unit_types",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "IX_unit_types_is_active",
                table: "unit_types",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_unit_types_subcategory_id",
                table: "unit_types",
                column: "subcategory_id");

            // Move existing listings onto the new taxonomy: first by their old subcategory, then (for
            // anything still unclassified) by the legacy PropertyType enum + bedroom count.
            migrationBuilder.Sql(@"
WITH map(old_sub, cat, sub, unit) AS (VALUES
    ('b1000000-0000-0000-0000-000000000101'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010102'::uuid),
    ('b1000000-0000-0000-0000-000000000102'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010101'::uuid),
    ('b1000000-0000-0000-0000-000000000103'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010103'::uuid),
    ('b1000000-0000-0000-0000-000000000104'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010104'::uuid),
    ('b1000000-0000-0000-0000-000000000105'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010105'::uuid),
    ('b1000000-0000-0000-0000-000000000106'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010107'::uuid),
    ('b1000000-0000-0000-0000-000000000107'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000102'::uuid, 'e2000000-0000-0000-0000-000000010201'::uuid),
    ('b1000000-0000-0000-0000-000000000108'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000102'::uuid, 'e2000000-0000-0000-0000-000000010202'::uuid),
    ('b1000000-0000-0000-0000-000000000109'::uuid, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000102'::uuid, 'e2000000-0000-0000-0000-000000010203'::uuid),
    ('b1000000-0000-0000-0000-000000000201'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000302'::uuid, 'e2000000-0000-0000-0000-000000030201'::uuid),
    ('b1000000-0000-0000-0000-000000000202'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000302'::uuid, 'e2000000-0000-0000-0000-000000030206'::uuid),
    ('b1000000-0000-0000-0000-000000000203'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000302'::uuid, 'e2000000-0000-0000-0000-000000030203'::uuid),
    ('b1000000-0000-0000-0000-000000000204'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000302'::uuid, 'e2000000-0000-0000-0000-000000030208'::uuid),
    ('b1000000-0000-0000-0000-000000000301'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030102'::uuid),
    ('b1000000-0000-0000-0000-000000000302'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030104'::uuid),
    ('b1000000-0000-0000-0000-000000000303'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030105'::uuid),
    ('b1000000-0000-0000-0000-000000000304'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030107'::uuid),
    ('b1000000-0000-0000-0000-000000000401'::uuid, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000401'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000402'::uuid, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000403'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000403'::uuid, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000404'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000404'::uuid, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000402'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000405'::uuid, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000401'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000501'::uuid, 'c2000000-0000-0000-0000-000000000007'::uuid, 'd2000000-0000-0000-0000-000000000704'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000502'::uuid, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000303'::uuid, 'e2000000-0000-0000-0000-000000030309'::uuid),
    ('b1000000-0000-0000-0000-000000000503'::uuid, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000412'::uuid, NULL::uuid),
    ('b1000000-0000-0000-0000-000000000504'::uuid, 'c2000000-0000-0000-0000-000000000009'::uuid, 'd2000000-0000-0000-0000-000000000906'::uuid, NULL::uuid)
)
UPDATE listings l
SET category_id = m.cat, subcategory_id = m.sub, unit_type_id = m.unit
FROM map m
WHERE l.subcategory_id = m.old_sub;

WITH map(ptype, min_bed, max_bed, cat, sub, unit) AS (VALUES
    ('Apartment', -1000, 0, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010102'::uuid),
    ('Apartment', 1, 1, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010103'::uuid),
    ('Apartment', 2, 2, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010104'::uuid),
    ('Apartment', 3, 3, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010105'::uuid),
    ('Apartment', 4, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010106'::uuid),
    ('House', -1000, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000102'::uuid, 'e2000000-0000-0000-0000-000000010206'::uuid),
    ('Studio', -1000, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010102'::uuid),
    ('Bedsitter', -1000, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010101'::uuid),
    ('Office', -1000, 1000, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000302'::uuid, 'e2000000-0000-0000-0000-000000030201'::uuid),
    ('Workspace', -1000, 1000, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000302'::uuid, 'e2000000-0000-0000-0000-000000030203'::uuid),
    ('Stall', -1000, 1000, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030103'::uuid),
    ('Shop', -1000, 1000, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030101'::uuid),
    ('Warehouse', -1000, 1000, 'c2000000-0000-0000-0000-000000000004'::uuid, 'd2000000-0000-0000-0000-000000000401'::uuid, NULL::uuid),
    ('Land', -1000, 1000, 'c2000000-0000-0000-0000-000000000002'::uuid, 'd2000000-0000-0000-0000-000000000206'::uuid, NULL::uuid),
    ('Commercial', -1000, 1000, 'c2000000-0000-0000-0000-000000000003'::uuid, 'd2000000-0000-0000-0000-000000000301'::uuid, 'e2000000-0000-0000-0000-000000030101'::uuid),
    ('Villa', -1000, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000102'::uuid, 'e2000000-0000-0000-0000-000000010204'::uuid),
    ('Townhouse', -1000, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000102'::uuid, 'e2000000-0000-0000-0000-000000010203'::uuid),
    ('Penthouse', -1000, 1000, 'c2000000-0000-0000-0000-000000000001'::uuid, 'd2000000-0000-0000-0000-000000000101'::uuid, 'e2000000-0000-0000-0000-000000010107'::uuid)
)
UPDATE listings l
SET category_id = m.cat, subcategory_id = m.sub, unit_type_id = m.unit
FROM map m
WHERE l.property_type = m.ptype
  AND l.bedrooms BETWEEN m.min_bed AND m.max_bed
  AND NOT EXISTS (SELECT 1 FROM subcategories s WHERE s.id = l.subcategory_id AND s.deleted_at IS NULL);

UPDATE properties p
SET category_id = x.category_id, subcategory_id = x.subcategory_id
FROM (
    SELECT DISTINCT ON (property_id) property_id, category_id, subcategory_id
    FROM listings
    WHERE subcategory_id IS NOT NULL AND deleted_at IS NULL
    GROUP BY property_id, category_id, subcategory_id
    ORDER BY property_id, COUNT(*) DESC
) x
WHERE p.id = x.property_id AND p.subcategory_id IS NULL;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "unit_types");

            migrationBuilder.DropIndex(
                name: "IX_subcategories_deleted_at",
                table: "subcategories");

            migrationBuilder.DropIndex(
                name: "IX_properties_category_id",
                table: "properties");

            migrationBuilder.DropIndex(
                name: "IX_properties_subcategory_id",
                table: "properties");

            migrationBuilder.DropIndex(
                name: "IX_listings_category_id",
                table: "listings");

            migrationBuilder.DropIndex(
                name: "IX_listings_subcategory_id",
                table: "listings");

            migrationBuilder.DropIndex(
                name: "IX_listings_unit_type_id",
                table: "listings");

            migrationBuilder.DropIndex(
                name: "IX_categories_deleted_at",
                table: "categories");

            migrationBuilder.DropIndex(
                name: "IX_categories_slug",
                table: "categories");

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: new Guid("c2000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000101"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000102"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000103"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000104"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000201"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000202"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000203"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000204"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000205"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000206"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000301"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000302"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000303"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000401"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000402"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000403"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000404"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000405"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000406"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000407"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000408"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000409"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000410"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000411"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000412"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000501"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000502"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000503"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000504"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000505"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000506"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000507"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000508"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000509"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000510"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000511"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000512"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000601"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000602"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000603"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000604"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000605"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000606"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000607"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000608"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000609"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000610"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000611"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000612"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000701"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000702"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000703"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000704"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000705"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000706"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000707"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000708"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000709"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000710"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000711"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000712"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000713"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000801"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000802"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000803"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000804"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000805"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000806"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000807"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000808"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000809"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000810"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000811"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000812"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000813"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000901"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000902"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000903"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000904"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000905"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000906"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000907"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000908"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000909"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000910"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000911"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000000912"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001001"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001002"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001003"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001004"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001005"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001006"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001007"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001008"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001009"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001010"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001011"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001012"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001101"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001102"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001103"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001104"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001105"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001106"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001107"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001108"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001109"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001110"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001111"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001201"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001202"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001203"));

            migrationBuilder.DeleteData(
                table: "subcategories",
                keyColumn: "id",
                keyValue: new Guid("d2000000-0000-0000-0000-000000001204"));

            migrationBuilder.DropColumn(
                name: "deleted_at",
                table: "subcategories");

            migrationBuilder.DropColumn(
                name: "category_id",
                table: "properties");

            migrationBuilder.DropColumn(
                name: "subcategory_id",
                table: "properties");

            migrationBuilder.DropColumn(
                name: "unit_type_id",
                table: "listings");

            migrationBuilder.DropColumn(
                name: "deleted_at",
                table: "categories");

            migrationBuilder.CreateIndex(
                name: "IX_categories_slug",
                table: "categories",
                column: "slug",
                unique: true,
                filter: "slug IS NOT NULL");
        }
    }
}
