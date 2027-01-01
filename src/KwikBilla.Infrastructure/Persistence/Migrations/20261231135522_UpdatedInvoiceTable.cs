using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedInvoiceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NextReceiptSentAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceiptSentAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceiptSentAttempts",
                schema: "kwikbilla_v1",
                table: "Invoices",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NextReceiptSentAt",
                schema: "kwikbilla_v1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                schema: "kwikbilla_v1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ReceiptSentAt",
                schema: "kwikbilla_v1",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ReceiptSentAttempts",
                schema: "kwikbilla_v1",
                table: "Invoices");
        }
    }
}
