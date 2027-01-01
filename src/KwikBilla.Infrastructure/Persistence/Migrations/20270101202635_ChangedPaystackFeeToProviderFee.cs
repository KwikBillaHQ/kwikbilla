using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangedPaystackFeeToProviderFee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaystackFee",
                schema: "kwikbilla_v1",
                table: "Orders",
                newName: "ProviderFee");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProviderFee",
                schema: "kwikbilla_v1",
                table: "Orders",
                newName: "PaystackFee");
        }
    }
}
