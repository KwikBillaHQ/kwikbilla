using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedPaystackColumnsToOrderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MerchantShare",
                schema: "kwikbilla_v1",
                table: "Orders",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ProviderFee",
                schema: "kwikbilla_v1",
                table: "Orders",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MerchantShare",
                schema: "kwikbilla_v1",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ProviderFee",
                schema: "kwikbilla_v1",
                table: "Orders");
        }
    }
}
