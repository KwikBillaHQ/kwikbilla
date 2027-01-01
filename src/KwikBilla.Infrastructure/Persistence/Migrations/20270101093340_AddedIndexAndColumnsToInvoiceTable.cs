using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedIndexAndColumnsToInvoiceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "MerchantNotifiedAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MerchantNotifyAttempts",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextMerchantNotifyAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_NextMerchantNotifyAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                column: "NextMerchantNotifyAt",
                filter: "\"MerchantNotifiedAt\" IS NULL AND \"MerchantNotifyAttempts\" < 5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invoices_NextMerchantNotifyAt",
                schema: "kwikbilla_v1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "MerchantNotifiedAt",
                schema: "kwikbilla_v1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "MerchantNotifyAttempts",
                schema: "kwikbilla_v1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "NextMerchantNotifyAt",
                schema: "kwikbilla_v1",
                table: "Invoices");
        }
    }
}
