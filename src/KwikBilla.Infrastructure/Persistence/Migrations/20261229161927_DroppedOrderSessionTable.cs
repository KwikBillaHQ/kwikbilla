using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DroppedOrderSessionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderSession_Conversations_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSession");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSession_Merchants_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSession");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSession_Orders_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSession");

            migrationBuilder.DropIndex(
                name: "IX_OrderSession_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSession");

            migrationBuilder.DropIndex(
                name: "IX_OrderSession_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSession");

            migrationBuilder.DropIndex(
                name: "IX_OrderSession_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSession");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_OrderSession_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "ConversationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderSession_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "MerchantId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderSession_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "OrderId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSession_Conversations_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "ConversationId",
                principalSchema: "kwikbilla_v1",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSession_Merchants_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "MerchantId",
                principalSchema: "kwikbilla_v1",
                principalTable: "Merchants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSession_Orders_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "OrderId",
                principalSchema: "kwikbilla_v1",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
