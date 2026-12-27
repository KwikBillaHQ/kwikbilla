using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedPayoutAccountToIncludeSubAccountNextRetry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NextSubaccountAttemptAt",
                schema: "kwikbilla_v1",
                table: "PayoutAccounts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubaccountAttempts",
                schema: "kwikbilla_v1",
                table: "PayoutAccounts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PayoutAccounts_NextSubaccountAttemptAt",
                schema: "kwikbilla_v1",
                table: "PayoutAccounts",
                column: "NextSubaccountAttemptAt",
                filter: "\"SubaccountCode\" IS NULL AND \"SubaccountAttempts\" < 5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PayoutAccounts_NextSubaccountAttemptAt",
                schema: "kwikbilla_v1",
                table: "PayoutAccounts");

            migrationBuilder.DropColumn(
                name: "NextSubaccountAttemptAt",
                schema: "kwikbilla_v1",
                table: "PayoutAccounts");

            migrationBuilder.DropColumn(
                name: "SubaccountAttempts",
                schema: "kwikbilla_v1",
                table: "PayoutAccounts");
        }
    }
}
