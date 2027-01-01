using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedIndexToInvoiceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Invoices_NextReceiptSentAt",
                schema: "kwikbilla_v1",
                table: "Invoices",
                column: "NextReceiptSentAt",
                filter: "\"ReceiptSentAt\" IS NULL AND \"ReceiptSentAttempts\" < 5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invoices_NextReceiptSentAt",
                schema: "kwikbilla_v1",
                table: "Invoices");
        }
    }
}
