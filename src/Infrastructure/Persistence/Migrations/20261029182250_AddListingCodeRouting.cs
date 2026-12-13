using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StayHere.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddListingCodeRouting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "account_reference_sent",
                table: "rental_payments",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "listing_code",
                table: "rental_payments",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "listing_id",
                table: "rental_payments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "owner_id",
                table: "rental_payments",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_rental_payments_listing_id",
                table: "rental_payments",
                column: "listing_id");

            migrationBuilder.CreateIndex(
                name: "IX_rental_payments_owner_id",
                table: "rental_payments",
                column: "owner_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_rental_payments_listing_id",
                table: "rental_payments");

            migrationBuilder.DropIndex(
                name: "IX_rental_payments_owner_id",
                table: "rental_payments");

            migrationBuilder.DropColumn(
                name: "account_reference_sent",
                table: "rental_payments");

            migrationBuilder.DropColumn(
                name: "listing_code",
                table: "rental_payments");

            migrationBuilder.DropColumn(
                name: "listing_id",
                table: "rental_payments");

            migrationBuilder.DropColumn(
                name: "owner_id",
                table: "rental_payments");
        }
    }
}
