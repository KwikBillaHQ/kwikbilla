using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KwikBilla.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedMerchantTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderSessions_Conversations_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSessions_Merchants_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSessions_Orders_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderSessions",
                schema: "kwikbilla_v1",
                table: "OrderSessions");

            migrationBuilder.RenameTable(
                name: "OrderSessions",
                schema: "kwikbilla_v1",
                newName: "OrderSession",
                newSchema: "kwikbilla_v1");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSessions_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                newName: "IX_OrderSession_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSessions_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                newName: "IX_OrderSession_MerchantId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSessions_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                newName: "IX_OrderSession_ConversationId");

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                schema: "kwikbilla_v1",
                table: "Merchants",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderSession",
                schema: "kwikbilla_v1",
                table: "OrderSession",
                column: "Id");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderSession",
                schema: "kwikbilla_v1",
                table: "OrderSession");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                schema: "kwikbilla_v1",
                table: "Merchants");

            migrationBuilder.RenameTable(
                name: "OrderSession",
                schema: "kwikbilla_v1",
                newName: "OrderSessions",
                newSchema: "kwikbilla_v1");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSession_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                newName: "IX_OrderSessions_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSession_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                newName: "IX_OrderSessions_MerchantId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSession_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                newName: "IX_OrderSessions_ConversationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderSessions",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSessions_Conversations_ConversationId",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                column: "ConversationId",
                principalSchema: "kwikbilla_v1",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSessions_Merchants_MerchantId",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                column: "MerchantId",
                principalSchema: "kwikbilla_v1",
                principalTable: "Merchants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSessions_Orders_OrderId",
                schema: "kwikbilla_v1",
                table: "OrderSessions",
                column: "OrderId",
                principalSchema: "kwikbilla_v1",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
